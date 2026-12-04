using AuthServer.API.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthServerServices(builder.Configuration);
builder.Services.AddAuthServerToken(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
