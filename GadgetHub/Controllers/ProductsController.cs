using GadgetHub.Data;
using GadgetHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public ProductsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            return Ok(dbContext.Products.ToList());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetProductById(int id)
        {
            var product = dbContext.Products.Find(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public IActionResult AddProduct(Product model)
        {
            dbContext.Products.Add(model);
            dbContext.SaveChanges();
            return Ok(model);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateProduct(int id, Product model)
        {
            var product = dbContext.Products.Find(id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Description = model.Description;
            product.Price = model.Price;

            dbContext.SaveChanges();
            return Ok(product);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = dbContext.Products.Find(id);
            if (product == null) return NotFound();

            dbContext.Products.Remove(product);
            dbContext.SaveChanges();
            return Ok();
        }
    }
}
