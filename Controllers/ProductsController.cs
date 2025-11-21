using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop.Core.DTO;
using Shop.Core.Model;
using Shop.Infrastructure.Repository.Interfaces;

namespace ShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repo;

        public ProductsController(IProductRepository repo)
        {
            _repo = repo;
        }

        //Get all products
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _repo.GetAllAsync();
            return Ok(products);
        }

        //Get products by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product is null)
                return NotFound();
            return Ok(product);
        }

        // Create products
        [HttpPost]
        public async Task<IActionResult> Create(ProductDto dto)
        {
            var p = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Category = dto.Category,
                ImageUrl = dto.ImageUrl,
                Stock = dto.Stock,
                Description = dto.Description
            };

            await _repo.AddAsync(p);
            return Ok(p);
        }

        //Update products
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductDto dto)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product is null)
                return NotFound();

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Category = dto.Category;
            product.ImageUrl = dto.ImageUrl;
            product.Stock = dto.Stock;
            product.Description = dto.Description;

            await _repo.UpdateAsync(product);

            return Ok(product);
        }

        //Delete products by id
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product is null)
                return NotFound();

            await _repo.DeleteAsync(product);

            return Ok();
        }
    }
}
