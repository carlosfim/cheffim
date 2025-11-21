using Cheffim.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cheffim.Data;
using Cheffim.Resources;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace Cheffim.Controllers
{
    public class PreferenciasUsuarioController : Controller
    {
        private readonly CheffimContext _context;
        private readonly IStringLocalizer<ResourceStrings> _localizer;

        public PreferenciasUsuarioController(CheffimContext context, IStringLocalizer<ResourceStrings> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public async Task<IActionResult> Index()
        {
            var preferencias = await _context.PreferenciasUsuarios.FirstOrDefaultAsync(p => p.UsuarioId == "usuario123");
            return View(preferencias);
        }

        [HttpPost]
        public async Task<IActionResult> Salvar(PreferenciaUsuario model)
        {
            // Simulando o usuário logado (isso deve ser substituído por autenticação real futuramente)
            var usuarioId = "usuario123";

            var preferenciaExistente = await _context.PreferenciasUsuarios
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (preferenciaExistente != null)
            {
                // Atualiza a preferência existente
                preferenciaExistente.Idioma = model.Idioma;
            }
            else
            {
                // Cria nova preferência
                model.UsuarioId = usuarioId;
                _context.PreferenciasUsuarios.Add(model);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}