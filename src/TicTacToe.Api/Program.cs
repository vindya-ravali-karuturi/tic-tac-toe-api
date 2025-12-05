using Microsoft.EntityFrameworkCore;
using TicTacToe.Api.Filters;
using TicTacToe.Application;
using TicTacToe.Application.Context;
using TicTacToe.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers((options) =>
{
   options.Filters.Add<ApiExceptionFilterAttribute>();
});

builder.Services.AddDbContext<EntityContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Entities")));

builder.Services.AddScoped<IEntityContext>(provider => provider.GetRequiredService<EntityContext>());

builder.Services.AddApplicationLayer();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EntityContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
