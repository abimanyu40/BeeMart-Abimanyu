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
    [Route("api/v1/payment-methods")]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly BeeMartDbContext _context;

        public PaymentMethodsController(BeeMartDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<PaymentMethodDto>>> GetAll()
        {
            var methods = await _context.LtPaymentMethods
                .Where(m => m.Stsrc)
                .OrderBy(m => m.IdPaymentMethod)
                .Select(m => new PaymentMethodDto
                {
                    IdPaymentMethod = m.IdPaymentMethod,
                    MethodName = m.MethodName
                })
                .ToListAsync();

            return Ok(methods);
        }
    }
}
