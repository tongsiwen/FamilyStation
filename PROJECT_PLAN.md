# 家庭智慧餐厅系统 - 项目规划

## 项目目标

开发一个面向家庭的智能点菜和菜谱管理系统，让家庭成员能够：
1. 轻松提交点菜需求
2. 浏览和管理菜谱
3. 管理食材库存
4. 智能推荐菜品（AI）

## 技术选型理由

### 为什么选择 Vue 3？
- ✅ 响应式系统优秀，性能优异
- ✅ TypeScript 支持完善
- ✅ 生态丰富（Pinia, Vue Router, Element Plus）
- ✅ 学习曲线平缓
- ✅ 社区活跃，文档完善

### 为什么选择 ASP.NET Core？
- ✅ 跨平台，支持 Linux/Windows/Mac
- ✅ 高性能，吞吐量优异
- ✅ 完善的 ORM（Entity Framework Core）
- ✅ 内置依赖注入和中间件
- ✅ 强大的认证授权系统
- ✅ 企业级开发首选

### 为什么选择 SQLite？
- ✅ 零配置，无需安装数据库服务器
- ✅ 单文件数据库，便于备份和迁移
- ✅ 适合小规模应用
- ✅ 后期可轻松切换到 SQL Server

## 数据库设计思路

### 用户表 (Users)
- 使用 Username + Email 双重唯一索引
- 密码使用 BCrypt 加密存储
- 支持角色权限（Admin/Member）

### 食材表 (Ingredients)
- 分类管理（蔬菜、肉类、海鲜等）
- 库存跟踪（数量、过期日期）
- 低库存自动提醒

### 菜谱表 (Recipes)
- 关联食材（多对多关系）
- 支持难度、时间、份量等属性
- 收藏功能

### 订单表 (Orders)
- 关联用户
- 状态机设计（Pending → Approved/Rejected）
- 记录点菜时间和处理时间

### 菜单表 (Menus)
- 日期 + 类型（早餐/午餐/晚餐）
- 关联菜谱（多对多）
- 发布状态管理

## AI 集成策略

### 第一阶段：基于规则的推荐
- 根据库存食材匹配菜谱
- 筛选可用食材的菜谱
- 按时间、难度排序

### 第二阶段：接入大模型 API
预留接口：
```csharp
// AiService.cs 中的 TODO 部分
public async Task<List<Recipe>> GetRecipeRecommendationAsync(...)
{
    // TODO: 调用大模型 API
    // var response = await _httpClient.PostAsync("https://api.openai.com/...");
    // return ParseRecommendations(response);
}
```

### 推荐的大模型
1. **Azure OpenAI** - 企业级，稳定可靠
2. **通义千问** - 中文理解优秀
3. **文心一言** - 百度生态

## 安全考虑

### 认证授权
- JWT Token 认证
- 密码 BCrypt 加密
- 角色权限控制
- Token 过期机制

### API 安全
- HTTPS 强制
- CORS 配置
- 请求频率限制（后期添加）
- 输入验证

### 数据安全
- SQL 注入防护（EF Core 参数化查询）
- XSS 防护（前端框架自动转义）
- 敏感信息不记录日志

## 性能优化策略

### 后端
1. **数据库优化**
   - 添加索引
   - 分页查询
   - 避免 N+1 查询

2. **缓存策略**
   - 内存缓存常用数据
   - Redis 分布式缓存（后期）

3. **异步处理**
   - 全链路异步
   - 避免阻塞线程

### 前端
1. **代码分割**
   - 路由懒加载
   - 组件动态导入

2. **资源优化**
   - 图片懒加载
   - 压缩静态资源

3. **请求优化**
   - 请求合并
   - 防抖节流

## 扩展性设计

### 模块化架构
- 核心业务逻辑分离（FamilyStation.Core）
- API 层独立（FamilyStation.Api）
- 测试项目独立

### 接口设计
- 所有服务通过接口依赖
- 便于替换实现（如切换数据库）
- 便于 Mock 测试

### AI 服务预留
- 统一接口 `IAiService`
- 多种实现可切换
- 后期接入大模型方便

## 测试策略

### 单元测试（后期添加）
```csharp
// RecipeServiceTest.cs
[Fact]
public async Task CreateRecipe_WithValidData_ReturnsRecipe()
{
    // Arrange
    var service = new RecipeService(context);
    var dto = new CreateRecipeDto { ... };

    // Act
    var result = await service.CreateRecipeAsync(dto);

    // Assert
    Assert.NotNull(result);
    Assert.Equal(dto.Name, result.Name);
}
```

### 集成测试（后期添加）
- API 端到端测试
- 数据库操作测试
- 认证授权测试

## 部署方案

### 开发环境
```bash
# 后端
dotnet run

# 前端
npm run dev
```

### 生产环境（Docker）
```yaml
# docker-compose.yml
version: '3.8'
services:
  backend:
    build: ./Backend
    ports:
      - "8080:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionString=Host=db;Database=familystation

  frontend:
    build: ./Frontend
    ports:
      - "80:80"

  db:
    image: mcr.microsoft.com/mssql/server
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourPassword123!
```

### 云服务部署
- Azure App Service
- AWS Elastic Beanstalk
- 阿里云 ACK

## 团队分工

### 后端开发
- API 接口设计
- 数据库建模
- 业务逻辑实现
- 安全认证
- AI 接口集成

### 前端开发
- UI/UX 设计
- 组件开发
- 状态管理
- 接口对接
- 响应式适配

### 产品运营
- 需求分析
- 用户反馈
- 内容维护
- 推广运营

## 里程碑计划

### Week 1-2: 基础架构
- [x] 项目框架搭建
- [x] 数据库设计
- [x] 用户认证系统
- [x] 基础 API 开发

### Week 3-4: 核心功能
- [x] 菜谱管理功能
- [x] 点菜系统
- [x] 食材管理
- [x] 前端页面开发

### Week 5-6: 高级功能
- [ ] AI 推荐接口
- [ ] 响应式优化
- [ ] 性能优化
- [ ] 测试和完善

### Week 7-8: 发布准备
- [ ] 部署脚本
- [ ] 文档完善
- [ ] 用户测试
- [ ] Bug 修复

## 风险评估

### 技术风险
1. **AI 接口不稳定** - 预留降级方案
2. **并发性能** - 初期用户少，可接受
3. **数据安全** - 加强认证和加密

### 业务风险
1. **用户活跃度低** - 增加社交功能
2. **需求变更** - 模块化设计，易于调整
3. **维护成本** - 编写文档和测试

## 成功指标

### 技术指标
- API 响应时间 < 200ms
- 前端加载时间 < 2s
- 单元测试覆盖率 > 60%

### 业务指标
- 用户注册数
- 日活跃用户
- 点菜完成率
- 用户满意度

---

**文档版本**: v1.0
**最后更新**: 2026-08-16
