using Application.ViewModel.Atendimento.Solicitacao.PF;
using Application.ViewModel.Atendimento.Solicitacao.PJ;
using AutoMapper;
using Domain.Logic.ConstantTypes.Atendimento;
using MVC.Architecture;
using System;
using System.Web.Mvc;

namespace MVC.Controllers.Atendimento.Solicitacao.PJ
{
    public partial class SolicitacaoPJController
    {
        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarArtCao(FormCollection form)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.AdicionarART(form["id"], form["NumeroArtPesquisa"], (EServicoPessoaJuridica)Convert.ToInt32(form["ServicoID"]));

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/CAO/_Arts.cshtml", Mapper.Map<SolicitacaoServicoPJViewModel>(business.Entidade) ?? new SolicitacaoServicoPJViewModel());

        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExcluirArtCao(int id, string numero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ExcluirART(id, numero);
            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/CAO/_Arts.cshtml", Mapper.Map<SolicitacaoServicoPJViewModel>(business.Entidade) ?? new SolicitacaoServicoPJViewModel());
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult AcervoOperacional(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");


            var viewModel = Mapper.Map<SolicitacaoServicoPJViewModel>(business.Entidade) ?? new SolicitacaoServicoPJViewModel();
            viewModel.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade?.Pessoa);
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return View("~/Views/Atendimento/Solicitacao/PJ/CAO/AcervoOperacional.cshtml", viewModel);


        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AcervoOperacional(SolicitacaoServicoPJViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.AcervoOperacional(viewModel.SolicitacaoID);

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido) return RedirectToAction("Finalizar", new {id = business.Entidade.SolicitacaoID});

            viewModel = Mapper.Map<SolicitacaoServicoPJViewModel>(business.Entidade) ?? new SolicitacaoServicoPJViewModel();
            viewModel.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade?.Pessoa);
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return View("~/Views/Atendimento/Solicitacao/PJ/CAO/AcervoOperacional.cshtml", viewModel);

        }

    }
}
