using Microsoft.AspNetCore.Mvc;

namespace CsharpWebapiBasicDemo.Controllers
{
    /// <summary>
    /// 演示 ASP.NET Core Web API 基础功能
    /// 包含：路由、控制器、JSON返回、参数绑定
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // 模拟数据源（实际项目中应使用数据库）
        private static List<Models.User> _users = new List<Models.User>
        {
            new Models.User { Id = 1, Name = "张三", Email = "zhangsan@example.com" },
            new Models.User { Id = 2, Name = "李四", Email = "lisi@example.com" },
            new Models.User { Id = 3, Name = "王五", Email = "wangwu@example.com" }
        };

        /// <summary>
        /// GET /api/users - 获取所有用户
        /// 展示：简单路由、返回 JSON 数组
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_users);
        }

        /// <summary>
        /// GET /api/users/{id} - 根据ID获取用户
        /// 展示：路由参数绑定
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound(new { message = $"用户 ID {id} 不存在" });
            }
            return Ok(user);
        }

        /// <summary>
        /// GET /api/users/search?name=xxx - 查询用户
        /// 展示：查询字符串参数绑定
        /// </summary>
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return BadRequest(new { message = "请提供搜索关键词" });
            }

            var results = _users.Where(u => u.Name.Contains(name)).ToList();
            return Ok(results);
        }

        /// <summary>
        /// POST /api/users - 创建用户
        /// 展示：FromBody 参数绑定（JSON 请求体）
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] Models.User user)
        {
            if (user == null || string.IsNullOrEmpty(user.Name))
            {
                return BadRequest(new { message = "用户名不能为空" });
            }

            // 自动生成 ID
            user.Id = _users.Max(u => u.Id) + 1;
            _users.Add(user);

            // 返回 201 Created 和新创建的资源
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        /// <summary>
        /// PUT /api/users/{id} - 更新用户
        /// 展示：路由参数 + FromBody 组合绑定
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Models.User updatedUser)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound(new { message = $"用户 ID {id} 不存在" });
            }

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;

            return Ok(user);
        }

        /// <summary>
        /// DELETE /api/users/{id} - 删除用户
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return NotFound(new { message = $"用户 ID {id} 不存在" });
            }

            _users.Remove(user);
            return Ok(new { message = "删除成功" });
        }
    }
}
