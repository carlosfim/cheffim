using System;
using System.ComponentModel.DataAnnotations;

namespace Cheffim.Models
{
    public class PreferenciaUsuario
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "O ID do usuário é obrigatório.")]
        public required string UsuarioId { get; set; }

        [Required(ErrorMessage = "O idioma é obrigatório.")]
        public required string Idioma { get; set; }
    }
}