using Microsoft.AspNetCore.Mvc;

namespace CsharpWebapiBasicDemo.Controllers
{
    /// <summary>
    /// Hello 控制器 - 展示最简单的 API 端点
    /// </summary>
    [ApiController]
    [Route("api/hello")]
    public class HelloController : ControllerBase
    {
        /// <summary>
        /// GET /api/hello - 最简单的返回
        /// </summary>
        [HttpGet]
        public IActionResult SayHello()
        {
            return Ok(new { message = "Hello, World!" });
        }

        /// <summary>
        /// GET /api/hello/{name} - 带参数的简单返回
        /// 展示：路由参数
        /// </summary>
        [HttpGet("{name}")]
        public IActionResult SayHelloTo(string name)
        {
            return Ok(new { message = $"Hello, {name}!" });
        }

        /// <summary>
        /// GET /api/hello/greet?name=xxx - 查询字符串示例
        /// 展示：FromQuery 参数绑定
        /// </summary>
        [HttpGet("greet")]
        public IActionResult Greet([FromQuery] string? name)
        {
            string greeting = string.IsNullOrEmpty(name) ? "Guest" : name;
            return Ok(new { message = $"Welcome, {greeting}!" });
        }
    }
}
