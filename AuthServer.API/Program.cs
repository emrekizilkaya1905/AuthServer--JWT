using AuthServer.API.Extensions;
using AuthServer.API.Validations;
using AuthServer.Core.Services;
using AuthServer.Services.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using SharedLibrary.Configuration;
using SharedLibrary.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthServerServices(builder.Configuration);

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.Configure<CustomTokenOptions>(builder.Configuration.GetSection("TokenOption"));
var tokenOptions = builder.Configuration.GetRequiredSection("TokenOption").Get<CustomTokenOptions>()
    ?? throw new InvalidOperationException("TokenOption configuration is missing.");
builder.Services.AddCustomTokenAuth(builder.Configuration, tokenOptions);

builder.Services.AddControllers();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "AuthServer API v1"));
}
app.UseCustomException();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
