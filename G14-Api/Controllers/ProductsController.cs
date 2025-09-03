using G14_Api.Models;
using G14_Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G14_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IRepository<ProductModel> _repository;

        public ProductsController(IRepository<ProductModel> productRepository)
        {
            _repository = productRepository;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductModel product)
        {
           if(product == null)
               return BadRequest();

           await _repository.AddAsync(product);
           await _repository.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductModel product)
        {
            if (id != product.Id)
                return BadRequest();

            var existingProduct = await _repository.GetByIdAsync(id);

            if (existingProduct == null)
                return NotFound();

            _repository.Update(product);

            try
            {
                await _repository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict("ouve um conflito de concorrencia");
            }
            return NoContent();
        }
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var product = await _repository.GetByIdAsync(id);
                if (product == null)
                    return NotFound();

                _repository.Delete(product);
                await _repository.SaveChangesAsync();

                return NoContent();
        }
    }
}
