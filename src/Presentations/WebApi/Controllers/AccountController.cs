using Core.Exceptions;
using Data.Mongo.Collections;
using Identity.Models;
using Identity.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Models.DTOs.Account;
using Models.ResponseModels; // Assuming ErrorResponse and BaseResponse are here
using Services.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace WebApi.Controllers
{
    /// <summary>
    /// Controller for managing user accounts and authentication
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Tags("Account Management")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILoginLogService _loginLogService;
        private readonly IConfiguration _configuration;
        public AccountController(IAccountService accountService, ILoginLogService loginLogService, IConfiguration configuration)
        {
            _accountService = accountService;
            _loginLogService = loginLogService;
            _configuration = configuration;
        }
        string GetFrontEndUrl()
        {
            // Assuming the frontend URL is stored in appsettings.json
            return _configuration["AppSettings:FrontendBaseUrl"] ?? "http://localhost:3000"; // Default to localhost if not set
        }
        private string GetTraceId() => System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        /// <summary>
        /// Authenticates a user with email and password
        /// </summary>
        /// <param name="request">The authentication credentials</param>
        /// <response code="200">Returns the authentication result with JWT token</response>
        /// <response code="400">If the credentials are invalid (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpPost("authenticate")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BaseResponse<AuthenticationResponse>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> AuthenticateAsync(AuthenticationRequest request)
        {
            try
            {
                var result = await _accountService.AuthenticateAsync(request);

                // Assuming AuthenticationResponse has Succeeded and Errors/Message properties
                // or similar to BaseResponse
                if (result == null || !result.Succeeded)
                {
                    string errorMessage = "Authentication failed.";
                    if (result?.Errors != null && result.Errors.Any())
                    {
                        errorMessage = string.Join("; ", result.Errors);
                    }
                    else if (!string.IsNullOrEmpty(result?.Message))
                    {
                        errorMessage = result.Message;
                    }

                    var errorResponse = new ErrorResponse(
                        status: StatusCodes.Status400BadRequest,
                        title: "Authentication Failed",
                        detail: errorMessage,
                        instance: HttpContext.Request.Path,
                        type: "/errors/authentication-failed"
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }

                // mongo usage example
                LoginLog log = new()
                {
                    LoginTime = DateTime.UtcNow, // Use UtcNow for server-side timestamps
                    UserEmail = request.Email
                };
                await _loginLogService.Add(log);

                return Ok(result);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Authentication Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred during authentication.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }

        /// <summary>
        /// Registers a new user in the system
        /// </summary>
        /// <param name="request">The registration details</param>
        /// <response code="200">Returns registration result with confirmation details</response>
        /// <response code="400">If the registration details are invalid (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BaseResponse<string>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var uri = GetFrontEndUrl();
                var result = await _accountService.RegisterAsync(request, uri);

                if (!result.Succeeded)
                {
                    var errorResponse = new ErrorResponse(
                        status: StatusCodes.Status400BadRequest,
                        title: "Registration Failed",
                        detail: result.Message ?? (result.Errors != null && result.Errors.Any() ? string.Join("; ", result.Errors) : "Could not register the user."),
                        instance: HttpContext.Request.Path,
                        type: "/errors/registration-failed"
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }
                result.Message = "Registration successful. Please check your email to confirm your account.";
                return Ok(result);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Registration Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred during registration.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }

        /// <summary>
        /// Confirms a user's email address
        /// </summary>
        /// <param name="userId">The user's ID</param>
        /// <param name="code">The confirmation code sent to the user's email</param>
        /// <response code="200">Returns the confirmation result</response>
        /// <response code="400">If the confirmation details are invalid (returns a structured error)</response>
        /// <response code="404">If the user is not found (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpGet("confirmEmail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BaseResponse<string>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> ConfirmEmailAsync([FromQuery] string userId, [FromQuery] string code)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
                {
                    var errorResponse = new ErrorResponse(
                        status: StatusCodes.Status400BadRequest,
                        title: "Invalid Input",
                        detail: "User ID and code are required.",
                        instance: HttpContext.Request.Path,
                        type: "/errors/invalid-input"
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }

                var result = await _accountService.ConfirmEmailAsync(userId, code);

                // This check for null might indicate user not found, depending on service implementation.
                // If ApiException(StatusCode=404) is thrown by the service for "not found", this null check might not be needed.
                // Assuming the service returns null or a specific BaseResponse state for "not found" if not throwing ApiException.
                if (result == null) // Or specific check like result.UserNotFound == true if service indicates this way
                {
                    var errorResponse = new ErrorResponse(
                        status: StatusCodes.Status404NotFound,
                        title: "User Not Found",
                        detail: $"User with ID '{userId}' not found or code is invalid.", // Be cautious with reflecting userId
                        instance: HttpContext.Request.Path,
                        type: "/errors/user-not-found"
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }

                if (!result.Succeeded)
                {
                    // Check if the service specifically indicated a "User Not Found" scenario
                    // This depends on how _accountService.ConfirmEmailAsync signals a 404 vs a 400
                    // If it always returns 400 for failure, then this block is fine.
                    // If it could return a Succeeded=false with a message indicating user not found, then status code might need adjustment
                    int statusCode = StatusCodes.Status400BadRequest;
                    string errorTitle = "Confirmation Failed";
                    string errorType = "/errors/confirmation-failed";

                    // Example: if message indicates user not found, change to 404
                    if (result.Message != null && result.Message.ToLower().Contains("user not found"))
                    {
                        statusCode = StatusCodes.Status404NotFound;
                        errorTitle = "User Not Found";
                        errorType = "/errors/user-not-found";
                    }

                    var errorResponse = new ErrorResponse(
                        status: statusCode,
                        title: errorTitle,
                        detail: result.Message ?? (result.Errors != null && result.Errors.Any() ? string.Join("; ", result.Errors) : "The confirmation code is invalid or has expired."),
                        instance: HttpContext.Request.Path,
                        type: errorType
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }
                result.Message = "Email confirmed successfully. You can now log in.";
                return Ok(result);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode, // Could be 404 if ApiException is used for User Not Found
                   title: "Confirmation Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error" // Or map ex.StatusCode to a more specific type
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred during email confirmation.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }

        /// <summary>
        /// Resends the email confirmation link to a user
        /// </summary>
        /// <param name="userEmail">The email of the user to resend confirmation</param>
        /// <response code="200">Returns the result of the resend operation</response>
        /// <response code="400">If the email is invalid (returns a structured error)</response>
        /// <response code="404">If the user with the email is not found (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpPost("resendEmailConfirmation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BaseResponse<string>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> ResendEmailConfirmationAsync(string userEmail)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userEmail))
                {
                    var errorResponse = new ErrorResponse(
                       status: StatusCodes.Status400BadRequest,
                       title: "Invalid Input",
                       detail: "User email is required for resending confirmation.",
                       instance: HttpContext.Request.Path,
                       type: "/errors/invalid-input"
                   )
                    { TraceId = GetTraceId() };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }

                var uri = GetFrontEndUrl();
                var result = await _accountService.ResendEmailConfirmationAsync(userEmail, uri);

                if (!result.Succeeded)
                {
                    var errorResponse = new ErrorResponse(
                        status: StatusCodes.Status404NotFound, // Assuming service returns 404 for user not found
                        title: "Resend Confirmation Failed",
                        detail: result.Message ?? (result.Errors != null && result.Errors.Any() ? string.Join("; ", result.Errors) : "Could not resend the confirmation email."),
                        instance: HttpContext.Request.Path,
                        type: "/errors/resend-confirmation-failed"
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }
                return Ok(result);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Resend Confirmation Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred while resending the email confirmation.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }


        /// <summary>
        /// Initiates the password reset process for a user
        /// </summary>
        /// <param name="request">The forgot password request containing the user's email</param>
        /// <response code="200">Password reset email has been sent successfully (or process initiated)</response>
        /// <response code="400">If the email is invalid (returns a structured error)</response>
        /// <response code="404">If the user with the email is not found (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpPost("forgotPassword")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.Email))
                {
                    var errorResponse = new ErrorResponse(
                       status: StatusCodes.Status400BadRequest,
                       title: "Invalid Input",
                       detail: "Email is required.",
                       instance: HttpContext.Request.Path,
                       type: "/errors/invalid-input"
                   )
                    { TraceId = GetTraceId() };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }

                var uri = GetFrontEndUrl();
                // Assuming ForgotPasswordAsync throws ApiException for known errors (e.g., user not found, invalid email format)
                // If it returns a BaseResponse, adjust logic similar to RegisterAsync
                await _accountService.ForgotPasswordAsync(request, uri);
                // Typically, for forgot password, you might not want to reveal if an email exists.
                // So, a 200 OK is often returned even if the email isn't found, to prevent email enumeration.
                // If the service throws an exception for "user not found", that logic is handled by catch (ApiException ex)
                return Ok(new BaseResponse<string> { Succeeded = true, Message = "If an account with that email exists, a password reset link has been sent." });
            }
            catch (ApiException ex)
            {
                // If ex.StatusCode is 404, it means user not found.
                // If it's 400, it could be invalid email or other validation.
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Forgot Password Error",
                   detail: ex.Message, // Service should provide appropriate message
                   instance: HttpContext.Request.Path,
                   type: ex.StatusCode == StatusCodes.Status404NotFound ? "/errors/user-not-found" : "/errors/forgot-password-failed"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred while processing the forgot password request.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }

        /// <summary>
        /// Resets a user's password using the token received via email
        /// </summary>
        /// <param name="request">The reset password details</param>
        /// <response code="200">Returns the password reset result</response>
        /// <response code="400">If the reset details are invalid (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpPost("resetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BaseResponse<string>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> ResetPasswordAsync(ResetPasswordRequest request)
        {
            try
            {
                var result = await _accountService.ResetPasswordAsync(request);
                if (!result.Succeeded)
                {
                    var errorResponse = new ErrorResponse(
                        status: StatusCodes.Status400BadRequest,
                        title: "Password Reset Failed",
                        detail: result.Message ?? (result.Errors != null && result.Errors.Any() ? string.Join("; ", result.Errors) : "Could not reset the password."),
                        instance: HttpContext.Request.Path,
                        type: "/errors/reset-password-failed"
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }
                return Ok(result);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Password Reset Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred during password reset.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }

        /// <summary>
        /// Refreshes an expired JWT token
        /// </summary>
        /// <param name="request">The refresh token request</param>
        /// <response code="200">Returns a new JWT token and refresh token</response>
        /// <response code="400">If the tokens are invalid (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpPost("refreshToken")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BaseResponse<AuthenticationResponse>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> RefreshTokenAsync(RefreshTokenRequest request)
        {
            try
            {
                var result = await _accountService.RefreshTokenAsync(request);
                if (!result.Succeeded)
                {
                    var errorResponse = new ErrorResponse(
                       status: StatusCodes.Status400BadRequest,
                       title: "Token Refresh Failed",
                       detail: result.Message ?? (result.Errors != null && result.Errors.Any() ? string.Join("; ", result.Errors) : "Invalid token or refresh token."),
                       instance: HttpContext.Request.Path,
                       type: "/errors/token-refresh-failed"
                   )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }
                return Ok(result);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Token Refresh Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred while refreshing the token.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }

        /// <summary>
        /// Logs out a user and invalidates their tokens
        /// </summary>
        /// <param name="userEmail">The email of the user to log out</param>
        /// <response code="200">Returns the logout result</response>
        /// <response code="400">If the email is invalid or logout fails (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>
        [HttpGet("logout")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BaseResponse<string>))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> LogoutAsync(string userEmail)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userEmail))
                {
                    var errorResponse = new ErrorResponse(
                       status: StatusCodes.Status400BadRequest,
                       title: "Invalid Input",
                       detail: "User email is required for logout.",
                       instance: HttpContext.Request.Path,
                       type: "/errors/invalid-input"
                   )
                    { TraceId = GetTraceId() };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }

                var result = await _accountService.LogoutAsync(userEmail);
                if (!result.Succeeded)
                {
                    var errorResponse = new ErrorResponse(
                        status: StatusCodes.Status400BadRequest, // Or another appropriate code if service indicates
                        title: "Logout Failed",
                        detail: result.Message ?? (result.Errors != null && result.Errors.Any() ? string.Join("; ", result.Errors) : "Could not log out the user."),
                        instance: HttpContext.Request.Path,
                        type: "/errors/logout-failed"
                    )
                    {
                        TraceId = GetTraceId()
                    };
                    return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
                }
                return Ok(result);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Logout Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred during logout.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }
        /// <summary>
        /// Retrieve the current logged-in user
        /// /// </summary>
        /// <response code="200">Returns the current user email</response>
        /// <response code="404">If the user is not found (returns a structured error)</response>
        /// <response code="500">If an unexpected error occurs</response>

        [HttpGet("currentUser")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ErrorResponse))]
        public async Task<IActionResult> GetCurrentUserAsync()
        {
            try
            {
                var user = await _accountService.GetCurrentUserAsync();
                return Ok(user);
            }
            catch (ApiException ex)
            {
                var errorResponse = new ErrorResponse(
                   status: ex.StatusCode,
                   title: "Current User Error",
                   detail: ex.Message,
                   instance: HttpContext.Request.Path,
                   type: "/errors/api-error"
               )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = ex.StatusCode };
            }
            catch (Exception ex)
            {
                // Log the exception (ex)
                var errorResponse = new ErrorResponse(
                    status: StatusCodes.Status500InternalServerError,
                    title: "Internal Server Error",
                    detail: "An unexpected error occurred while retrieving the current user.",
                    instance: HttpContext.Request.Path,
                    type: "/errors/internal-server-error"
                )
                { TraceId = GetTraceId() };
                return new ObjectResult(errorResponse) { StatusCode = errorResponse.Status };
            }
        }


        // This method is not used by any action, but kept as it was in the original code.
        private string GenerateIPAddress()
        {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"];
            else
                return HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
        }
    }
}