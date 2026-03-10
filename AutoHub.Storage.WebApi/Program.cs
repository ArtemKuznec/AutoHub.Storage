using AutoHub.Storage.FS;
using AutoHub.Storage.FS.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPhotoService, PhotoService>();

builder.Services.Configure<StorageSettings>(builder.Configuration.GetSection("StorageSettings"));

var storagePath = builder.Configuration["StorageSettings:StoragePath"];

if (!string.IsNullOrEmpty(storagePath))
{
    try
    {
        if (!Directory.Exists(storagePath))
        {
            Directory.CreateDirectory(storagePath);
            Console.WriteLine($"Created storage directory: {storagePath}");
        }
        else
        {
            Console.WriteLine($"Storage directory exists: {storagePath}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error creating storage directory: {ex.Message}");
        var tempPath = Path.Combine(Path.GetTempPath(), "AutoHubStorage");
        Directory.CreateDirectory(tempPath);
        Console.WriteLine($"Using temporary storage: {tempPath}");

        storagePath = tempPath;
    }
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtOptions:SecretKey"])),
        ValidateIssuer = false,
        ValidateAudience = false,
    };
});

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
