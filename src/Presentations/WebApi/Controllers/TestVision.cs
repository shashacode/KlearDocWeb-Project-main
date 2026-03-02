using System;
using System.IO;
using System.Threading.Tasks;
using Agents.Interfaces;
using Agents.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Vision.Interfaces;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestVision(IVisionService visionService, IDocumentVerificationAgentService documentVerificationAgentService) : ControllerBase
    {
        [HttpPost("test-vision")]
        public async Task<IActionResult> Test([FromForm] IFormFile imageFile, [FromForm] IFormFile UserImage)
        {
            using var memoryStream = new MemoryStream();
            await imageFile.CopyToAsync(memoryStream);
            var imageBytes = memoryStream.ToArray();
            byte[] userImageBytes = null;
            if (UserImage != null)
            {
                using var userMemoryStream = new MemoryStream();
                await UserImage.CopyToAsync(userMemoryStream);
                userImageBytes = userMemoryStream.ToArray();
            }
            DocumentVerificationRequest request = new()
            {
                DocumentType = DocumentVerificationType.NinSlip,
                ImageBytes = imageBytes,
                UserImageBytes = userImageBytes
            };

            return Ok(await documentVerificationAgentService.VerifyDocumentAsync(request));
        }

    }
}
