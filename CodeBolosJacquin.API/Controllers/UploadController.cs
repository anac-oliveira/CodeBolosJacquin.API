using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeBolosJacquin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public UploadController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
     
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload ([FromForm]UploadRequestViewModel request)
        {
            var file = request.File;

            // Verificar se o arquivo é nulo ou vazio
            if (file == null || file.Length == 0)
               return BadRequest("Arquivo não informado.");

            var uploadsFolder = Path.Combine
                (_environment.ContentRootPath, "Uploads");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileName(file.FileName);

            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var fileStream = System.IO.File.Create(filePath);

            await file.CopyToAsync(fileStream);

            var relativePath = $"Uploads/{fileName}";
             
            return Ok(new 
            { 
                CaminhoImagem = relativePath
            });
        }

    }
}
