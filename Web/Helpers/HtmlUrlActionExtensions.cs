// /*************************************************************
//  *ESaniagro
//  *************************************************************
//  *
//  * 
//  * Sistema de Atenção Animal e Vegetal
//  * All rights reserved ©.	
//  * 
//  * Criado por: João
// *  Data da criação: 29/11/2012
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

namespace MVC.Helpers
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Mvc.Ajax;
    using System.Web.Mvc.Html;

    public static class HtmlUrlActionExtensions
    {
        /// <summary>
        /// Botão voltar padrão
        /// </summary>
        /// <param name="html"></param>
        /// <param name="idLink">Id para o botão</param>
        /// <param name="textoLink">Texto do botão</param>
        /// <returns></returns>
        public static MvcHtmlString BotaoVoltar(this System.Web.Mvc.HtmlHelper html, string idLink = "btnVoltar", string textoLink = "Voltar")
        {
            var strLink = $"<a class=\"btn btn-default\" data-toggle=\"tooltip\" data-placement=\"top\" id=\"{idLink}\" href=\"javascript:history.go(-1);\">{textoLink}</a>";
            return MvcHtmlString.Create(strLink);
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, List<Metodo> permissoes, EOperacao eOperacao, object routeValues)
        {
            var texto = ObterIcon(eOperacao);
            return PermissaoActionLink(url, texto, permissoes, eOperacao, routeValues, null);
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao, controller);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao))
                return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, acao);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));

        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, acao, controller);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, EOperacao eOperacao, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, EOperacao eOperacao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao, controller);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, string acao, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoActionLink<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, string acao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao, controller);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoAjaxActionLink<TModel>(this AjaxHelper<TModel> url, List<Metodo> permissoes, EOperacao eOperacao, Object routeValues, AjaxOptions ajaxOptions)
        {
            var texto = ObterIcon(eOperacao);
            return PermissaoAjaxActionLink(url, texto, permissoes, eOperacao, routeValues, ajaxOptions, new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = eOperacao });
        }

        public static MvcHtmlString PermissaoAjaxActionLink<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, Object routeValues, AjaxOptions ajaxOptions)
        {
            return PermissaoAjaxActionLink(url, texto, permissoes, eOperacao, routeValues, ajaxOptions, null);
        }

        public static MvcHtmlString PermissaoAjaxActionLink<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, Object routeValues, AjaxOptions ajaxOptions)
        {
            return PermissaoAjaxActionLink(url, texto, permissoes, acao, routeValues, ajaxOptions, null);
        }

        public static MvcHtmlString PermissaoAjaxActionLink<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, Object routeValues, AjaxOptions ajaxOptions, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao);
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoAjaxActionLink<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, Object routeValues, AjaxOptions ajaxOptions, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao);
            htmlAttributes = htmlAttributes ?? new { data_toggle = "tooltip", data_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoAjaxActionLink<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, string controller, Object routeValues, AjaxOptions ajaxOptions, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao, controller);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-default", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString RawAjaxActionLink<TModel>(this AjaxHelper<TModel> url, string texto, string action, string controller, object routeValues, AjaxOptions ajaxOptions, object htmlAttributes)
        {
            var repID = Guid.NewGuid().ToString();
            var lnk = url.ActionLink(repID, action, controller, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString RawActionLink<TModel>(this HtmlHelper<TModel> url, string texto, string action, object routeValues, Object htmlAttributes)
        {
            return RawActionLink(url, texto, action, null, routeValues, htmlAttributes);
        }

        public static MvcHtmlString RawActionLink<TModel>(this HtmlHelper<TModel> url, string texto, string action, string controller, object routeValues, Object htmlAttributes)
        {
            var repID = Guid.NewGuid().ToString();
            var lnk = url.ActionLink(repID, action, controller, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString BotaoVoltarBootstrap5(this System.Web.Mvc.HtmlHelper html, string idLink = "btnVoltar", string textoLink = "Voltar")
        {
            var strLink = $"<a class=\"btn btn-outline-secondary\" data-bs-toggle=\"tooltip\" data-bs-placement=\"top\" id=\"{idLink}\" href=\"javascript:history.go(-1);\">{textoLink}</a>";
            return MvcHtmlString.Create(strLink);
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, List<Metodo> permissoes, EOperacao eOperacao, object routeValues)
        {
            var texto = ObterIconBootstrap5(eOperacao);
            return PermissaoActionLinkBootstrap5(url, texto, permissoes, eOperacao, routeValues, null);
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao, controller);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao))
                return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, acao);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));

        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, acao, controller);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, EOperacao eOperacao, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, EOperacao eOperacao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao, controller);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, string acao, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, EIcone icone, List<Metodo> permissoes, string acao, string controller, object routeValues, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao, controller);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, icone.MontarIcone()));
        }

        public static MvcHtmlString PermissaoAjaxActionLinkBootstrap5<TModel>(this AjaxHelper<TModel> url, List<Metodo> permissoes, EOperacao eOperacao, Object routeValues, AjaxOptions ajaxOptions)
        {
            var texto = ObterIconBootstrap5(eOperacao);
            return PermissaoAjaxActionLinkBootstrap5(url, texto, permissoes, eOperacao, routeValues, ajaxOptions, new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = eOperacao });
        }

        public static MvcHtmlString PermissaoAjaxActionLinkBootstrap5<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, Object routeValues, AjaxOptions ajaxOptions)
        {
            return PermissaoAjaxActionLinkBootstrap5(url, texto, permissoes, eOperacao, routeValues, ajaxOptions, null);
        }

        public static MvcHtmlString PermissaoAjaxActionLinkBootstrap5<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, Object routeValues, AjaxOptions ajaxOptions)
        {
            return PermissaoAjaxActionLinkBootstrap5(url, texto, permissoes, acao, routeValues, ajaxOptions, null);
        }

        public static MvcHtmlString PermissaoAjaxActionLinkBootstrap5<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, EOperacao eOperacao, Object routeValues, AjaxOptions ajaxOptions, Object htmlAttributes)
        {
            if (!TemPermissao(permissoes, eOperacao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = Obter(permissoes, eOperacao);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoAjaxActionLinkBootstrap5<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, Object routeValues, AjaxOptions ajaxOptions, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString PermissaoAjaxActionLinkBootstrap5<TModel>(this AjaxHelper<TModel> url, string texto, List<Metodo> permissoes, string acao, string controller, Object routeValues, AjaxOptions ajaxOptions, Object htmlAttributes)
        {
            if (!permissoes.TemPermissao(acao, controller)) return null;

            var repID = Guid.NewGuid().ToString();
            var metodo = permissoes.Obter(acao, controller);
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary", title = metodo.NomeApresentacao };
            var lnk = url.ActionLink(repID, metodo.Acao, metodo.Controle, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString RawAjaxActionLinkBootstrap5<TModel>(this AjaxHelper<TModel> url, string texto, string action, string controller, object routeValues, AjaxOptions ajaxOptions, object htmlAttributes)
        {
            var repID = Guid.NewGuid().ToString();
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary" };
            var lnk = url.ActionLink(repID, action, controller, routeValues, ajaxOptions, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        public static MvcHtmlString RawActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, string texto, string action, object routeValues, Object htmlAttributes)
        {
            return RawActionLinkBootstrap5(url, texto, action, null, routeValues, htmlAttributes);
        }

        public static MvcHtmlString RawActionLinkBootstrap5<TModel>(this HtmlHelper<TModel> url, string texto, string action, string controller, object routeValues, Object htmlAttributes)
        {
            var repID = Guid.NewGuid().ToString();
            htmlAttributes = htmlAttributes ?? new { data_bs_toogle = "tooltip", data_bs_placement = "top", @class = "btn btn-outline-secondary" };
            var lnk = url.ActionLink(repID, action, controller, routeValues, htmlAttributes);
            return MvcHtmlString.Create(lnk.ToString().Replace(repID, texto));
        }

        private static string ObterIconBootstrap5(EOperacao operacao)
        {
            var icon = string.Empty;
            switch (operacao)
            {
                case EOperacao.ALTERAR:
                    icon = $"<i class=\"bi bi-pencil-square\"></i>";
                    break;
                case EOperacao.ATIVAR:
                    icon = $"<i class=\"bi bi-hand-thumbs-up-fill\"></i>";
                    break;
                case EOperacao.BAIXAR:
                    icon = $"<i class=\"bi bi-download\"></i>";
                    break;
                case EOperacao.INATIVAR:
                case EOperacao.CANCELAR:
                    icon = $"<i class=\"bi bi-hand-thumbs-down-fill\"></i>";
                    break;
                case EOperacao.EXCLUIR:
                    icon = $"<i class=\"bi bi-trash-fill\"></i>";
                    break;
                case EOperacao.FINALIZAR:
                    icon = $"<i class=\"bi bi-question\"></i>";
                    break;
                case EOperacao.INCLUIR:
                    icon = $"<i class=\"bi bi-plus-lg\"></i>";
                    break;
                case EOperacao.LIBERAR:
                    icon = $"<i class=\"bi bi-lock-fill\"></i>";
                    break;
                case EOperacao.MANUTENÇÃO:
                    icon = $"<i class=\"bi bi-filter\"></i>";
                    break;
                case EOperacao.MENU:
                    icon = $"<i class=\"bi bi-list\"></i>";
                    break;
                case EOperacao.VISUALIZAR:
                    icon = $"<i class=\"bi bi-eye-fill\"></i>";
                    break;
                case EOperacao.WIZARD:
                    break;
            }

            return icon;
        }
        private static string ObterIcon(EOperacao operacao)
        {
            var icon = string.Empty;
            switch (operacao)
            {
                case EOperacao.ALTERAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_EDIT.MontarIcone();
                    break;
                case EOperacao.ATIVAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_THUMBS_UP.MontarIcone();
                    break;
                case EOperacao.BAIXAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_DOWNLOAD.MontarIcone();
                    break;
                case EOperacao.CANCELAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_THUMBS_DOWN.MontarIcone();
                    break;
                case EOperacao.EXCLUIR:
                    icon = EIcone.GLYPHICON__GLYPHICON_TRASH.MontarIcone();
                    break;
                case EOperacao.FINALIZAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_LOG_OUT.MontarIcone();
                    break;
                case EOperacao.INATIVAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_THUMBS_DOWN.MontarIcone();
                    break;
                case EOperacao.INCLUIR:
                    icon = EIcone.GLYPHICON__GLYPHICON_PLUS.MontarIcone();
                    break;
                case EOperacao.LIBERAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_LOCK.MontarIcone();
                    break;
                case EOperacao.MANUTENÇÃO:
                    icon = EIcone.GLYPHICON__GLYPHICON_FILTER.MontarIcone();
                    break;
                case EOperacao.MENU:
                    icon = EIcone.GLYPHICON__GLYPHICON_TH_LIST.MontarIcone();
                    break;
                case EOperacao.VISUALIZAR:
                    icon = EIcone.GLYPHICON__GLYPHICON_EYE_OPEN.MontarIcone();
                    break;
                case EOperacao.WIZARD:
                    break;
            }

            return icon;
        }
        private static bool TemPermissao(this List<Metodo> permissoes, EOperacao eOperacao)
        {
            return permissoes.Any(x => x.OperacaoID == eOperacao);
        }
        private static bool TemPermissao(this List<Metodo> permissoes, EOperacao eOperacao, string controller)
        {
            return permissoes.Any(x => x.OperacaoID == eOperacao && x.Controle == controller);
        }
        private static bool TemPermissao(this List<Metodo> permissoes, string acao)
        {
            return permissoes.Any(x => x.Acao == acao);
        }
        private static bool TemPermissao(this List<Metodo> permissoes, string acao, string controller)
        {
            return permissoes.Any(x => x.Acao == acao && x.Controle == controller);
        }
        private static Metodo Obter(this List<Metodo> permissoes, EOperacao eOperacao)
        {
            return permissoes.First(x => x.OperacaoID == eOperacao);
        }
        private static Metodo Obter(this List<Metodo> permissoes, EOperacao eOperacao, string controller)
        {
            return permissoes.First(x => x.OperacaoID == eOperacao && x.Controle == controller);
        }
        private static Metodo Obter(this List<Metodo> permissoes, string acao)
        {
            return permissoes.First(x => x.Acao == acao);
        }
        private static Metodo Obter(this List<Metodo> permissoes, string acao, string controller)
        {
            return permissoes.First(x => x.Acao == acao && x.Controle == controller);
        }
    }
}