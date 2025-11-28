using AutoMapper;
using Microsoft.Extensions.Logging;
using User.Domain.CONSTANTS;
using User.Domain.DTOs;
using User.Domain.Interfaces;
using User.Domain.IRepositories;
using User.Domain.Models;

namespace User.Application.Services.Auth
{
    public class AuthService(IRepository repository, ILogger<AuthService> logger, IMapper mapper) : IAuthService
    {
        public Task<ApiResponse<TokenDtoResponse>> AuthenticateAsync(TokenDto dto)
        {
            var response = new ApiResponse<TokenDtoResponse>();

            logger.LogInformation("Authentication attempt for user: {User}", dto.User);

            // Mock authentication (replace with DB lookup later)
            if (dto.User == "prashant.sukhsagar@marlabs.com" && dto.Password == "admin")
            {
                logger.LogInformation("User authenticated successfully: {User}", dto.User);

                var tokenDtoResponse = new TokenDtoResponse
                {
                    Disabled = 0,
                    EmailAddr = "Prashant.sukhsagar@marlabs.com",
                    FName = "Prashant",
                    LName = "Kumar",
                    IsLocked = false,
                    Homepage = "Dashboard",
                    IsLoggedIn = null,
                    LastLogin = DateTime.Now,
                    Mobile = "8660151010",
                    Roles = "Admin",
                    SessionTimeout = 30,
                    Token = null, // Add JWT later if needed
                    TokenExpiry = DateTime.Now.AddMinutes(45),
                    UserID = 114247,
                    PSalt = "c6mrI2lYv4OGohwoULCZ2A==",
                    PHash = "c6mrI2lYv4OGohwoULCZ2A=="
                };

                response.Status = Constant.ApiResponse_Success;
                response.Message = "Login successful.";
                response.Data = tokenDtoResponse;

                return Task.FromResult(response);
            }

            // Authentication failed
            logger.LogWarning("Authentication failed: Invalid credentials for user {User}", dto.User);
            response.Status = Constant.ApiResponse_Error;
            response.Message = "Invalid username or password.";
            return Task.FromResult(response);
        }

        public async Task<bool> IsUserLockedAsync(string username, int providerId)
        {
            logger.LogInformation("IsUserLockedAsync attempt for user: {User}", username);
            return false;
        }
    }
}
