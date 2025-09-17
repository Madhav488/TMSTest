using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using Tms.Api.Controllers;
using Tms.Api.Data;
using Tms.Api.Models;
using Tms.Api.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;

public class AuthControllerTests
{
    private IConfiguration GetTestConfig()
    {
        var dict = new Dictionary<string, string>
        {
            {"Jwt:Key", "supersecretkeysupersecretkey"},
            {"Jwt:Issuer", "testissuer"},
            {"Jwt:Audience", "testaudience"},
            {"Jwt:ExpiresMinutes", "60"}
        };
        return new ConfigurationBuilder().AddInMemoryCollection(dict).Build();
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenUserNotFound()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("Login_ReturnsUnauthorized_WhenUserNotFound")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            var hasher = new PasswordHasher<User>();
            var controller = new AuthController(context, hasher, GetTestConfig());

            var result = await controller.Login(new LoginRequest("nouser", "pw"));

            Assert.IsType<UnauthorizedObjectResult>(result.Result);
        }
    }
    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenPasswordIncorrect()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("Login_ReturnsUnauthorized_WhenPasswordIncorrect")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            var role = new Role { RoleId = 1, RoleName = "Administrator" };

            var user = new User
            {
                UserId = 1,
                Username = "test",
                Email = "test@example.com",       
                FirstName = "Test",               
                LastName = "User",              
                RoleId = 1,
                Role = role,
                CreatedOn = DateTime.UtcNow       
            };

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, "correctpassword");

            context.Roles.Add(role);
            context.Users.Add(user);
            context.SaveChanges();
        }

        using (var context = new TmsDbContext(options))
        {
            var hasher = new PasswordHasher<User>();
            var controller = new AuthController(context, hasher, GetTestConfig());

            var result = await controller.Login(new LoginRequest("test", "wrongpassword"));

            Assert.IsType<UnauthorizedObjectResult>(result.Result);
        }
    }



    [Fact]
    public void BlockRegister_ReturnsForbid()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("BlockRegister_ReturnsForbid")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            var hasher = new PasswordHasher<User>();
            var controller = new AuthController(context, hasher, GetTestConfig());

            var result = controller.BlockRegister();
            Assert.IsType<ForbidResult>(result);
        }
    }
}
