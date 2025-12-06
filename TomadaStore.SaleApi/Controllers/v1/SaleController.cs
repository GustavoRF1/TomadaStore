using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TomadaStore.Models.DTOs.Sale;
using TomadaStore.SaleApi.Services.Interfaces;

namespace TomadaStore.SaleApi.Controllers.v1
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ILogger<SaleController> _logger;
        private readonly ISaleService _saleService;

        public SaleController(ILogger<SaleController> logger, ISaleService saleService)
        {
            _logger = logger;
            _saleService = saleService;
        }

        [HttpPost("customer/{idCustomer}/product/{idProduct}")]
        public async Task<IActionResult> CreateSaleAsync(int idCustomer, string idProduct)
        {
            _logger.LogInformation("Creating a new sale");

            await _saleService.CreateSaleAsync(idCustomer, idProduct);

            return Ok("Sale created sucessfully.");
        }
    }
}
