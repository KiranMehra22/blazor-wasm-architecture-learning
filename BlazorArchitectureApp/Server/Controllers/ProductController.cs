using BlazorArchitectureApp.Models;
using BlazorArchitectureApp.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlazorArchitectureApp.Server.Controllers
{
    [ApiController]
    [Route("~/api/product")]
    public class ProductController : ControllerBase
    {
        [HttpGet("~/api/products")]
        public IActionResult GetAllProducts()
        {
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = products.FirstOrDefault(m => m.Id == id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ProductInputModel model)
        {
            if (ModelState.IsValid)
            {
                var product = products[0];
                product.Title = model.Title!;
                product.Description = model.Description;
                product.Price = model.Price!.Value;
                return Ok(product);
            }
            return ValidationProblem(ModelState);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return NoContent();
        }

        List<ProductModel> products = new()
            {
                new ProductModel()
                {
                    Id = 1,
                    Title = "iPhone 9",
                    Description = "An apple mobile which is nothing like apple",
                    Price = 549,
                    Thumbnail = "images/product-1.svg",
                    Images = new List<string>()
                    {
                        "images/product-1.svg",
                        "images/product-1.svg",
                        "images/product-1.svg",
                        "images/product-1.svg"
                    }
                },
                new ProductModel()
                {
                    Id = 2,
                    Title = "iPhone X",
                    Description = "SIM-Free, Model A19211 6.5-inch Super Retina HD display with OLED technology A12 Bionic chip with ...",
                    Price = 899,
                    Thumbnail = "images/product-2.svg",
                    Images = new List<String>()
                    {
                        "images/product-2.svg",
                        "images/product-2.svg",
                        "images/product-2.svg",
                        "images/product-2.svg"
                    }
                },
                new ProductModel()
                {
                    Id = 3,
                    Title = "Samsung Universe 9",
                    Description = "Samsung's new variant which goes beyond Galaxy to the Universe",
                    Price = 1249,
                    Thumbnail = "images/product-3.svg",
                    Images = new List<string>()
                    {
                        "images/product-3.svg"
                    }
                },
                new ProductModel()
                {
                    Id = 4,
                    Title = "OPPOF19",
                    Description = "OPPO F19 is officially announced on April 2021.",
                    Price = 280,
                    Thumbnail = "images/product-4.svg",
                    Images = new List<string>()
                    {
                        "images/product-4.svg",
                        "images/product-4.svg",
                        "images/product-4.svg",
                        "images/product-4.svg",
                        "images/product-4.svg"
                    }
                },
            };
        
    }
}
