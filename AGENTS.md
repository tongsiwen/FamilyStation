# AGENTS.md

This file provides guidance to Lingma (lingma.aliyun.com) when working with code in this repository.

## 项目概述

Family Station（家庭智慧餐厅）：家庭成员点菜、厨师处理订单、管理员管理菜谱/菜单/用户的系统。前后端分离的单仓库（monorepo）：`Backend/`（ASP.NET Core 8）+ `Frontend/`（Vue 3 + Vite + TypeScript）。

## 常用命令

```powershell
# 一键启动（打开两个 cmd 窗口，分别跑后端和前端）
.\start.bat

# 后端（注意：Backend/ 目录下有 3 个项目，必须用 --project 指定）
dotnet run --project Backend/FamilyStation.Api      # 监听 http://localhost:5000
dotnet build FamilyStation.sln                      # 编译整个解决方案
dotnet test Backend/FamilyStation.Tests             # 运行测试（xUnit + Moq + FluentAssertions）
dotnet test Backend/FamilyStation.Tests --filter "FullyQualifiedName~测试名"  # 运行单个测试

# 前端（Frontend/ 目录下）
npm install
npm run dev      # Vite 开发服务器 http://localhost:3000，/api 代理到 http://localhost:5000
npm run build    # vue-tsc 类型检查 + vite build（类型错误会导致构建失败）
npm run lint     # ESLint

# 局域网发布（一键脚本，监听 0.0.0.0:5000，局域网设备访问 http://<本机IP>:5000）
.\start-lan.bat
```

- 地址：应用 http://localhost:3000，API http://localhost:5000，Swagger http://localhost:5000/swagger（仅 Development 环境）
- 局域网发布原理：`npm run build` 生成 `Frontend/dist`，后端 Program.cs 启动时若检测到 dist 存在，会用 `CompositeFileProvider` 将其合并进 WebRoot 并 `MapFallbackToFile("index.html")` 支持 SPA 前端路由，前后端同端口同源访问（无需 Vite 代理）。前端代码有改动后必须重新 `npm run build` 才能生效。
- 种子测试账号（`SeedData` 自动创建）：`admin/admin123`（Admin）、`chef/chef123`（Chef）、`user1/user123`（Member）
- 终端为 PowerShell，不支持 `&&` 作为语句分隔符，用 `;` 代替

## 后端架构（Backend/）

三个项目，依赖方向 `Api → Core`，`Tests → Core`：

- **FamilyStation.Api**：仅含 Controllers、`Program.cs`（DI/认证/CORS 配置）、`Data/SeedData.cs`。不含业务逻辑。
- **FamilyStation.Core**：全部业务层。`Models/`（EF 实体）、`DTOs/DTOs.cs`（所有 DTO 集中在单文件）、`Interfaces/IServices.cs`（所有服务接口集中在单文件）、`Services/`（实现）、`Data/ApplicationDbContext.cs`（Fluent API 配置）。

**Controller → Service 模式**：Controller 注入接口（如 `IRecipeService`），实现类在 `Program.cs` 中手动 `AddScoped` 注册。**新增服务必须同时在 `Program.cs` 注册，否则运行期 DI 报错**（`AiController` 注入的 `IAiService` 目前就未注册，访问 `/api/ai/*` 会 500，且端点本身是返回占位文案的 stub）。

**数据层**：SQLite 文件数据库 `FamilyStation.Api/familystation_db.db`，启动时 `EnsureCreated()` + `SeedData.Initialize()` 建库播种，**没有 EF Migrations**——修改实体模型需删除 db 文件（含 `-wal`/`-shm`）重建。连接字符串在 `appsettings.json` 和 `Program.cs` 回退值中都硬编码了绝对路径 `C:\code\FamilyStation\...`，移动仓库位置时需要两处同步修改。JSON 序列化为 camelCase + `IgnoreCycles`。

**认证与角色**：JWT Bearer（密钥在 `appsettings.json` 的 `Jwt` 节），密码用 BCrypt 哈希。角色为字符串 `Admin` / `Chef` / `Member`（`User.Role`），权限通过 `[Authorize(Roles = "...")]` 在服务端强制，例如：订单状态流转仅 `Chef,Admin`，用户管理仅 `Admin`。

**订单核心流程**：成员创建订单（`Status = "Pending"`，字符串状态而非枚举）→ 厨师在"待办订单"页批准（Approved）或拒绝（Rejected + `RejectReason`）。前端 `App.vue` 中 `watch` 厨师登录态来拉取待办数并显示角标/弹窗提醒。

## 前端架构（Frontend/）

- 分层：`views/`（页面，全部 `<script setup lang="ts">`，唯独 `App.vue` 是纯 JS script setup）→ `stores/`（Pinia，按领域拆分：user/order/recipe/menu/ingredient/ai）→ `api/`（每个领域一个模块，共享 `api/http.ts` 的 axios 实例）。
- `api/http.ts` 是唯一的 axios 实例：`baseURL: '/api'`（由 Vite 代理转发到后端），请求拦截器自动附加 `Bearer` token，响应拦截器统一弹 `ElMessage` 错误提示，401 时自动 logout 并跳登录页。所有 API 调用必须走这个实例，不要自建 axios。
- 路由守卫（`router/index.ts`）：除 `meta.guest`（login/register）外所有页面要求登录；**角色权限 UI（菜单项 `v-if="isAdmin"` 等）只是客户端展示控制，真正的权限依赖后端 `[Authorize]`**。
- Element Plus 图标在 `main.ts` 中遍历 `@element-plus/icons-vue` 全局注册，模板中直接以组件名使用（如 `<Grape />`）。注意该图标库图标有限（例如没有 `Vegetable`），使用前需确认图标存在。
- 路径别名 `@` → `src/`（vite.config.ts）。

## 已知注意事项

- `Backend/FamilyStation.Api/Program.cs.bak` 是遗留备份文件，不是活动代码。
- `FamilyStation.Tests` 项目已配好测试框架（xUnit/Moq/FluentAssertions）但当前没有任何测试文件。
- 根目录的 `API_DOCUMENTATION.md` 是接口文档的权威来源；`PROJECT_PLAN.md`、`DEVELOPMENT_SUMMARY.md` 记录了规划与开发背景。
