using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly BeeMartDbContext _context;

        public ProductsController(BeeMartDbContext context)
        {
            _context = context;
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<ProductDto>>> Search([FromQuery] string? q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return Ok(new List<ProductDto>());
            }

            var query = q.Trim().ToLower();

            // Requirement: "Fitur pencarian barang harus menampilkan maksimal 10 data dari database yang memiliki nama serupa dengan kata kunci yang dicari."
            var products = await _context.MsProducts
                .Where(p => p.Stsrc && p.Name.ToLower().Contains(query))
                .OrderBy(p => p.Name)
                .Take(10)
                .Select(p => new ProductDto
                {
                    IdProduct = p.IdProduct,
                    Name = p.Name,
                    Weight = p.Weight,
                    Stock = p.Stock,
                    Price = p.Price,
                    Discount = p.Discount
                })
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetById(string id)
        {
            var p = await _context.MsProducts.FirstOrDefaultAsync(x => x.IdProduct == id && x.Stsrc);
            if (p == null) return NotFound();

            return Ok(new ProductDto
            {
                IdProduct = p.IdProduct,
                Name = p.Name,
                Weight = p.Weight,
                Stock = p.Stock,
                Price = p.Price,
                Discount = p.Discount
            });
        }
    }
}
