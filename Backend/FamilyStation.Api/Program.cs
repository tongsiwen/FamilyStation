using FamilyStation.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using FamilyStation.Api.Data;
using Microsoft.Extensions.FileProviders;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);

// 本地私有配置（含 API 密钥等，不提交到 git）：存在时覆盖 appsettings.json 中的同名配置
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

// 部署到其他电脑时可能从任意工作目录启动：若内容根不是应用目录的上级（开发模式下 bin 目录在内容根下），
// 则强制以应用自身目录为内容根，保证数据库相对路径、wwwroot、dist 等都解析到应用目录下
var appDir = AppContext.BaseDirectory;
if (!appDir.StartsWith(Path.GetFullPath(builder.Environment.ContentRootPath) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
{
    builder.Host.UseContentRoot(appDir);
}

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "YourSecretKeyHere"))
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 数据库连接字符串：优先用 appsettings 配置，缺省用相对路径。
// SQLite 相对路径按“进程工作目录”解析而非内容根，这里显式锚定：
// 开发模式锚定内容根（项目目录，沿用已有数据库），发布部署锚定应用目录（exe 所在目录，数据库随应用走）
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=familystation_db.db";
var csBuilder = new SqliteConnectionStringBuilder(connectionString);
if (!string.IsNullOrEmpty(csBuilder.DataSource) && !Path.IsPathRooted(csBuilder.DataSource))
{
    var baseDir = builder.Environment.IsDevelopment()
        ? builder.Environment.ContentRootPath
        : AppContext.BaseDirectory;
    csBuilder.DataSource = Path.GetFullPath(Path.Combine(baseDir, csBuilder.DataSource));
    connectionString = csBuilder.ToString();
}
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<FamilyStation.Core.Interfaces.IRecipeService, FamilyStation.Core.Services.RecipeService>();
builder.Services.AddScoped<FamilyStation.Core.Interfaces.IIngredientService, FamilyStation.Core.Services.IngredientService>();
builder.Services.AddScoped<FamilyStation.Core.Interfaces.IOrderService, FamilyStation.Core.Services.OrderService>();
builder.Services.AddScoped<FamilyStation.Core.Interfaces.IAuthService, FamilyStation.Core.Services.AuthService>();
builder.Services.AddScoped<FamilyStation.Core.Interfaces.IMenuService, FamilyStation.Core.Services.MenuService>();
builder.Services.AddScoped<FamilyStation.Core.Interfaces.IAiService, FamilyStation.Core.Services.AiService>();

var app = builder.Build();

// 确保上传目录存在（启动时 wwwroot 不存在会导致 UseStaticFiles 无法提供文件）
Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "uploads", "recipes"));

// 前端构建产物路径（存在时由后端直接托管 SPA，供局域网/生产部署使用）
// 候选位置：应用目录下的 dist（部署布局，优先），开发环境的 ../../Frontend/dist
var distCandidates = new[]
{
    Path.Combine(builder.Environment.ContentRootPath, "dist"),
    Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "Frontend", "dist"))
};
var distPath = distCandidates.FirstOrDefault(Directory.Exists);
var hasDist = distPath != null;
if (hasDist)
{
    // 将 wwwroot（上传的图片）与 Frontend/dist（前端构建产物）合并为 WebRoot，
    // 后续直接用默认 UseStaticFiles / MapFallbackToFile，避免自定义 StaticFileOptions 重载的坑
    app.Environment.WebRootFileProvider = new CompositeFileProvider(
        new PhysicalFileProvider(distPath!),
        app.Environment.WebRootFileProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (hasDist)
{
    // SPA 前端路由回退：非 API 路径都返回 index.html（Vue Router history 模式）
    app.MapFallbackToFile("index.html");
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    await SeedData.Initialize(context);
}

app.Run();