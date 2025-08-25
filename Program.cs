using IT_Asset_ManagementAPI.Data;
using Microsoft.EntityFrameworkCore;

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Register DbContext with SQL Server
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
const string ClientCors = "ClientCors";
// ✅ Add CORS policy to allow Blazor WebAssembly frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy(ClientCors, policy =>
    policy.WithOrigins(
    "https://localhost:7191", // Blazor dev
    "http://localhost:7191",
    "https://it-asset-management-client.azurewebsites.net" // PROD client origin
    )
    .AllowAnyHeader()
    .AllowAnyMethod()
    // .AllowCredentials() // only if you send cookies/auth
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ✅ Enable CORS middleware before routing/authorization
app.UseCors(ClientCors);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
