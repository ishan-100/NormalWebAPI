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
        public async Task<IActionResult> GetAllBrands()
        {
            var brands = await brandService.GetAllBrands();
            return Ok(brands);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrandById(int id)
        {
            var brand = await brandService.GetBrandById(id);
            if (brand == null)
            {
                return NotFound($"Brand not found.");
            }
            return Ok(brand);
        }
    }
}
