using Application.Services;
using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Context;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTests.Mocks;
using static Application.Services.UtilsService;

namespace UnitTests
{
    public class AuthServiceTests
    {
        private readonly AppDbContext _db;
        private readonly AuthService _authService;
        private readonly IUnitOfWork _IUOFW;
        private readonly ICurrentUserRepository _CurrentUserRepository;

        public AuthServiceTests()
        {

            var options = new DbContextOptionsBuilder<AppDbContext>()
           .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique for each test
           .Options;

            var fakeCurrentUser = new FakeCurrentUserService();

            _db = new AppDbContext(options, fakeCurrentUser);

            // 🧪 Seed users like Program.cs
            _db.Users.Add(new User("admin", "testuser@scopsis.com", PasswordHasher.Hash("P@Ssw0Rd")));
            _db.SaveChanges();

            var userRepo = new UserRepository(_db);
            var _IUOFW = new UnitOfWorkRepository(_db);
            _authService = new AuthService(userRepo, _IUOFW);
        }

        [Fact]
        public async Task LoginAsync_Should_Succeed_For_Valid_User()
        {
            // Arrange
            var request = new Application.DTOs.Auth.AuthDTOs.LoginRequest
            ("testuser@scopsis.com", "P@Ssw0Rd");

            // Act
            var response = await _authService.LoginAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal("testuser@scopsis.com", response.Email);
        }

        [Fact]
        public async Task LoginAsync_Should_Fail_For_Invalid_Credentials()
        {
            // Arrange
            var request = new  Application.DTOs.Auth.AuthDTOs.LoginRequest
            ("wrong", "wrong");

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.LoginAsync(request));
        }
    }
}
