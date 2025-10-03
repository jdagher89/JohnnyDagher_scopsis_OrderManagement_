
using Core.Domain.Entities;
using Core.Domain.Interfaces;
using System.Text;
using static Application.DTOs.Auth.AuthDTOs;
using static Application.Services.UtilsService;

namespace Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _users;
        private readonly IUnitOfWork _uow;

        public AuthService(IUserRepository users, IUnitOfWork uow)
        {
            _users = users;
            _uow = uow;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest req, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(req.Name)) throw new ArgumentException("Name required");
            if (string.IsNullOrWhiteSpace(req.Email)) throw new ArgumentException("Email required");
            if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
                throw new ArgumentException("Password length >= 6");

            var existing = await _users.GetByEmailAsync(req.Email.Trim().ToLowerInvariant(), ct);
            if (existing is not null) throw new InvalidOperationException("Email already registered");

            var user = new User(req.Name.Trim(), req.Email.Trim().ToLowerInvariant(), PasswordHasher.Hash(req.Password));
            await _users.AddAsync(user, ct);
            await _uow.SaveChangesAsync(ct);
            return new RegisterResponse(user.Id, user.Name, user.Email);
        }
        public async Task<LoginResponse> LoginAsync(LoginRequest req, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                throw new ArgumentException("Email and password are required");

            var user = await _users.GetByEmailAsync(req.Email.Trim().ToLowerInvariant(), ct);
            if (user == null)
                throw new InvalidOperationException("Invalid email or password");

            var hash = PasswordHasher.Hash(req.Password);
            if (user.PasswordHash != hash)
                throw new InvalidOperationException("Invalid email or password");

            return new LoginResponse(user.Id, user.Name, user.Email);
        }
        public async Task<List<User>> GetAllAsync(CancellationToken ct = default)
        {
            return await _users.ListAsync(ct);
        }
    }
}

