
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HotelLjubimci.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PoslovnoPraviloController : ControllerBase
    {
        private readonly IWebHostEnvironment _okruzenje;

        public PoslovnoPraviloController(
            IWebHostEnvironment okruzenje)
        {
            _okruzenje = okruzenje;
        }

        [HttpGet]
        public IActionResult UcitajPravilo()
        {
            string putanja = Path.Combine(
                _okruzenje.ContentRootPath,
                "Konfiguracija",
                "PoslovnoPravilo.json");

            if (!System.IO.File.Exists(putanja))
            {
                return NotFound("Fajl poslovnog pravila nije pronađen.");
            }

            string json = System.IO.File.ReadAllText(putanja);

            JsonDocument dokument = JsonDocument.Parse(json);

            return Ok(dokument.RootElement);
        }
    }
}
