using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using SharedLibrary.Dtos;

namespace SharedLibrary.Extensions;

// Model doğrulama hatalarını projenin ortak yanıt biçiminde HTTP 400 olarak döndürür.
// PostConfigure, özel yanıtı MVC varsayılan ayarlarından sonra uygular.
public static class CustomValidationResponse
{
    public static void UseCustomValidationResponse(this IServiceCollection services)
    {
        services.PostConfigure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState.Values
                    .SelectMany(entry => entry.Errors)
                    .Select(entry => entry.ErrorMessage);
                ErrorDto errorDto = new ErrorDto(errors.ToList(), true);

                var response = Response<NoContentResult>.Fail(errorDto, 400);

                return new BadRequestObjectResult(response);
            };
        });
    }
}
