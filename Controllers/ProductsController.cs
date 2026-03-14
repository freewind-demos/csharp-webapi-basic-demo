using Microsoft.AspNetCore.Mvc;

namespace CsharpWebapiBasicDemo.Controllers
{
    /// <summary>
    /// 产品控制器 - 展示更多路由和参数绑定示例
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // 模拟产品数据
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "笔记本电脑", Price = 5999, Category = "电子产品" },
            new Product { Id = 2, Name = "无线鼠标", Price = 99, Category = "电子产品" },
            new Product { Id = 3, Name = "办公椅", Price = 499, Category = "家具" }
        };

        /// <summary>
        /// GET /api/products - 获取所有产品
        /// </summary>
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(_products);
        }

        /// <summary>
        /// GET /api/products/{id}/details - 嵌套路由示例
        /// 展示：多级路由
        /// </summary>
        [HttpGet("{id}/details")]
        public IActionResult GetProductDetails(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            // 返回更详细的信息
            return Ok(new
            {
                product.Id,
                product.Name,
                product.Price,
                product.Category,
                InStock = true,
                Description = $"{product.Name} - 这是一款优质的{product.Category}"
            });
        }

        /// <summary>
        /// GET /api/products/category/{category} - 按分类查询
        /// 展示：路由参数与查询字符串结合
        /// </summary>
        [HttpGet("category/{category}")]
        public IActionResult GetByCategory(string category, [FromQuery] int? minPrice)
        {
            var query = _products.Where(p => p.Category == category);

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            return Ok(query.ToList());
        }

        /// <summary>
        /// POST /api/products/batch - 批量创建产品
        /// 展示：接收数组参数
        /// </summary>
        [HttpPost("batch")]
        public IActionResult CreateBatch([FromBody] List<Product> products)
        {
            if (products == null || products.Count == 0)
            {
                return BadRequest(new { message = "请提供产品列表" });
            }

            int startId = _products.Max(p => p.Id);
            foreach (var product in products)
            {
                product.Id = ++startId;
                _products.Add(product);
            }

            return CreatedAtAction(nameof(GetProducts), new { message = $"成功创建 {products.Count} 个产品" });
        }
    }

    /// <summary>
    /// 产品模型
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Category { get; set; } = "";
    }
}
