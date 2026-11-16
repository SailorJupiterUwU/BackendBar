using BackendBar.Services;
using BackendBar.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BackendBar.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]

        public class ProveedoresController : ControllerBase
        {
            private readonly IProveedorService _proveedorService;

            public ProveedoresController(IProveedorService proveedorService)
            {
                _proveedorService = proveedorService;
            }

            [HttpPost]
            [Authorize(Roles = "Admin")]
            public async Task<ActionResult> AddProveedor([FromBody] Proveedor proveedor)
            {
                var newProveedor = await _proveedorService.AddProveedor(proveedor);

                return Ok(newProveedor);
            }


        }
    
}
