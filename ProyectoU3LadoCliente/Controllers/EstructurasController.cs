using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoU3LadoCliente.Services;

namespace ProyectoU3LadoCliente.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstructurasController : ControllerBase
    {
        private readonly EstructurasService service;

        public EstructurasController(EstructurasService service)
        {
            this.service = service;
        }
        
        [HttpGet]
        public IActionResult Get()
        {
            var info = service.GetInformacion();
            return Ok(info);   
        }
    }
}
