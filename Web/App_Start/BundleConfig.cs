using System.Web.Optimization;
namespace MVC
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include("~/Scripts/jquery-{version}.js", "~/Scripts/jquery.blockUI.js", "~/Scripts/jquery.moneymask.js", "~/Scripts/jquery.unobtrusive-ajax.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include("~/Scripts/jquery.validate*", "~/Scripts/jquery_validate_translate_messages.js"));
            bundles.Add(new ScriptBundle("~/bundles/componentes").Include("~/Scripts/bootbox.min.js", "~/Scripts/select2/select2.js", "~/Scripts/select2/i18n/pt-BR.js", "~/Scripts/pdfobject.min.js", "~/Scripts/jQueryRotate.js", "~/Scripts/bootstrap-switch.min.js", "~/Scripts/jquery.signalR-2.2.2.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/inicializar_componentes").Include("~/Scripts/inicializar_componentes.js"));
            bundles.Add(new ScriptBundle("~/bundles/manipular_componentes").Include("~/Scripts/manipular_componentes.js"));

            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include("~/Scripts/modernizr-*"));
            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include("~/Scripts/bootstrap.js", "~/Scripts/respond.js", "~/Scripts/twitter-bootstrap-hover-dropdown.js", "~/Scripts/bootstrap-tree.js"));
            bundles.Add(new ScriptBundle("~/bundles/datepicker").Include("~/Scripts/bootstrap-datepicker.js", "~/Scripts/bootstrap-datepicker-globalize.js", "~/Scripts/locales/bootstrap-datepicker.pt-BR.min.js"));

            bundles.Add(new StyleBundle("~/Content/componentes_bootstrap5/lib/Bootstrap5/bootstrap-icons").Include("~/Content/componentes_bootstrap5/lib/Bootstrap5/bootstrap-icons/bootstrap-icons.css"));
            bundles.Add(new StyleBundle("~/bundles/css").Include("~/Content/bootstrap.css", "~/Content/css/menu-sidebar.css", "~/Content/site.css", "~/Content/select2-bootstrap.css", "~/Content/css/select2.css", "~/Content/bootstrap-datepicker3.css", "~/Content/font-awesome.min.css", "~/Content/bootstrap-tree.css", "~/Content/bootstrap-switch/bootstrap3/bootstrap-switch.min.css"));
            
        }
    }
}
