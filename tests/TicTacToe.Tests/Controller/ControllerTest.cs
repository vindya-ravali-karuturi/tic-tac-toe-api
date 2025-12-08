using Microsoft.Extensions.DependencyInjection;
using TicTacToe.Infrastructure.Context;

namespace TicTacToe.Tests.Controller
{
    public abstract class ControllerTest : IClassFixture<TestWebApplicationFactory>, IAsyncLifetime
    {
        protected readonly TestWebApplicationFactory Factory;

        protected ControllerTest(TestWebApplicationFactory factory)
        {
            Factory = factory;
            Factory.DatabaseName = $"TestDb_{Guid.NewGuid()}"; ;
        }

        protected HttpClient CreateClient(string bearerToken = "YOUR_BEARER_TOKEN")
        {
            var client = Factory.CreateClient();

            if (!string.IsNullOrEmpty(bearerToken))
            {
                client.DefaultRequestHeaders.Authorization =
                      new System.Net.Http.Headers.AuthenticationHeaderValue("Test");
            }

            return client;
        }

        protected EntityContext CreateContext()
        {
            var scope = Factory.Services.CreateScope();
            return scope.ServiceProvider.GetRequiredService<EntityContext>();
        }
        public async Task InitializeAsync()
        {
            await ClearDatabaseAsync();
        }

        public Task DisposeAsync() => Task.CompletedTask;

        protected virtual async Task ClearDatabaseAsync()
        {
            using var scope = Factory.Services.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<EntityContext>();

            ctx.Users.RemoveRange(ctx.Users);
            ctx.Game.RemoveRange(ctx.Game);
            ctx.GamePlayer.RemoveRange(ctx.GamePlayer);
            ctx.GameMove.RemoveRange(ctx.GameMove);

            await ctx.SaveChangesAsync();
        }
    }
}
