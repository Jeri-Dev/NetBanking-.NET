using NetBanking.DTOs;
using NetBanking.Entities;
using NetBanking.Repositories;

namespace NetBanking.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;
        private readonly JwtService _jwtService;

        public AuthService(UserRepository userRepository,JwtService jwtService )
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<UserDTO> RegisterAsync (RegisterDTO dto)
        {     
            var existingUser = await _userRepository.FindByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                throw new Exception("Email already in use");
            }

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            user.IsActive = true;
            user.CreatedAt = DateTime.UtcNow;

            await _userRepository.CreateAsync(user);

            var userDto = new UserDTO
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsActive = user.IsActive
            };

            return userDto;
        }

        public async Task<string> LoginAsync(LoginDTO dto) {

            var existingUser = await _userRepository.FindByEmailAsync(dto.Email);

            if (existingUser == null)
            {
                throw new Exception("User does not exists");
            }

            var isValidPassword = BCrypt.Net.BCrypt.Verify(dto.Password, existingUser.PasswordHash);

            if (!isValidPassword)
            {
                throw new Exception("Invalid credentials");
            }

            existingUser.LastLoginAt = DateTime.UtcNow;


            var token = _jwtService.GenerateToken(existingUser);

            await _userRepository.UpdateAsync(existingUser);

            return token;

        }
    }
}
