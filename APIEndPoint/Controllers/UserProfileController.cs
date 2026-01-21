using APIEndPoint.Common;
using ChatApp.Services.DTOs.UserDTOs.Auth;
using ChatApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace APIEndPoint.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController
    (
        IProfileService _profileService
    ) : ControllerBase
    {
        #region Admin API - 2
        //[Authorize(Roles = "2")] 
        [HttpGet("GetAllUser")]
        public async Task<IActionResult> GetAllUser()
        {
            var user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            try
            {
                var users = await _profileService.GetAllUser();

                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = "Lấy danh sách người dùng thành công",
                    Data = users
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
        //[Authorize(Roles = "2")] 
        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> DeleteUser([FromQuery] int userId)
        {
            var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            try
            {
                var (result, message) = await _profileService.DeleteUser(userId);
                return Ok(new ApiResponse
                {
                    Success = result,
                    Message = message,
                    Data = ""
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
        #endregion

        [HttpGet("GetDetailInfo")]
        public async Task<IActionResult> GetDetailInfo([FromQuery] int userId)
        {
            try
            {
                var userInfo = await _profileService.GetDetailInfo(userId);
                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = "Lấy thông tin người dùng thành công",
                    Data = userInfo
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
        [HttpPut("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserProfile request)
        {
            try
            {
                var result = await _profileService.UpdateInfo(request);
                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = "Update successfully",
                    Data = result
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
    }
}
/*
         public async Task<IActionResult> GetAllUser()
        {
            var user = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            try
            {
                var users = await _profileService.GetAllUser();

                return Ok(new ApiResponse
                {
                    Success = true,
                    Message = "Lấy danh sách người dùng thành công",
                    Data = new
                    {
                        UserId = user,
                        Role = userRole
                    }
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
        */