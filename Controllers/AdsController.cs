using AdsBoardApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AdsBoardApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdsController : ControllerBase
    {
        private readonly IAdsService _svc;

        public AdsController(IAdsService svc)
        {
            _svc = svc;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? q, [FromQuery] string? category)
        {
            return Ok(await _svc.GetAllAsync(q, category));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ad = await _svc.GetByIdAsync(id);
            return ad is null ? NotFound() : Ok(ad);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Ad ad)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var created = await _svc.CreateAsync(ad);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Ad ad)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var ok = await _svc.UpdateAsync(id, ad);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _svc.DeleteAsync(id) ? NoContent() : NotFound();
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile? file, [FromForm] string data)
        {
            var created = await _svc.CreateWithFileAsync(data, file);
            return created is null
                ? BadRequest("Invalid ad data")
                : CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPut("upload/{id:int}")]
        public async Task<IActionResult> UploadUpdate(
            int id,
            [FromForm] IFormFile? file,
            [FromForm] string data)
        {
            var ok = await _svc.UpdateWithFileAsync(id, data, file);
            return ok ? NoContent() : NotFound();
        }
    }
}
