# Family Station - 家庭智慧餐厅系统

一个面向家庭的智能点菜和菜谱管理系统，采用 Vue 3 + ASP.NET Core 技术栈。

## 🌟 特性

- **智能点菜**: 家庭成员轻松提交点菜需求
- **菜谱管理**: 浏览、搜索、收藏家庭菜谱
- **食材库存**: 管理家中食材，智能提醒
- **每日菜单**: AI 智能推荐，健康饮食
- **用户认证**: 安全的家庭成员账户系统

## 🚀 快速开始

### 环境要求
- .NET 8.0 SDK
- Node.js 18+
- npm 或 yarn

### 启动应用

**方式一：使用启动脚本**
```bash
双击 start.bat
```

**方式二：手动启动**
```bash
# 启动后端
cd Backend
dotnet restore
dotnet run

# 启动前端（新终端）
cd Frontend
npm install
npm run dev
```

### 访问地址
- 应用：http://localhost:3000
- API：http://localhost:5000
- 文档：http://localhost:5000/swagger

### 测试账号
- 管理员：`admin` / `admin123`
- 厨师：`chef` / `chef123`
- 普通用户：`user1` / `user123`

## 📁 项目结构

```
FamilyStation/
├── Backend/                    # 后端项目
│   ├── FamilyStation.Api/      # Web API
│   ├── FamilyStation.Core/     # 核心业务层
│   └── FamilyStation.Tests/    # 单元测试
│
├── Frontend/                   # 前端项目
│   └── src/
│       ├── api/               # API 接口
│       ├── router/            # 路由
│       ├── stores/            # 状态管理
│       └── views/             # 页面组件
│
├── README.md                   # 项目说明
├── API_DOCUMENTATION.md        # API 文档
├── DEVELOPMENT_SUMMARY.md      # 开发总结
└── start.bat                  # 启动脚本
```

## 🛠️ 技术栈

### 后端
- ASP.NET Core 8.0
- Entity Framework Core
- SQLite / SQL Server
- JWT Authentication
- BCrypt Password Hashing

### 前端
- Vue 3 + TypeScript
- Vite
- Pinia (状态管理)
- Element Plus (UI 组件)
- Axios (HTTP 客户端)
- Vue Router

## 📚 API 接口

### 认证
- `POST /api/auth/login` - 用户登录
- `POST /api/auth/register` - 用户注册

### 菜谱
- `GET /api/recipes` - 获取菜谱列表
- `POST /api/recipes` - 创建菜谱（管理员）
- `GET /api/recipes/by-ingredients` - 根据食材推荐

### 食材
- `GET /api/ingredients` - 获取食材列表
- `GET /api/ingredients/low-stock` - 低库存提醒

### 订单
- `POST /api/orders` - 创建点菜订单
- `GET /api/orders` - 获取订单列表

### 菜单
- `GET /api/menus/today` - 获取今日菜单
- `POST /api/menus` - 创建菜单（管理员）

### AI
- `POST /api/ai/recommend` - AI 缺失菜品提醒
- `POST /api/ai/recommend` - AI 菜谱推荐-预留
- `POST /api/ai/menu` - AI 生成周菜单-预留

完整 API 文档请查看 [API_DOCUMENTATION.md](./API_DOCUMENTATION.md)

## 🎯 核心功能

### Phase 1: 基础功能
- ✅ 用户注册登录
- ✅ 菜谱浏览管理
- ✅ 智能点菜系统
- ✅ 食材库存管理
- ✅ 每日菜单规划
- ✅ AI 接口预留

### Phase 2: 高级功能
- 🔄 AI 智能推荐
- 🔄 营养分析
- 🔄 购物清单
- 🔄 饮食偏好
- 🔄 节日菜单

## 📖 文档

- [README.md](./README.md) - 项目概述
- [API_DOCUMENTATION.md](./API_DOCUMENTATION.md) - API 接口文档
- [DEVELOPMENT_SUMMARY.md](./DEVELOPMENT_SUMMARY.md) - 开发总结
- [PROJECT_PLAN.md](./PROJECT_PLAN.md) - 项目规划
- [GITHUB_REFERENCES.md](./GITHUB_REFERENCES.md) - 参考项目

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

## 📄 许可证

MIT License

---

**创建时间**: 2026-08-16
**版本**: v0.1.0
**开发团队**: Family Station Team
