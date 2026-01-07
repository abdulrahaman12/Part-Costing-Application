using DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using webapi.Middlewares;

var builder = WebApplication.CreateBuilder(args);
var configurationBuilder = new ConfigurationBuilder()
    .SetBasePath(builder.Environment.ContentRootPath);


IConfigurationRoot configuration;

if (builder.Environment.IsDevelopment())
{
    configuration = configurationBuilder.AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true)
        .Build();
}
else
{
    configuration = configurationBuilder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();
}
// Add services to the container.

builder.Services.AddControllers();

// Enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost3000",
        builder =>
        {
            builder.WithOrigins("https://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

//Configure Azure AD authentication and authorization
builder.Services.AddMicrosoftIdentityWebApiAuthentication(configuration);
builder.Services.AddAuthorization();


// Retrieve connection string from configuration
string? connectionString = configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddTransient<UserRoleClaim>();

//builder.Services.AddScoped<IMiddleware, UserRoleClaim>();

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
else
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}

app.UseExceptionHandler("/Error");

app.UseCors("AllowLocalhost3000");

app.UseHttpsRedirection();

app.MapFallbackToFile("index.html");

app.UseUserRoleClaimMiddleware();

app.UseAuthorization();

//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllers()
//        .RequireAuthorization(); // Require authorization for all API endpoints
//});
app.MapControllers();//.RequireAuthorization();

app.Run();
