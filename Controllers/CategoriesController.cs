using API_12.Data;
using API_12.DTOs;
using API_12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_12.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        ApplicationDbContext context = new ApplicationDbContext();
        [HttpPost("")]

        public IActionResult Create(CreateCategory request)
        {
            var category = new Category() { 
            Name = request.Name
            };
            context.Categories.Add(category);
            context.SaveChanges();
            return Ok(new { message = "success" });
        }

        [HttpDelete("")]
        public IActionResult Delete(int id)
        {
            var product = context.Categories.Find(id);
            context.Categories.Remove(product);
            return Ok(new { message = "success" });

        }

        [HttpPatch ("{id}")]
        public IActionResult Update(int id ,Category request ) {

            var category = context.Categories.Find(id);
            category.Name = request.Name;
            context.SaveChanges();
            return Ok(new { message = "success" });

        }
        [HttpGet("")]
        public IActionResult GetAll()
        {
            var categories = context.Categories.ToList();
            var catsDto = new List<CreateCategory>();
            foreach (var cat in categories)
            {
                catsDto.Add(new CreateCategory()
                {
                    Name = cat.Name
                });
            }
            return Ok(new { categories = catsDto });
        }






        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
         
            var category = context.Categories.Find(id);
            var DtoCategory = new CreateCategory()
            {
                Name = category.Name 
            };
            return Ok(new { DtoCategory });
        }
    }
}
