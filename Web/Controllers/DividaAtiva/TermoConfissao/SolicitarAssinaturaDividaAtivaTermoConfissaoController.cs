namespace MVC.Controllers.DividaAtiva.TermoConfissao
{
    using Application.ViewModel.Relatorios;
    using Commons.Log;
    using System.Collections.Generic;
    using Commons.Util;
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.DividaAtiva.TermoConfissao;
    using Architecture;
    using Domain.Logic.Entities;
    using System;
    using System.Web.Mvc;
    public partial class DividaAtivaTermoConfissaoController
    {
        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult SolicitarAssinatura(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = dividaAtivaTermoConfissaoApp.ObterParaSolicitarAssinatura(id);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return View("~/Views/DividaAtiva/TermoConfissao/SolicitarAssinatura/SolicitarAssinatura.cshtml",ConfigurarViewModel(viewModel));

            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult SolicitarAssinatura(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (viewModel.EhValido) viewModel = dividaAtivaTermoConfissaoApp.InformarAssinadores(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("ConfirmarAssinadores", new { id = viewModel.DividaAtivaTermoConfissaoID });

            return View("~/Views/DividaAtiva/TermoConfissao/SolicitarAssinatura/SolicitarAssinatura.cshtml", ConfigurarViewModel(viewModel));
        }

        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult ObterPfdTermoConfissao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return new EmitirRelatorio(dividaAtivaTermoConfissaoApp.EmitirRelatorio(id));
        }


        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult ConfirmarAssinadores(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = dividaAtivaTermoConfissaoApp.ObterParaSolicitarAssinatura(id);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return View("~/Views/DividaAtiva/TermoConfissao/SolicitarAssinatura/ConfirmarAssinadores.cshtml", viewModel);

            return RedirectToAction("Index");
        }

        [HttpPost, PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult ConfirmarAssinadores(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ObterBytesPdfTermoConfissao(ref viewModel);
            if (viewModel.EhValido) viewModel = dividaAtivaTermoConfissaoApp.AnexarTermo(viewModel,WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido) return RedirectToAction("Visualizar", new { id = viewModel.DividaAtivaTermoConfissaoID });

            return View("~/Views/DividaAtiva/TermoConfissao/SolicitarAssinatura/ConfirmarAssinadores.cshtml", viewModel);
        }


        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult VisualizarTermoPdf(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirTermoPdf", new { id })));
        }


        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult ImprimirTermoPdf(int id)
        {
            return new EmitirRelatorio(dividaAtivaTermoConfissaoApp.EmitirRelatorio(id));
        }

        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public ActionResult CarregarBtnVisualizarTermoPdf(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel)
        {
            return PartialView("~/Views/DividaAtiva/TermoConfissao/SolicitarAssinatura/_BtnVisualizarTermoPdf.cshtml", viewModel);
        }

        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public JsonResult Select2QueryUsuarioSolicitarAssinatura(Select2Query param)
        {
            return Json(usuarioApp.ObterUsuariosAtivosPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("SolicitarAssinatura", controller)]
        public JsonResult Select2QueryColaboradorSolicitarAssinatura(Select2Query param)
        {
            return Json(colaboradorApp.ObterColaboradoresAtivosQuePossuamUsuarioPorNomeCpfEmailSelect2(param), JsonRequestBehavior.AllowGet);
        }

        private void ObterBytesPdfTermoConfissao(ref SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel)
        {
            try
            {
                viewModel.Anexo = new NovoAnexoViewModel { Arquivo = new EmitirRelatorio(dividaAtivaTermoConfissaoApp.EmitirRelatorio(viewModel.DividaAtivaTermoConfissaoID)).ObtemRelatorioBinario() };
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o pdf do <strong>Termo de Confissão</strong>!");
            }
        }

        private SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel ConfigurarViewModel(SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel viewModel)
        {
            if (viewModel.ColaboradorID.HasValue)
                viewModel.Colaboradores.Add(colaboradorApp.ObterPorID(viewModel.ColaboradorID.Value));

            if (viewModel.UsuarioPrimeiraTestemunhaID.HasValue)
                viewModel.UsuariosPrimeiraTestemunha.Add(usuarioApp.ObterPorID(viewModel.UsuarioPrimeiraTestemunhaID.Value));

            if (viewModel.UsuarioSegundaTestemunhaID.HasValue)
                viewModel.UsuariosSegundaTestemunha.Add(usuarioApp.ObterPorID(viewModel.UsuarioSegundaTestemunhaID.Value));

            if (viewModel.CpfCnpjInteressado.ValidarCnpj())
                viewModel.Representantes =
                    usuarioApp.ObterUsuariosAtivosDaEmpresaGrupoAcessoSelectList(viewModel.PessoaInteressadoID);
            else
            {
                if (!viewModel.UsuarioRepresentanteLegalID.HasValue) return viewModel;

                var usuario = usuarioApp.ObterPorID(viewModel.UsuarioRepresentanteLegalID.Value);
                if (usuario != null)
                    viewModel.Representantes = new List<SelectListItem>
                        {new SelectListItem {Text = usuario.CpfNome, Value = usuario.UsuarioID.ToString()}};
            }

            return viewModel;
        }
    }
}