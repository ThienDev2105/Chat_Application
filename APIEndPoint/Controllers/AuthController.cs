using APIEndPoint.Common;
using ChatApp.BusinessObjects;
using ChatApp.Services.DTOs.UserDTOs.Auth;
using ChatApp.Services.Interfaces;
using ChatApp.Services.Services;
using ChatApp.Services.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace APIEndPoint.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController
    (
        TokenProvider _provider,
        IConfiguration _configuration,
        IAuthService _authService
    ) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
        {
            try
            {
                if (request.Email == null || request.Password == null)
                {
                    return BadRequest("Vui long nhap dung!");
                }
                string pattern = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";
                if (!Regex.IsMatch(request.Email, pattern))
                {
                    return BadRequest("nội dung không hợp lệ!");
                }
                UserInfo account = null;

                var CurrentUser = await _authService.GetLogin(request);

                if (CurrentUser == null)
                {
                    return BadRequest("Sai Thông tin đăng nhập!");
                }

                account = new UserInfo
                {
                    Email = CurrentUser.Email,
                    UserId = CurrentUser.UserId,
                    Role = CurrentUser.Role
                };

                var issuer = _configuration["JWT:Issuer"];
                var audience = _configuration["JWT:Audience"];

                var token = _provider.GenerateToken(account, audience, issuer);
                return Ok(
                    new ApiResponse
                    {
                        Success = true,
                        Data = new IdentityResponse
                        {
                            Token = token,
                            Role = account.Role,
                            UserId = account.UserId,
                            User = CurrentUser
                        }
                    }
                );
            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = e.Message,
                });
            }

        }
        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            
            try
            {
                var result = await _authService.Register(request);

                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = "Lấy danh sách người dùng thành công",
                    Data = result.response
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = ex.Message,
                });
            }
        }

        //[HttpPost("refresh")]
        //public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        //{
        //    // Lấy refresh token từ body
        //    var refreshToken = request.RefreshToken;
        //    if (string.IsNullOrEmpty(refreshToken))
        //    {
        //        refreshToken = Request.Cookies["refreshToken"];
        //    }

        //    if (string.IsNullOrEmpty(refreshToken))
        //    {
        //        return BadRequest(new { message = "Refresh token is required" });
        //    }

        //    try
        //    {
        //        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        //        var result = await _tokenService.RefreshTokens(refreshToken, ipAddress); // Trả về AT mới và RT mới

        //        // Set new refresh token as http-only cookie
        //        SetRefreshTokenCookie(result.Item2.Token);

        //        return Ok(new AuthResponse { AccessToken = result.Item1, RefreshToken = result.Item2.Token });
        //    }
        //    catch (ApplicationException ex)
        //    {
        //        return Unauthorized(new { message = ex.Message });
        //    }
        //}

        //[HttpPost("logout")]
        //public async Task<IActionResult> Logout()
        //{
        //    var refreshToken = Request.Cookies["refreshToken"];
        //    if (string.IsNullOrEmpty(refreshToken))
        //    {
        //        return BadRequest(new { message = "No refresh token found in cookie" });
        //    }

        //    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        //    try
        //    {
        //        await _tokenService.RevokeRefreshToken(refreshToken, ipAddress, "Logged out");
        //        // Clear refresh token cookie
        //        Response.Cookies.Delete("refreshToken");
        //        return Ok(new { message = "Logged out successfully" });
        //    }
        //    catch (ApplicationException ex)
        //    {
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        //private void SetRefreshTokenCookie(string token)
        //{
        //    var cookieOptions = new CookieOptions
        //    {
        //        HttpOnly = true,
        //        Expires = DateTime.UtcNow.AddDays(double.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"]!)),
        //        IsEssential = true,
        //        Secure = true,
        //        SameSite = SameSiteMode.Strict
        //    };
        //    Response.Cookies.Append("refreshToken", token, cookieOptions);
        //}
    }
}
