using Microsoft.AspNetCore.Mvc;
using Ulgen.Core.Application.DTOs;
using Ulgen.Core.Application.Interfaces;

namespace Ulgen.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EntitiesController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            throw new ArgumentNullException();
        }
    }
}
