using System.Globalization;
using System.Resources;

namespace Cheffim.Resources
{
    public class ResourceStrings
    {
        private static ResourceManager? resourceMan;
        private static CultureInfo? resourceCulture;

        private static ResourceManager ResourceManager =>
            resourceMan ??= new ResourceManager("Cheffim.Resources.ResourceStrings", typeof(ResourceStrings).Assembly);

        public static string MsgValidacaoNomeProdutoObrigatorio => ResourceManager.GetString("MsgValidacaoNomeProdutoObrigatorio", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoCategoriaObrigatoria => ResourceManager.GetString("MsgValidacaoCategoriaObrigatoria", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoMarcaObrigatoria => ResourceManager.GetString("MsgValidacaoMarcaObrigatoria", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoUnidadeCompraObrigatoria => ResourceManager.GetString("MsgValidacaoUnidadeCompraObrigatoria", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoUltimoPrecoObrigatorio => ResourceManager.GetString("MsgValidacaoUltimoPrecoObrigatorio", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoPrecoMaiorQueZero => ResourceManager.GetString("MsgValidacaoPrecoMaiorQueZero", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoUnidadeUtilizacaoObrigatoria => ResourceManager.GetString("MsgValidacaoUnidadeUtilizacaoObrigatoria", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoFatorObrigatorio => ResourceManager.GetString("MsgValidacaoFatorObrigatorio", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoFatorMaiorQueZero => ResourceManager.GetString("MsgValidacaoFatorMaiorQueZero", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoDataFatorObrigatoria => ResourceManager.GetString("MsgValidacaoDataFatorObrigatoria", resourceCulture) ?? string.Empty;
        public static string MsgValidacaoObservacoes => ResourceManager.GetString("MsgValidacaoObservacoes", resourceCulture) ?? string.Empty;
    }
}