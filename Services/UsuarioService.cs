using Cheffim.Data;
using Microsoft.EntityFrameworkCore;
using Cheffim.Services.Interfaces;

public class UsuarioService : IUsuarioService
{
    private readonly CheffimContext _context;

    public UsuarioService(CheffimContext context)
    {
        _context = context;
    }

    public async Task<string?> ObterIdiomaPreferidoAsync(string usuarioId)
    {
        var pref = await _context.PreferenciasUsuarios.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

        return pref?.Idioma ?? "pt-BR";
    }
}