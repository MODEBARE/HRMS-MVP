using Microsoft.AspNetCore.Mvc;

namespace Hrms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileUploadController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public FileUploadController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpPost("profile-picture")]
    public async Task<IActionResult> UploadProfilePicture(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded");

        string folder = Path.Combine(_env.WebRootPath, "uploads/profile-pictures");
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string extension = Path.GetExtension(file.FileName);
        string filename = $"{Guid.NewGuid()}{extension}";
        string filePath = Path.Combine(folder, filename);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        string url = $"/uploads/profile-pictures/{filename}";

        return Ok(new
        {
            FileName = filename,
            FileUrl = url
        });
    }
}