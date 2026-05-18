using BCrypt.Net;

using FinFlow.Application.DTOs.Auth;
using FinFlow.Application.Interfaces;

using FinFlow_Domain.Entities;
using FinFlow_Domain.Interfaces;

namespace FinFlow.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            IUserRepository userRepository,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;

            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var exists = await _userRepository
                .UserExistsAsync(dto.Email);

            if (exists)
            {
                throw new Exception("User already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),

                Name = dto.Name,

                Email = dto.Email,

                PasswordHash = BCrypt.Net.BCrypt
                    .HashPassword(dto.Password)
            };

            await _userRepository.AddAsync(user);

            await _userRepository.SaveChangesAsync();

            return "Registration Successful";
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository
                .GetByEmailAsync(dto.Email);

            if (user == null)
            {
                throw new Exception("Invalid Email");
            }

            var isPasswordValid = BCrypt.Net.BCrypt
                .Verify(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                throw new Exception("Invalid Password");
            }

            return _jwtTokenGenerator
            .GenerateToken(user.Id, user.Email);
            }
    }
}