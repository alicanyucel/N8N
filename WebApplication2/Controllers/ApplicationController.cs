using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public ApplicationsController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

  
  [HttpPost]
    public async Task<IActionResult> Submit([FromBody] ApplicationDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _httpClient.PostAsJsonAsync(
            "http://localhost:5678/webhook/d27bd3c3-e55e-4a3d-81bd-bd69779d7b20", dto);

        if (response.IsSuccessStatusCode)
            return Ok(new { message = "Veri n8n'e iletildi." });

        return StatusCode(500, "n8n entegrasyonu başarısız.");
    }
}

public class ApplicationDto
{
    public string FullName { get; set; }
    public string Email { get; set; }
    public string CvUrl { get; set; }
    public string Position { get; set; }
}
