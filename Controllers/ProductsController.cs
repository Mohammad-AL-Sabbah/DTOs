using API_12.Data;
using API_12.DTOs;
using API_12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_12.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        ApplicationDbContext _context = new ApplicationDbContext();

        [HttpGet("")]

        public IActionResult GetAll()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }
        [HttpPost("")]
        public IActionResult Create(CreateProduct Request)
        {
            var products = new Product()
            {
                Name = Request.Name,
                Price = Request.Price,
                Description = Request.Description
            };
            _context.Products.Add(products);
            _context.SaveChanges();
            return Ok(new {message= "success" } );
        }
        [HttpDelete("")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            _context.Products.Remove(product);
            return Ok(new { message = "success" });
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Product Product)
        {
            var product = _context.Products.Find(id);
            product.Name = Product.Name;
            product.Price = Product.Price;
            product.Description = Product.Description;
            _context.SaveChanges();
            return Ok(new { message = "success" });
        }


    }
}
