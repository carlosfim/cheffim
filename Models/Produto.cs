using System;
using System.ComponentModel.DataAnnotations;

namespace Cheffim.Models
{
    public class Produto
    {
        public int Id { get; set; }

        /* [Required(
             ErrorMessageResourceType = typeof(Cheffim.Resources.ResourceStrings),
             ErrorMessageResourceName = "MsgValidacaoNomeProdutoObrigatorio")]*/
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public required string Nome { get; set; }


        [Required(ErrorMessage = "A categoria é obrigatória.")]
        [StringLength(50, ErrorMessage = "A categoria deve ter no máximo 50 caracteres.")]
        public required string Categoria { get; set; }

        [Required(ErrorMessage = "A marca é obrigatória.")]
        [StringLength(50, ErrorMessage = "A marca deve ter no máximo 50 caracteres.")]
        public required string Marca { get; set; }

        [Required(ErrorMessage = "A unidade de compra é obrigatória.")]
        [StringLength(20, ErrorMessage = "A unidade de compra deve ter no máximo 20 caracteres.")]
        public required string UnidadeCompra { get; set; }

        [Required(ErrorMessage = "O último preço é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal UltimoPreco { get; set; }

        [Required(ErrorMessage = "O preço médio é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal PrecoMedio { get; set; }

        [Required(ErrorMessage = "A unidade de utilização é obrigatória.")]
        [StringLength(20, ErrorMessage = "A unidade de utilização deve ter no máximo 20 caracteres.")]
        public required string UnidadeUtilizacao { get; set; }

        [Required(ErrorMessage = "O fator de conversão é obrigatório.")]
        [Range(0.0001, double.MaxValue, ErrorMessage = "O fator de conversão deve ser maior que zero.")]
        public decimal FatorConversao { get; set; }

        [Required(ErrorMessage = "A data do último fator de conversão é obrigatória.")]
        [DataType(DataType.Date)]
        public DateTime DataUltimoFator { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime DataCadastro { get; set; } = DateTime.Now;

        [StringLength(500, ErrorMessage = "As observações devem ter no máximo 500 caracteres.")]
        public required string Observacoes { get; set; }
    }
}