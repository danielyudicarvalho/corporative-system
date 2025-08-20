namespace MVC.Helpers
{
    using System;
    using System.Web.Mvc;
    public static class JavascriptExtension
    {
        public static MvcHtmlString IncludeVersionedJs(this HtmlHelper helper, string filename)
        {
            return MvcHtmlString.Create($"<script src=\"{filename}?{Guid.NewGuid()}\"></script>");
        }
    }
}