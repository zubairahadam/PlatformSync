using Microsoft.EntityFrameworkCore;
using PlatformSync.Data;
using PlatformSync.Helpers;
using PlatformSync.Models;
using PlatformSync.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add services to the container.
//builder.Services.Configure<LoginRequest>(builder.Configuration.GetSection("LoginCredential"));
builder.Services.AddHttpClient<AuthService>(client =>
{
    client.BaseAddress =
        new Uri("http://test-demo.aemenersol.com");
});

builder.Services.AddHttpClient<PlatformWellService>(client =>
{
    client.BaseAddress =
        new Uri("http://test-demo.aemenersol.com");
});

builder.Services.AddSingleton<TokenStore>();
builder.Services.AddScoped<SyncService>();

builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(MappingProfile));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
