using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Extensions;


var builder = WebApplication.CreateBuilder(args);

// 1. Basic setup
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. Custom Extensions
builder.Services.AddFrontendCors();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddCustomRateLimiting();
builder.Services.AddCustomAuthorization(); 

// 3. Database connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. Forwarded Headers
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
}); // helper function to extract the IP from X-Forwarded-For


var app = builder.Build();

app.UseForwardedHeaders(); // <-- Must be before RateLimiter

// 4. Pipeline: Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();