using Microsoft.AspNetCore.Mvc;
using Recorderfy.Service.Picture.BILL.Interfaces;
using Recorderfy.Service.Picture.DAL.DTO;

namespace Recorderfy.Picture.Service.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FotosController : ControllerBase
    {
        private readonly IFotoService _fotoService;

        public FotosController(IFotoService fotoService)
        {
            _fotoService = fotoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _fotoService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var foto = await _fotoService.GetByIdAsync(id);
            return foto is null ? NotFound() : Ok(foto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FotoDTO foto)
        {
            var created = await _fotoService.CreateAsync(foto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<JsonResult> Update(Guid id, [FromBody] FotoUpdateDTO foto)
        {
            var result = await _fotoService.UpdateAsync(foto, id);
            var message = result ? "Foto updated successfully." : "Foto not found.";
            var status = result ? 200 : 404;

            Response.StatusCode = status;
            return new JsonResult(new { message, status });
        }

        [HttpDelete("{id}")]
        public async Task<JsonResult> Delete(Guid id)
        {
            var deleted = await _fotoService.DeleteAsync(id);
            var message = deleted ? "Foto deleted successfully." : "Foto not found.";
            var status = deleted ? 200 : 404;

            Response.StatusCode = status;
            return new JsonResult(new { message, status });
        }
    }
}
