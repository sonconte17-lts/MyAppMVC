using Microsoft.AspNetCore.Mvc;
using MyAppMVC.Models;

namespace MyAppMVC.Controllers;

public class ProductController : Controller
{
    private static readonly List<Category> Categories = new()
    {
        new Category { Id = 1, Name = "Toyota" },
        new Category { Id = 2, Name = "Honda" },
        new Category { Id = 3, Name = "Mazda" },
        new Category { Id = 4, Name = "Ford" },
        new Category { Id = 5, Name = "Hyundai" },
        new Category { Id = 6, Name = "Kia" }
    };

    private static readonly List<Product> Products = new()
    {
        new Product
        {
            Id = 1, Name = "Toyota Camry 2025", Image = "car1.svg",
            Price = 1200000000, SalePrice = 1100000000, CategoryId = 1,
            Description = "Toyota Camry là mẫu sedan hiện đại, nội thất tiện nghi và khả năng vận hành ổn định.",
            Status = "Còn hàng", CreatedAt = new DateTime(2026, 8, 1, 12, 0, 0)
        },
        new Product
        {
            Id = 2, Name = "Honda Civic 2025", Image = "car2.svg",
            Price = 900000000, SalePrice = 850000000, CategoryId = 2,
            Description = "Honda Civic mang phong cách thể thao, tiết kiệm nhiên liệu và nhiều công nghệ hiện đại.",
            Status = "Còn hàng", CreatedAt = new DateTime(2026, 8, 2, 12, 0, 0)
        },
        new Product
        {
            Id = 3, Name = "Mazda CX-5", Image = "car3.svg",
            Price = 950000000, SalePrice = 890000000, CategoryId = 3,
            Description = "Mazda CX-5 nổi bật với thiết kế sang trọng, không gian rộng rãi và nhiều tính năng an toàn.",
            Status = "Còn hàng", CreatedAt = new DateTime(2026, 8, 3, 12, 0, 0)
        },
        new Product
        {
            Id = 4, Name = "Ford Ranger", Image = "car4.svg",
            Price = 850000000, SalePrice = 790000000, CategoryId = 4,
            Description = "Ford Ranger là mẫu bán tải mạnh mẽ, phù hợp cho công việc và di chuyển hằng ngày.",
            Status = "Còn hàng", CreatedAt = new DateTime(2026, 8, 4, 12, 0, 0)
        },
        new Product
        {
            Id = 5, Name = "Hyundai Tucson", Image = "car5.svg",
            Price = 1050000000, SalePrice = 990000000, CategoryId = 5,
            Description = "Hyundai Tucson sở hữu thiết kế trẻ trung, không gian rộng và nhiều tiện nghi.",
            Status = "Còn hàng", CreatedAt = new DateTime(2026, 8, 5, 12, 0, 0)
        },
        new Product
        {
            Id = 6, Name = "Kia Sportage", Image = "car6.svg",
            Price = 1000000000, SalePrice = 940000000, CategoryId = 6,
            Description = "Kia Sportage có thiết kế thể thao, công nghệ tiên tiến và trải nghiệm lái hiện đại.",
            Status = "Còn hàng", CreatedAt = new DateTime(2026, 8, 6, 12, 0, 0)
        }
    };

    [HttpGet]
    public IActionResult Index(int? categoryId)
    {
        var result = categoryId.HasValue
            ? Products.Where(p => p.CategoryId == categoryId.Value).ToList()
            : Products.ToList();

        ViewBag.Categories = Categories;
        ViewBag.CategoryId = categoryId;
        return View(result);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();

        ViewBag.Category = Categories.FirstOrDefault(c => c.Id == product.CategoryId);
        return View(product);
    }
}
