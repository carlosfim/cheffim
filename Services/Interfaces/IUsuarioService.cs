namespace Cheffim.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<string?> ObterIdiomaPreferidoAsync(string userId);
    }
}
