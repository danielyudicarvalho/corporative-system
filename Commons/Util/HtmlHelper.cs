using HtmlAgilityPack;
using System.Linq;

namespace Commons.Util
{
    public static class HtmlHelper
    {
        public static string ObterElemento(this string html, string elemento)         
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);

            if (doc == null) return null;

            var resultado = doc.DocumentNode.SelectNodes(elemento);
            if(resultado == null) return null;

            return resultado.First().InnerHtml;
                        
        }

        public static string ObterElementoPorID(this string html, string id)
        {
            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);            

            if (doc == null) return null;

            var resultado = doc.GetElementbyId(id);

            if (resultado == null) return null;

            return resultado.InnerHtml;
        }
    }
}
