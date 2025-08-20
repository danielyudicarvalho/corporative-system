namespace System.Web.Mvc.Html
{
    using Linq.Expressions;
    using System;
    using IO;
    using UI;

    public class MvcCollapse : IDisposable
    {
        private readonly ViewContext _viewContext;
        private bool _disposed;

        public MvcCollapse(ViewContext viewContext)
        {
            if (viewContext == null)
                throw new ArgumentNullException("viewContext");
            _viewContext = viewContext;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _disposed = true;
                _viewContext.Writer.Write("</div></div></div></div>");
            }
        }
    }

    public static partial class FormExtensions
    {
        public static MvcCollapse BeginFiltro(this HtmlHelper htmlHelper)
        {
            return AccordionHelper(htmlHelper, "Filtro", "default", true, true);
        }

        public static MvcCollapse BeginFiltro(this HtmlHelper htmlHelper, string titulo, string panel, bool habilitarBotaoFiltro, bool expandido)
        {
            return AccordionHelper(htmlHelper, titulo, panel, habilitarBotaoFiltro, expandido);
        }

        public static MvcCollapse BeginFiltroBootstrap5(this HtmlHelper htmlHelper)
        {
            return AccordionHelperBootstrap5(htmlHelper, "Filtro", "default", true, true);
        }

        public static MvcCollapse BeginFiltroBootstrap5(this HtmlHelper htmlHelper, string titulo, string panel, bool habilitarBotaoFiltro, bool expandido)
        {
            return AccordionHelperBootstrap5(htmlHelper, titulo, panel, habilitarBotaoFiltro, expandido);
        }

        private static MvcCollapse AccordionHelperBootstrap5(HtmlHelper htmlHelper, string titulo, string panel, bool habilitarBotaoFiltro, bool expandido)
        {
            var id = Guid.NewGuid().ToString();
            var html = $@"<div class='accordion accordionfiltro {(habilitarBotaoFiltro ? "habilitarbotaofiltro" : string.Empty)}'><div class='accordion-item'><h2 class='accordion-header' id='headingFiltro{id}'><button class='accordion-button' type='button' data-bs-toggle='collapse' data-bs-target='#accordionFiltro{id}' aria-expanded='{expandido.ToString().ToLower()}' aria-controls='accordionFiltro{id}'><i class='bi bi-filter'></i> {titulo}</button></h2><div id='accordionFiltro{id}' class='accordion-collapse collapse{(expandido ? " show" : string.Empty)}' aria-labelledby='headingFiltro{id}'><div class='accordion-body'>";

            htmlHelper.ViewContext.Writer.Write(html.ToString());
            return new MvcCollapse(htmlHelper.ViewContext);
        }
        private static MvcCollapse AccordionHelper(HtmlHelper htmlHelper, string titulo, string panel, bool habilitarBotaoFiltro, bool expandido)
        {
            var id = Guid.NewGuid().ToString();
            var parentId = "accordion" + id;
            var collapseId = "collapse" + id;
            var html = new StringWriter();
            using (var txt = new HtmlTextWriter(html))
            {
                txt.AddAttribute(HtmlTextWriterAttribute.Id, parentId);
                var classfiltro = "panel-group accordionfiltro " + (habilitarBotaoFiltro ? "habilitarbotaofiltro" : string.Empty);
                txt.AddAttribute(HtmlTextWriterAttribute.Class, classfiltro);
                txt.AddAttribute("role", "tablist");
                txt.AddAttribute("aria-multiselectable", "true");
                txt.RenderBeginTag(HtmlTextWriterTag.Div);
                {
                    txt.AddAttribute(HtmlTextWriterAttribute.Class, $"panel panel-{panel}");
                    txt.RenderBeginTag(HtmlTextWriterTag.Div);
                    {
                        txt.AddAttribute(HtmlTextWriterAttribute.Id, "heading");
                        txt.AddAttribute("role", "tab");
                        txt.AddAttribute(HtmlTextWriterAttribute.Class, "panel-heading");
                        txt.RenderBeginTag(HtmlTextWriterTag.Div);
                        {
                            txt.AddAttribute(HtmlTextWriterAttribute.Class, "panel-title");
                            txt.RenderBeginTag(HtmlTextWriterTag.H4);
                            {
                                txt.AddAttribute("role", "button");
                                txt.AddAttribute("data-toggle", "collapse");
                                txt.AddAttribute("data-parent", $"#{parentId}");
                                txt.AddAttribute(HtmlTextWriterAttribute.Href, $"#{collapseId}");
                                txt.AddAttribute("aria-expanded", expandido.ToString().ToLower());
                                txt.AddAttribute("aria-controls", "collapse");
                                txt.AddAttribute(HtmlTextWriterAttribute.Class, expandido ? string.Empty : "collapsed");
                                txt.RenderBeginTag(HtmlTextWriterTag.A);
                                {
                                    txt.Write(titulo);
                                }
                                txt.RenderEndTag();
                            }
                            txt.RenderEndTag();
                        }
                        txt.RenderEndTag();
                    }
                }
            }
            htmlHelper.ViewContext.Writer.Write("<div class='clearfix'></div>");
            htmlHelper.ViewContext.Writer.Write(html.ToString());
            htmlHelper.ViewContext.Writer.Write($"<div id='{collapseId}' class='panel-collapse collapsefiltro collapse{(expandido ? " in" : string.Empty)} {(expandido ? " collapsefiltroExpandido" : string.Empty)}' role='tabpanel' aria-labelledby='heading' aria-expanded='{expandido.ToString().ToLower()}'><div class='panel-body'>");
            var theCollapse = new MvcCollapse(htmlHelper.ViewContext);
            return theCollapse;
        }
    }

    public static partial class LabelExtensions
    {
        public static MvcHtmlString LabelFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, Expression<Func<TModel, TValue>> _expression, object htmlAttributes = null)
        {
            var metadata = ModelMetadata.FromLambdaExpression(expression, html.ViewData);
            var htmlAttributesDict = HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes);

            var labelText = metadata.DisplayName ?? metadata.PropertyName;

            if (string.IsNullOrEmpty(labelText)) return MvcHtmlString.Empty;

            if (metadata.IsRequired) labelText = labelText + "<span class='spanCampoObrigatorio' style='color: red;' data-toggle ='tooltip' data-placement='top' title='É obrigatório o preenchimento dos campos marcados com *'> *</span>";

            var tag = new TagBuilder("label") { InnerHtml = labelText };
            tag.MergeAttributes(htmlAttributesDict, replaceExisting: true);

            return MvcHtmlString.Create(tag.ToString(TagRenderMode.Normal));
        }
    }
}