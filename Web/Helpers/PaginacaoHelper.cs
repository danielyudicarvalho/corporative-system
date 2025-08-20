namespace MVC.Helpers
{
    using System;
    using System.Text;
    using System.Web.Mvc;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;

    public static class PaginacaoHelper
    {
        private static string _updateTarget;
        private static string _http;
        private static string _ajaxComplete;

        /// <summary>
        /// Cria uma páginação customizada
        /// </summary>
        /// <param name="paginaInfo">Classe com o total de páginas e a página atual</param>
        /// <param name="pageUrl">Função onde é passada a Action e os parametros da pesquisa</param>
        /// <param name="updateTargetId">Div onde será renderizado o resultado</param>
        /// <param name="httpMethod">Método de requisição: "POST" ou "GET"</param>
        /// <returns></returns>
        public static MvcHtmlString Paginacao(this HtmlHelper html, Paginacao paginaInfo, Func<int, string> pageUrl, string updateTargetId, string httpMethod)
        {
            return Paginacao(html, paginaInfo, pageUrl, updateTargetId, httpMethod, "finalizarRequisicaoAjax");
        }

        public static MvcHtmlString PaginacaoBootstrap5(this HtmlHelper html, Paginacao paginaInfo, Func<int, string> pageUrl, string updateTargetId, string httpMethod)
        {
            return PaginacaoBootstrap5(html, paginaInfo, pageUrl, updateTargetId, httpMethod, "finalizarRequisicaoAjax");
        }

        public static MvcHtmlString Paginacao(this HtmlHelper html, Paginacao paginaInfo, Func<int, string> pageUrl, string updateTargetId, string httpMethod, string onComplete)
        {
            StringBuilder result = new StringBuilder();
            _ajaxComplete = onComplete;
            _updateTarget = string.IsNullOrEmpty(updateTargetId) ? "#resultadoPesquisa" : "#" + updateTargetId;
            _http = string.IsNullOrEmpty(httpMethod) ? "GET" : httpMethod;
            const int intervaloMaximo = (int)ELimite.MAXIMO_POR_PAGINA;
            const string link = "...";

            int paginaInicial = 1;
            int paginaFinal = intervaloMaximo;
            int bloco = 1;

            while (paginaInfo.PaginaAtual > paginaFinal)
            {
                paginaFinal += intervaloMaximo;
                bloco++;
            }

            paginaInicial = paginaFinal - intervaloMaximo + 1;

            if (paginaFinal >= paginaInfo.QtdPaginas) paginaFinal = paginaInfo.QtdPaginas;

            if (paginaInicial > intervaloMaximo)
            {
                var tag = CriarLink(pageUrl, paginaInicial - 1, link, paginaInfo, false);
                result.Append(tag);
            }

            for (int i = paginaInicial; i <= paginaFinal; i++)
            {
                var tag = CriarLink(pageUrl, i, i.ToString(), paginaInfo, false);
                result.Append(tag);
            }

            if (paginaFinal < paginaInfo.QtdPaginas)
            {
                var tag = CriarLink(pageUrl, paginaFinal + 1, link, paginaInfo, false);
                result.Append(tag);
                tag = CriarLink(pageUrl, paginaInfo.QtdPaginas, paginaInfo.QtdPaginas.ToString(), paginaInfo, false);
                result.Append(tag);
            }

            return MvcHtmlString.Create(result.ToString());
        }

        public static MvcHtmlString PaginacaoBootstrap5(this HtmlHelper html, Paginacao paginaInfo, Func<int, string> pageUrl, string updateTargetId, string httpMethod, string onComplete)
        {
            StringBuilder result = new StringBuilder();
            _ajaxComplete = onComplete;
            _updateTarget = string.IsNullOrEmpty(updateTargetId) ? "#resultadoPesquisa" : "#" + updateTargetId;
            _http = string.IsNullOrEmpty(httpMethod) ? "GET" : httpMethod;
            const int intervaloMaximo = (int)ELimite.MAXIMO_POR_PAGINA;
            const string link = "...";

            int paginaInicial = 1;
            int paginaFinal = intervaloMaximo;
            int bloco = 1;

            while (paginaInfo.PaginaAtual > paginaFinal)
            {
                paginaFinal += intervaloMaximo;
                bloco++;
            }

            paginaInicial = paginaFinal - intervaloMaximo + 1;

            if (paginaFinal >= paginaInfo.QtdPaginas) paginaFinal = paginaInfo.QtdPaginas;

            if (paginaInicial > intervaloMaximo)
            {
                var tag = CriarLink(pageUrl, paginaInicial - 1, link, paginaInfo, true);
                result.Append(tag);
            }

            for (int i = paginaInicial; i <= paginaFinal; i++)
            {
                var tag = CriarLink(pageUrl, i, i.ToString(), paginaInfo, true);
                result.Append(tag);
            }

            if (paginaFinal < paginaInfo.QtdPaginas)
            {
                var tag = CriarLink(pageUrl, paginaFinal + 1, link, paginaInfo, true);
                result.Append(tag);
                tag = CriarLink(pageUrl, paginaInfo.QtdPaginas, paginaInfo.QtdPaginas.ToString(), paginaInfo, true);
                result.Append(tag);
            }

            return MvcHtmlString.Create(result.ToString());
        }


        private static TagBuilder CriarLink(Func<int, string> pageUrl, int indice, string valor, Paginacao paginaInfo, bool ehBootstrap5)
        {
            var tagLi = new TagBuilder("li");

            if (ehBootstrap5)
                tagLi.AddCssClass("page-item");

            var tag = new TagBuilder("a"); // Construct an <a> tag
            tag.MergeAttribute("href", pageUrl(indice));
            tag.MergeAttribute("data-ajax-update", _updateTarget);
            tag.MergeAttribute("data-ajax-mode", "replace");
            tag.MergeAttribute("data-ajax-method", _http);
            tag.MergeAttribute("data-ajax-complete", _ajaxComplete);
            tag.MergeAttribute("data-ajax-begin", "iniciarRequisicaoAjax");
            tag.MergeAttribute("data-ajax-cache", "false");
            tag.MergeAttribute("data-ajax", "true");

            if (ehBootstrap5)
                tag.AddCssClass("page-link");

            int valorInteriro;
            tag.InnerHtml = int.TryParse(valor, out valorInteriro) ? $"{valorInteriro:##,###}" : valor;

            if (indice == paginaInfo.PaginaAtual)
                tagLi.AddCssClass("active");

            tagLi.InnerHtml = tag.ToString();
            return tagLi;
        }
    }
}