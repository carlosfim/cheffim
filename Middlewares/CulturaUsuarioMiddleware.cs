using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Cheffim.Services.Interfaces;

public class CulturaUsuarioMiddleware
{
    private readonly RequestDelegate _next;

    public CulturaUsuarioMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, IServiceProvider serviceProvider)
    {
        var userService = serviceProvider.GetRequiredService<IUsuarioService>();

        // Obtém o idioma do usuário autenticado
        var usuarioId = "usuario123";
        var idioma = await userService.ObterIdiomaPreferidoAsync(usuarioId);

        // Define as culturas com base na preferência do usuário
        var uiCulture = new CultureInfo(idioma, false);
        var fmtCulture = (idioma is "mg-MG" or "pt-BR-x-GA" or "pt-BR-x-BA")
            ? new CultureInfo("pt-BR")
            : new CultureInfo(idioma);

        // Define as culturas atuais do contexto
        CultureInfo.CurrentUICulture = uiCulture;
        CultureInfo.CurrentCulture = fmtCulture;

        await _next(context);
    }
}