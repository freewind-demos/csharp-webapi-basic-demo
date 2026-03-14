# csharp-webapi-basic-demo

## 简介

本 Demo 展示 ASP.NET Core Web API 的核心功能，包括路由配置、控制器创建、JSON 数据返回和参数绑定等基础知识点。

## 基本原理

### 什么是 ASP.NET Core Web API？

ASP.NET Core 是微软推出的跨平台 .NET 框架，Web API 是其中的重要组成部分，用于构建 RESTful 风格的 HTTP 服务。

### 核心概念

- **控制器（Controller）**：处理 HTTP 请求的类，继承自 ControllerBase
- **路由（Routing）**：将 URL 映射到具体的控制器方法
- **HTTP 方法**：GET（获取）、POST（创建）、PUT（更新）、DELETE（删除）
- **参数绑定**：从路由、查询字符串、请求体中获取参数

## 启动和使用

### 环境要求

- .NET 6.0 或更高版本

### 安装和运行

```bash
cd CsharpWebapiBasicDemo
dotnet run
```

服务启动后，默认访问地址为：`http://localhost:5000`

## 教程

### 1. 项目结构

```
CsharpWebapiBasicDemo/
├── Program.cs              # 应用入口
├── Models/
│   └── User.cs            # 用户模型
└── Controllers/
    ├── UsersController.cs # 用户接口
    ├── ProductsController.cs # 产品接口
    └── HelloController.cs # 简单示例
```

### 2. Program.cs 核心代码

```csharp
var builder = WebApplication.CreateBuilder(args);

// 添加控制器服务
builder.Services.AddControllers();

var app = builder.Build();

// 启动 Web API
app.MapControllers();

app.Run();
```

关键点说明：
- `AddControllers()`：注册控制器服务到依赖注入容器
- `MapControllers()`：自动注册所有控制器的路由

### 3. 创建控制器

控制器是处理 HTTP 请求的核心类：

```csharp
[ApiController]           // 标记这是 API 控制器
[Route("api/[controller]")] // 设置路由模板
public class UsersController : ControllerBase
{
    [HttpGet]             // 处理 GET 请求
    public IActionResult GetAll()
    {
        return Ok(_users); // 返回 200 和 JSON 数据
    }
}
```

关键特性：
- `[ApiController]`：提供自动模型验证和行为
- `[Route("api/[controller]")]`：自动将类名转换为 URL（如 Users -> /api/users）
- 继承 `ControllerBase` 提供 HTTP 响应方法

### 4. 路由详解

ASP.NET Core 支持多种路由方式：

#### 4.1 路由模板参数

```csharp
[HttpGet("{id}")]  // URL: /api/users/1
public IActionResult GetById(int id) { }
```

`{id}` 是路由参数，会自动绑定到方法参数。

#### 4.2 查询字符串参数

```csharp
[HttpGet("search")]
public IActionResult Search([FromQuery] string? name) { }
```

URL: `/api/users/search?name=张三`

`[FromQuery]` 明确指定从查询字符串获取参数。

#### 4.3 请求体参数（JSON）

```csharp
[HttpPost]
public IActionResult Create([FromBody] User user) { }
```

`[FromBody]` 指定从请求体解析 JSON 数据。

#### 4.4 嵌套路由

```csharp
[HttpGet("{id}/details")]  // URL: /api/products/1/details
public IActionResult GetProductDetails(int id) { }
```

### 5. 返回类型

#### 5.1 返回 JSON

```csharp
return Ok(user);        // 200 OK，返回 JSON
return NotFound();      // 404 未找到
return BadRequest();    // 400 请求错误
```

#### 5.2 返回 201 Created

```csharp
return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
```

这会返回 201 状态码，并在响应头中包含新资源的 URL。

### 6. 参数绑定完整示例

```csharp
/// <summary>
/// 综合示例：展示各种参数绑定方式
/// </summary>
[HttpPut("{id}")]  // id 来自路由
public IActionResult Update(int id, [FromBody] User user)
{
    // id = 路由参数
    // user = 请求体中的 JSON
    // [FromBody] 可以省略，因为 [ApiController] 会自动识别
}
```

## API 端点一览

### Hello 控制器

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/hello | 返回简单问候 |
| GET | /api/hello/{name} | 返回带姓名的问候 |
| GET | /api/hello/greet?name=xxx | 查询字符串示例 |

### Users 控制器

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/users | 获取所有用户 |
| GET | /api/users/{id} | 根据 ID 获取用户 |
| GET | /api/users/search?name=xxx | 按姓名搜索 |
| POST | /api/users | 创建用户（JSON） |
| PUT | /api/users/{id} | 更新用户（JSON） |
| DELETE | /api/users/{id} | 删除用户 |

### Products 控制器

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | /api/products | 获取所有产品 |
| GET | /api/products/{id}/details | 获取产品详情 |
| GET | /api/products/category/{category}?minPrice=xxx | 按分类查询 |
| POST | /api/products/batch | 批量创建产品 |

## 测试方法

使用 curl 测试：

```bash
# 获取所有用户
curl http://localhost:5000/api/users

# 获取单个用户
curl http://localhost:5000/api/users/1

# 搜索用户
curl "http://localhost:5000/api/users/search?name=张"

# 创建用户
curl -X POST http://localhost:5000/api/users \
  -H "Content-Type: application/json" \
  -d '{"name":"赵六","email":"zhaoliu@example.com"}'

# 更新用户
curl -X PUT http://localhost:5000/api/users/1 \
  -H "Content-Type: application/json" \
  -d '{"name":"张三更新","email":"new@example.com"}'

# 删除用户
curl -X DELETE http://localhost:5000/api/users/1
```

## 关键代码详解

### UsersController.cs 核心结构

```csharp
[ApiController]                              // 1. 标记为 API 控制器
[Route("api/[controller]")]                  // 2. 定义路由模板
public class UsersController : ControllerBase // 3. 继承基类
{
    // 控制器逻辑
}
```

`[controller]` 会在运行时被替换为 `Users`（去掉 Controller 后缀）。

### 参数绑定优先级

当参数名称与路由参数相同时，会自动匹配：
1. 路由参数（如 `/api/users/{id}` 中的 id）
2. 查询字符串（如 `?name=xxx`）
3. 请求体（POST、PUT 的 JSON 数据）

## 注意事项

1. **端口号**：默认可能是 5000 或 5001，可在 launchSettings.json 中修改
2. **JSON 序列化**：ASP.NET Core 默认使用 System.Text.Json，性能优秀
3. **CORS**：如果前端跨域访问，需要配置 CORS 策略（本 demo 未涉及）
4. **模型验证**：[ApiController] 会自动验证带 [Required] 标记的属性
