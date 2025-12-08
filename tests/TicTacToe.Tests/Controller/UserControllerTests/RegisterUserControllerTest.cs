using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text;
using System.Text.Json;
using TicTacToe.Application.Context;
using TicTacToe.Application.User;
using TicTacToe.Domain.Entities;
using TicTacToe.Infrastructure.Context;
using TicTacToe.Tests.Extensions;

namespace TicTacToe.Tests.Controller.UserControllerTests
{
    public class RegisterUserControllerTest : ControllerTest
    {

        public RegisterUserControllerTest(TestWebApplicationFactory factory) : base(factory)
        {

        }

        [Fact]
        public async Task RegisterUser_Success()
        {
            var context = CreateContext();
            var client = CreateClient();
            var requestBody = new RegisterUserDto
            {
                FirstName = "testuser",
                LastName = "testuser",
                Email="t@t.com",
                Password = "Test@1234"
            };
            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );
            var response = await client.PostAsync("/api/user/register", content);
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            Assert.Contains("User registered successfully", responseString);
        }

        [Fact]
        public async Task RegisterUser_Failure_IfUserExistsAlready()
        {
            var context = CreateContext();
            var client = CreateClient();
            var email = "duplicate@example.com";

            context.Users.Add(new User
            {
               FirstName = "Existing",
               LastName = "User",
               Password = "Existing@123",
               Email = email
            });

            await context.SaveChangesAsync();


            var requestBody = new RegisterUserDto
            {
                FirstName = "testuser",
                LastName = "testuser",
                Email = email,
                Password = "Test@1234"
            };
            var response = await client.PostAsync("/api/user/register", requestBody.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task RegisterUser_Failure_InValidPayload()
        {
            var context = CreateContext();
            var client = CreateClient();
            var requestBody = new RegisterUserDto
            {
                FirstName = "testuser",
                Email = "t@t.com",
                Password = "Test@1234"
            };
            var response = await client.PostAsync("/api/user/register", requestBody.AsJsonContent());

            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
