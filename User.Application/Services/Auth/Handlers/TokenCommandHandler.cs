using AutoMapper;
using MediatR;
using Microsoft.Extensions.Configuration;
using User.Application.Services.Auth.Commands;
using User.Domain.CONSTANTS;
using User.Domain.Interfaces;
using User.Domain.Models;
using User.Domain.Utilities;

namespace User.Application.Services.Auth.Handlers
{
    public class TokenCommandHandler(
        IAuthService authService,
        ITokenService tokenService,
        IConfiguration configuration,
        IPasswordHasher passwordHasher,
        IMapper mapper) : IRequestHandler<TokenCommand, ApiResponse<AuthModel>>
    {
        private readonly IAuthService _authService = authService;
        private readonly ITokenService _tokenService = tokenService;
        private readonly IConfiguration _configuration = configuration;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IMapper _mapper = mapper;

        public async Task<ApiResponse<AuthModel>> Handle(TokenCommand request, CancellationToken cancellationToken)
        {
            var response = new ApiResponse<AuthModel>();

            // Validate command
            if (request == null)
            {
                response.Status = Constant.ApiResponse_Error;
                response.Message = "Invalid request.";
                return response;
            }

            // Validate DTO
            if (request.TokenDto == null)
            {
                response.Status = Constant.ApiResponse_Error;
                response.Message = "Login data cannot be null.";
                return response;
            }

            if (string.IsNullOrWhiteSpace(request.TokenDto.User))
            {
                response.Status = Constant.ApiResponse_Error;
                response.Message = "Username is required.";
                return response;
            }

            if (string.IsNullOrWhiteSpace(request.TokenDto.Password))
            {
                response.Status = Constant.ApiResponse_Error;
                response.Message = "Password is required.";
                return response;
            }

            // Authenticate user
            var userResponse = await _authService.AuthenticateAsync(request.TokenDto);

            if (userResponse == null || userResponse.Data == null)
            {
                response.Status = Constant.ApiResponse_Error;
                response.Message = "User not found.";
                return response;
            }

            var user = userResponse.Data;

            // Compute password hash
            //var decryptedPassword = CryptoHelper.DecryptAes(request.TokenDto.Password);
            //var computedHash = _passwordHasher.ComputePHash(decryptedPassword, user.PSalt);

            //if (computedHash != user.PHash)
            //{
            //    response.Status = Constant.ApiResponse_Error;
            //    response.Message = "Invalid username or password.";
            //    return response;
            //}

            // Successful authentication
            var authModel = _mapper.Map<AuthModel>(user);

            var (token, jti, exp) = _tokenService.GenerateToken(request.TokenDto.User, user.Roles == "admin" ? 1 : 0);

            authModel.Token = token;
            authModel.Jti = jti;
            authModel.TokenExpiry = exp;
            authModel.SessionTimeout = Convert.ToInt32(_configuration["Jwt:SessionTimeout"]);
            authModel.IsAdmin = user.Roles == "Admin";

            // Update last login
            user.LastLogin = DateTime.UtcNow;

            // populate final response
            response.Data = authModel;
            response.Status = Constant.ApiResponse_Success;
            response.Message = "Authentication successful.";

            return response;
        }
    }
}
