# 家庭智慧餐厅系统 - API 文档

## 基础信息

- **Base URL**: `http://localhost:5000/api`
- **认证方式**: JWT Bearer Token
- **内容类型**: `application/json`

## 认证接口

### 用户登录
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

**响应**:
```json
{
  "user": {
    "id": 1,
    "username": "admin",
    "email": "admin@familystation.com",
    "displayName": "管理员",
    "role": "Admin",
    "createdAt": "2026-08-16T00:00:00Z"
  },
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2026-08-17T00:00:00Z"
}
```

### 用户注册
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "newuser",
  "email": "newuser@example.com",
  "password": "password123",
  "displayName": "新用户"
}
```

## 菜谱接口

### 获取菜谱列表
```http
GET /api/recipes?category=快手菜&page=1&pageSize=20
Authorization: Bearer {token}
```

**响应**:
```json
[
  {
    "id": 1,
    "name": "番茄炒蛋",
    "description": "经典家常菜谱",
    "instructions": "1. 番茄切块...",
    "preparationTime": 15,
    "difficulty": "Easy",
    "servings": 2,
    "category": "快手菜",
    "imageUrl": null,
    "isFavorite": false,
    "createdAt": "2026-08-16T00:00:00Z",
    "recipeIngredients": [
      {
        "ingredientId": 1,
        "quantity": "2",
        "unit": "个",
        "ingredient": {
          "id": 1,
          "name": "番茄",
          "category": "蔬菜"
        }
      }
    ]
  }
]
```

### 根据食材推荐菜谱
```http
GET /api/recipes/by-ingredients?ingredientIds=1,2,3
Authorization: Bearer {token}
```

### 创建菜谱（仅管理员）
```http
POST /api/recipes
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "红烧肉",
  "description": "肥而不腻",
  "instructions": "1. 猪肉切块...",
  "preparationTime": 90,
  "difficulty": "Medium",
  "servings": 4,
  "category": "硬菜",
  "ingredients": [
    {
      "ingredientId": 3,
      "quantity": "500",
      "unit": "克"
    }
  ]
}
```

### 收藏/取消收藏
```http
POST /api/recipes/{id}/favorite
Authorization: Bearer {token}
```

## 食材接口

### 获取食材列表
```http
GET /api/ingredients?category=蔬菜
Authorization: Bearer {token}
```

### 获取低库存食材
```http
GET /api/ingredients/low-stock
Authorization: Bearer {token}
```

**响应**:
```json
[
  {
    "id": 1,
    "name": "番茄",
    "category": "蔬菜",
    "stockQuantity": 3,
    "expiryDate": "2026-08-20"
  }
]
```

### 创建食材（仅管理员）
```http
POST /api/ingredients
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "新鲜的番茄",
  "category": "蔬菜",
  "description": "有机番茄",
  "stockQuantity": 10,
  "expiryDate": "2026-08-30"
}
```

## 订单接口

### 获取订单列表
```http
GET /api/orders?page=1&pageSize=20
Authorization: Bearer {token}
```

### 创建订单
```http
POST /api/orders
Authorization: Bearer {token}
Content-Type: application/json

{
  "dishName": "番茄炒蛋",
  "request": "少盐"
}
```

### 更新订单状态（仅管理员）
```http
PUT /api/orders/{id}/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": "Approved"
}
```

**状态值**:
- `Pending` - 待处理
- `Approved` - 已通过
- `Rejected` - 已拒绝

### 获取用户订单
```http
POST /api/orders/by-user
Authorization: Bearer {token}
```

## 菜单接口

### 获取菜单列表
```http
GET /api/menus?date=2026-08-16&type=Dinner
Authorization: Bearer {token}
```

### 获取今日菜单
```http
GET /api/menus/today?type=Dinner
Authorization: Bearer {token}
```

### 创建菜单（仅管理员）
```http
POST /api/menus
Authorization: Bearer {token}
Content-Type: application/json

{
  "date": "2026-08-16",
  "type": "Dinner",
  "notes": "家人聚餐",
  "recipeIds": [1, 2, 3]
}
```

### 发布菜单（仅管理员）
```http
PUT /api/menus/{id}/publish
Authorization: Bearer {token}
```

## AI 接口（预留）

### AI 菜谱推荐
```http
POST /api/ai/recommend
Authorization: Bearer {token}
Content-Type: application/json

{
  "ingredientIds": [1, 2, 3],
  "preferences": {
    "spicy": false,
    "quick": true
  }
}
```

### AI 生成周菜单
```http
POST /api/ai/menu
Authorization: Bearer {token}
Content-Type: application/json

{
  "ingredientIds": [1, 2, 3],
  "preferences": {},
  "days": 7
}
```

### AI 营养分析
```http
POST /api/ai/nutrition
Authorization: Bearer {token}
Content-Type: application/json

{
  "recipeIds": [1, 2, 3]
}
```

## 错误响应

### 400 Bad Request
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "请求参数错误",
  "status": 400,
  "errors": {
    "username": ["用户名不能为空"]
  }
}
```

### 401 Unauthorized
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "未授权",
  "status": 401
}
```

### 403 Forbidden
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
  "title": "禁止访问",
  "status": 403,
  "detail": "需要管理员权限"
}
```

### 404 Not Found
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "资源不存在",
  "status": 404
}
```

### 500 Internal Server Error
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "服务器错误",
  "status": 500,
  "detail": "内部错误详情"
}
```

## 分页参数

所有列表接口支持分页：
- `page`: 页码（默认 1）
- `pageSize`: 每页数量（默认 20，最大 100）

## 排序参数

部分接口支持排序：
- `sortBy`: 排序字段（如 `createdAt`, `name`）
- `sortOrder`: 排序方向（`asc` 或 `desc`）

## 过滤器

### 菜谱过滤器
- `category`: 菜谱分类
- `difficulty`: 难度等级
- `minTime`: 最小准备时间
- `maxTime`: 最大准备时间

### 食材过滤器
- `category`: 食材分类
- `isActive`: 是否可用
- `lowStock`: 是否库存不足

## 速率限制

- 未认证用户：60 请求/分钟
- 认证用户：300 请求/分钟
- 管理员：1000 请求/分钟

超额响应：
```http
HTTP/1.1 429 Too Many Requests
Retry-After: 30
```

## Swagger 文档

启动后端服务后访问：
```
http://localhost:5000/swagger
```

可直接在浏览器中测试所有 API 接口。

---

**文档版本**: v1.0
**最后更新**: 2026-08-16
