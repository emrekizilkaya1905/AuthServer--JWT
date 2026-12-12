using SharedLibrary.Configuration;
using SharedLibrary.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddBearerOpenApi();
builder.Services.Configure<CustomTokenOptions>(builder.Configuration.GetSection("TokenOption"));
var tokenOptions = builder.Configuration.GetRequiredSection("TokenOption").Get<CustomTokenOptions>()
              ?? throw new InvalidOperationException("TokenOption configuration is missing.");
builder.Services.AddCustomTokenAuth(tokenOptions);
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AnkaraPolicy", policy => policy.RequireClaim("city", "Ankara"));
  
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MiniApp1.API v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
