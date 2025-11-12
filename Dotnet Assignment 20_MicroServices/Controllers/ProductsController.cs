using Dotnet_Assignment_20_MicroServices.Models;
using Dotnet_Assignment_20_MicroServices.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Dotnet_Assignment_20_MicroServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepo _repo;

        public ProductsController(IProductRepo repo)
        {
            _repo = repo;
        }

      
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Product> products = (List<Product>)_repo.GetAll();
            return Ok(products);
        }

       
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Product product = _repo.GetById(id);
            if (product == null)
            {
                return NotFound("Product not found");
            }
            return Ok(product);
        }

      
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (product == null)
            {
                return BadRequest("Product is null");
            }

            Product created = _repo.Create(product);
            return CreatedAtAction("GetById", new { id = created.Id }, created);
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, Product product)
        {
            Product existing = _repo.GetById(id);
            if (existing == null)
            {
                return NotFound("Product not found");
            }

            existing.Name = product.Name;
            existing.Price = product.Price;

            _repo.Update(existing);

            return NoContent();
        }

       
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            Product existing = _repo.GetById(id);
            if (existing == null)
            {
                return NotFound("Product not found");
            }

            _repo.Delete(id);

            return NoContent();
        }
    }
}
