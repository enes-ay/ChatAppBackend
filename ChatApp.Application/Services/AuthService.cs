using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChatApp.Application.DTOs;
using ChatApp.Domain.Entities;
using ChatApp.Infrastructure.Repositories;
using BCrypt.Net;
using ChatApp.Infrastructure.Auth;

namespace ChatApp.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtTokenService _jwtService;

        public AuthService(IUserRepository userRepository, JwtTokenService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null) throw new UnauthorizedAccessException("Invalid credentials");

            var verified = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!verified) throw new UnauthorizedAccessException("Invalid credentials");

            var token = _jwtService.GenerateToken(user);
            return new AuthResponseDto { Token = token, UserId = user.Id };
        }

        public async Task RegisterAsync(string userName, string email, string password)
        {
            var exists = await _userRepository.GetByEmailAsync(email);
            if (exists != null) throw new InvalidOperationException("Email already exists");

            var user = new User
            {
                Email = email,
                UserName = userName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            };

            await _userRepository.CreateAsync(user);
            await _userRepository.SaveChangesAsync();
        }
    }
}
