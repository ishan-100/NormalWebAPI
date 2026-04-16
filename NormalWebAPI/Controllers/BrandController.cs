using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NormalWebAPI.Services;

namespace NormalWebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService brandService;

        public BrandController(IBrandService brandService)
        {
            this.brandService = brandService;
        }
        [HttpGet]
        public async Task<IActionResult> GtAllBrands()
        {
            var brands = await brandService.GetAllBrands();
            return Ok(brands);
        }
    }
}
