using Commons.Util;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace MVC.Helpers
{
    public static class MensagemPadrao
    {
        /// <summary>
        /// Monta as mensagens conforme o tipo da mensagem
        /// </summary>
        public static IHtmlString GeraMensagens(this System.Web.Mvc.HtmlHelper helper, List<Mensagem> mensagens)
        {
            return helper.Raw(GeraMensagens(mensagens));
        }

        public static string GeraMensagens(List<Mensagem> mensagens)
        {
            if (mensagens == null || !mensagens.Any()) return string.Empty;

            var mensagensNaDiv = new StringBuilder();

            foreach (var item in mensagens)
            {
                if (item.Tipo.Equals(ETipoMensagem.ERRO_DE_VALIDAÇÃO)) continue;

                var iconeTipo = "glyphicon glyphicon-warning-sign";
                if (item.Tipo == ETipoMensagem.SUCESSO)
                    iconeTipo = "glyphicon glyphicon-info-sign";

                mensagensNaDiv.Append("<div class=\"alert " + ClasseTipoMensagem(item.Tipo) + " alert-dismissible\" role=\"alert\">");
                mensagensNaDiv.Append("<button type=\"button\" class=\"close\" data-dismiss=\"alert\" aria-label=\"Fechar\"><span aria-hidden=\"true\">&times;</span></button>");
                mensagensNaDiv.Append("<span class=\"" + iconeTipo + "\" aria-hidden=\"true\"></span>");
                mensagensNaDiv.Append("<span class=\"sr-only\">" + item.Tipo + "</span>");
                mensagensNaDiv.Append(" " + item.Texto + "</div>");
            }

            mensagens = mensagens.Where(m => m.Tipo == ETipoMensagem.ERRO_DE_VALIDAÇÃO).ToList();

            if (mensagens.Any())
            {
                mensagensNaDiv.Append("<div class=\"alert " + ClasseTipoMensagem(ETipoMensagem.ERRO_DE_VALIDAÇÃO) + " alert-dismissible\" role=\"alert\">");
                mensagensNaDiv.Append("<button type=\"button\" class=\"close\" data-dismiss=\"alert\" aria-label=\"Fechar\"><span aria-hidden=\"true\">&times;</span></button>");
                mensagensNaDiv.Append("<span class=\"glyphicon glyphicon-warning-sign\" aria -hidden=\"true\"></span>");
                foreach (var item in mensagens)
                    mensagensNaDiv.Append("<p>" + item.Texto + "</p>");

                mensagensNaDiv.Append("</div>");
            }

            return mensagensNaDiv.ToString();
        }

        private static string ClasseTipoMensagem(ETipoMensagem tipoMensagen)
        {
            switch (tipoMensagen)
            {
                case ETipoMensagem.INFORMATIVO:
                    return "alert-info";
                case ETipoMensagem.SUCESSO:
                    return "alert-success";

                case ETipoMensagem.AVISO:
                    return "alert-warning";

                case ETipoMensagem.ERRO:
                case ETipoMensagem.ERRO_DE_VALIDAÇÃO:
                    return "alert-danger";

                default:
                    return "";
            }
        }
    }
}