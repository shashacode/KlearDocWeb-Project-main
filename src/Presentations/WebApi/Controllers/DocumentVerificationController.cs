using System;
using System.IO;
using System.Threading.Tasks;
using Agents.Interfaces;
using Agents.Models;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models.DTOs.Email;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentVerificationController(IDocumentVerificationAgentService documentVerificationAgentService, IEmailService emailService) : ControllerBase
    {
        [HttpPost("verify-document")]
        public async Task<IActionResult> VerifyDocument([FromForm] IFormCollection request)
        {
            var imageFile = request.Files[0];
            var UserImage = request.Files[1];
            var documentType = request["documentType"];
            var KDID = request["KDID"];
            var documentTypeEnum = Enum.Parse<DocumentVerificationType>(documentType);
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
            DocumentVerificationRequest documentVerificationRequest = new()
            {
                DocumentType = documentTypeEnum,
                ImageBytes = imageBytes,
                UserImageBytes = userImageBytes,
                KDID = long.Parse(KDID)
            };
            return Ok(await documentVerificationAgentService.VerifyDocumentAsync(documentVerificationRequest));
        }
        [HttpPost("verify-kdid-with-face")]
        public async Task<IActionResult> VerifyKdidWithFace([FromForm] IFormCollection request)
        {
            var imageFile = request.Files[0];
            var KDID = request["KDID"];
            using var memoryStream = new MemoryStream();
            await imageFile.CopyToAsync(memoryStream);
            var imageBytes = memoryStream.ToArray();
            return Ok(await documentVerificationAgentService.VerifyKdidWithFace(imageBytes, long.Parse(KDID)));
        }
        [HttpGet("AskForUserInfo")]
        public async Task<IActionResult> AskForUserInfo(long kdid, string email, string fullname)
        {
            var htmlView = KlearDocEmailTemplates.GenerateVerificationRequestEmail(
               fullname,
              kdid.ToString(),
               "Awesome Bank Inc.",
               "Authorize a large fund transfer of $5,000.",
                "abc123xyz789" // This token can be used for one-time link validation
           );
            var plainText = KlearDocEmailTemplates.GeneratePlainTextVerificationRequestEmail(
               fullname,
              kdid.ToString(),
               "Awesome Bank Inc.",
               "Authorize a large fund transfer of $5,000.",
                "abc123xyz789" // This token can be used for one-time link validation
           );
            var emailRequest = new EmailRequest()
            {
                Body = plainText,
                To = email,
                Subject = "Bank Verification request",
                HtmlView = htmlView
            };
            await emailService.SendAsync(emailRequest);
            return Ok();
        }
    }
}
