// 后端项目结构说明
// 使用 ASP.NET Core 8.0 Web API 模板

// 1. 解决方案文件
FamilyStation.sln

// 2. 后端项目
Backend/
├── FamilyStation.Api/              # 主 API 项目
│   ├── Controllers/
│   │   ├── AuthController.cs       # 用户认证
│   │   ├── RecipeController.cs     # 菜谱管理
│   │   ├── IngredientController.cs # 食材管理
│   │   ├── OrderController.cs      # 点菜订单
│   │   └── MenuController.cs       # 菜单管理
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── RecipeService.cs
│   │   ├── IngredientService.cs
│   │   ├── OrderService.cs
│   │   ├── MenuService.cs
│   │   └── AiService.cs           # AI 接口预留
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── SeedData.cs            # 初始化数据
│   ├── Models/
│   │   ├── User.cs
│   │   ├── Recipe.cs
│   │   ├── Ingredient.cs
│   │   ├── Order.cs
│   │   └── Menu.cs
│   ├── DTOs/
│   │   ├── UserDto.cs
│   │   ├── RecipeDto.cs
│   │   └── OrderDto.cs
│   ├── Middleware/
│   │   └── ExceptionMiddleware.cs
│   ├── appsettings.json
│   └── Program.cs
│
├── FamilyStation.Core/             # 核心业务逻辑
│   ├── Interfaces/
│   │   ├── IRecipeService.cs
│   │   ├── IIngredientService.cs
│   │   └── IOrderService.cs
│   └── Services/
│       └── (接口实现)
│
└── FamilyStation.Tests/            # 单元测试

// 3. 前端项目
Frontend/
├── src/
│   ├── views/
│   │   ├── HomeView.vue            # 首页
│   │   ├── LoginView.vue           # 登录页
│   │   ├── RegisterView.vue        # 注册页
│   │   ├── RecipeView.vue          # 菜谱列表
│   │   ├── OrderView.vue           # 点菜页面
│   │   ├── IngredientView.vue      # 食材管理
│   │   ├── MenuView.vue            # 菜单管理
│   │   └── ProfileView.vue         # 个人设置
│   ├── components/
│   │   ├── RecipeCard.vue          # 菜谱卡片
│   │   ├── OrderForm.vue           # 点菜表单
│   │   ├── IngredientList.vue      # 食材列表
│   │   ├── NavBar.vue              # 导航栏
│   │   └── Footer.vue              # 页脚
│   ├── stores/
│   │   ├── userStore.ts            # 用户状态
│   │   ├── recipeStore.ts          # 菜谱状态
│   │   ├── orderStore.ts           # 订单状态
│   │   └── ingredientStore.ts      # 食材状态
│   ├── api/
│   │   ├── auth.ts
│   │   ├── recipe.ts
│   │   ├── ingredient.ts
│   │   ├── order.ts
│   │   └── menu.ts
│   ├── router/
│   │   └── index.ts
│   ├── App.vue
│   └── main.ts
│
├── package.json
├── vite.config.ts
├── tsconfig.json
└── index.html

// 4. 数据库迁移脚本
Migrations/
├── 001_CreateUsersTable.sql
├── 002_CreateIngredientsTable.sql
├── 003_CreateRecipesTable.sql
└── 004_CreateOrdersTable.sql
