using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text;
using System.Text.Json;
using TicTacToe.Application.Context;
using TicTacToe.Application.User;
using TicTacToe.Domain.Entities;
using TicTacToe.Infrastructure.Context;
using TicTacToe.Tests.Extensions;
using Xunit;

namespace TicTacToe.Tests.Controller.UserControllerTests
{
    public class LoginUserControllerTests : ControllerTest
    {
        private string email = "user@example.com";
        private string password = "Test@1234";
        public LoginUserControllerTests(TestWebApplicationFactory factory) : base(factory)
        {
        }

        private string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password);

        [Fact]
        public async Task LoginUser_Success()
        {
            var context = CreateContext();
            var client = CreateClient();

            await AddUser(context);

             // Prepare request
             var requestBody = new LoginUserDto
            {
                Email = email,
                Password = password
            };

            var response = await client.PostAsync("/api/user/login", requestBody.AsJsonContent());

            response.EnsureSuccessStatusCode();

            // Verify user is marked as logged in
            var dbUser = context.Users.AsNoTracking().FirstOrDefault(u => u.Email == email);
            dbUser?.IsLoggedIn.Should().BeTrue();
        }

        [Fact]
        public async Task LoginUser_Failure_InvalidPassword()
        {
            var context = CreateContext();
            var client = CreateClient();
            await AddUser(context);

            var requestBody = new LoginUserDto
            {
                Email = email,
                Password = "WrongPassword"
            };

            var response = await client.PostAsync("/api/user/login", requestBody.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task LoginUser_Failure_UserNotFound()
        {
            var context = CreateContext();
            var client = CreateClient();
            var requestBody = new LoginUserDto
            {
                Email = "missing@example.com",
                Password = "AnyPassword"
            };

            var response = await client.PostAsync("/api/user/login", requestBody.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task LoginUser_Failure_InvalidPayload()
        {
            var context = CreateContext();
            var client = CreateClient();
            var requestBody = new LoginUserDto
            {
                Email = "user@example.com"
            };

            var response = await client.PostAsync("/api/user/login", requestBody.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        private async Task AddUser(EntityContext context)
        {
            context.Users.Add(new User
            {
                FirstName = "Test",
                LastName = "User",
                Email = email,
                Password = HashPassword(password)
            });

            await context.SaveChangesAsync();
        }
    }
}
