namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao.Confissao;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using Commons.Util;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("NovaConfissao", _controller)]
        public ActionResult NovaConfissao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.ObterParaInformarConfissaoDivida(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id });
            }
            return View("~/Views/Processo/AutoInfracao/Confissao/Nova.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("NovaConfissao", _controller)]
        public ActionResult NovaConfissao(ConfissaoDividaProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.Anexo = AnexoTermoConfissaoDivida;
            viewModel = _processoAutoInfracaoApp.NovaConfissao(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            if (viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id = viewModel.ProcessoAutoInfracaoID });
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Processo/AutoInfracao/Confissao/Nova.cshtml", viewModel);
        }

        [PermissaoAcesso("NovaConfissao", _controller)]
        public PartialViewResult ConfigurarParcelas(int quantidade)
        {
            var viewModel = new ConfissaoDividaProcessoAIViewModel();
            viewModel.ConfigurarParcelas(quantidade);
            return PartialView("~/Views/Processo/AutoInfracao/Confissao/_Parcelas.cshtml", viewModel);
        }

        [PermissaoAcesso("NovaConfissao", _controller)]
        public JsonResult ObterBoletoAutuadoPorNossoNumero(int numeroParcela, string nossoNumero, int processoAutoInfracaoID)
        {
            var boleto = _processoAutoInfracaoApp.ObterBoletoAutuadoPorNossoNumero(numeroParcela, nossoNumero, processoAutoInfracaoID);
            return Json(new { boleto.EhValido, Mensagem = boleto.ObterMensagensPorExtenso(), Valor = boleto.Valor.ToString("C").Replace("R$ ", string.Empty), DataVencimento = boleto.DataVencimento.DateToStr() }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("NovaConfissao", _controller)]
        public virtual JsonResult UploadAnexoTermoConfissaoDivida()
        {
            var arquivos = Request.Files;
            if (arquivos == null || arquivos.Count == 0 || arquivos[0] == null) return Json(new { status = "error" }, JsonRequestBehavior.AllowGet);

            var arquivo = arquivos[0];
            using (var inputStream = arquivo.InputStream)
            {
                using (var ms = new MemoryStream())
                {
                    inputStream.CopyTo(ms);
                    var nomes = arquivo.FileName.Split('\\');
                    AnexoTermoConfissaoDivida = new NovoAnexoViewModel { NomeArquivo = nomes.Last(), Arquivo = ms.ToArray() };
                }
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost, PermissaoAcesso("AlterarNossoNumeroParcelaConfissaoDivida", _controller)]
        public ActionResult AlterarNossoNumeroParcelaConfissaoDivida(ParcelaConfissaoDividaProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.AlterarNossoNumeroParcelaConfissaoDivida(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            var visualizarViewModel = _processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID);
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(visualizarViewModel, EAbaVisualizarProcessoAutoInfracao.Pagamento));
        }

        [HttpPost, PermissaoAcesso("InformarQuitacaoParcelaConfissaoDivida", _controller)]
        public ActionResult InformarQuitacaoParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcelaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelRetorno = _processoAutoInfracaoApp.InformarQuitacaoParcelaConfissaoDivida(processoAutoInfracaoID, viewModel, UsuarioLogado);
            EmiteMensagem(viewModelRetorno.ObterMensagens());
            var visualizarViewModel = _processoAutoInfracaoApp.ObterParaVisualizar(viewModelRetorno.ProcessoAutoInfracaoID);
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_AbaConfissaoDivida.cshtml", ConfigurarViewModelVisualizacao(visualizarViewModel, EAbaVisualizarProcessoAutoInfracao.Pagamento));
        }

        [HttpPost, PermissaoAcesso("GerarSegundaViaBoletoParcelaConfissaoDivida", _controller)]
        public ActionResult GerarSegundaViaBoletoParcelaConfissaoDivida(int processoAutoInfracaoID, ParcelaConfissaoDividaProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracaoID, viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            var visualizarViewModel = _processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID);
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_AbaConfissaoDivida.cshtml", ConfigurarViewModelVisualizacao(visualizarViewModel, EAbaVisualizarProcessoAutoInfracao.Pagamento));
        }

        [HttpPost, PermissaoAcesso("GerarSegundaViaBoletoParcelaConfissaoDivida", _controller)]
        public ActionResult GerarSegundaViaBoletoParcelaConfissaoDividaAutuado(int processoAutoInfracaoID, int numero, string nossoNumero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.GerarSegundaViaBoletoParcelaConfissaoDivida(processoAutoInfracaoID, new ParcelaConfissaoDividaProcessoAIViewModel { NossoNumero = nossoNumero, Numero = numero }, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            var visualizarViewModel = _processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID);
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_AbaConfissaoDivida.cshtml", ConfigurarViewModelVisualizacao(visualizarViewModel, EAbaVisualizarProcessoAutoInfracao.Pagamento));
        }

        [PermissaoAcesso("CancelarConfissao", _controller)]
        public ActionResult CancelarConfissao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.CancelarConfissao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("Visualizar", new { id, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Pagamento });
        }

        [PermissaoAcesso("SolicitarAssinaturaConfissao", _controller)]
        public ActionResult SolicitarAssinaturaConfissao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.ObterParaSolicitarAssinaturaConfissaoDivida(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id });
            }

            ConfigurarUsuariosAssinatura(ref viewModel);
            return View("~/Views/Processo/AutoInfracao/Confissao/SolicitarAssinatura/Assinatura.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("SolicitarAssinaturaConfissao", _controller)]
        public ActionResult SolicitarAssinaturaConfissao(ConfissaoDividaProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var relatorio = _processoAutoInfracaoApp.EmitirRelatorioTermoConfissao(viewModel, UsuarioLogado);
            if (relatorio == null)
                EmiteMensagem(viewModel.ObterMensagens());
            else
            {
                viewModel.AdicionarRelatorioConfissao(new EmitirRelatorio(relatorio).ObtemRelatorioBinario());
                var viewModelRetorno = _processoAutoInfracaoApp.SolicitarAssinaturaConfissao(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
                EmiteMensagem(viewModelRetorno.ObterMensagens());
                if (viewModelRetorno.EhValido) return RedirectToAction("Visualizar", new { id = viewModelRetorno.ProcessoAutoInfracaoID, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Pagamento });

                viewModelRetorno.UsuarioRepresentanteCreaID = viewModel.UsuarioRepresentanteCreaID;
                viewModelRetorno.UsuarioRepresentanteAutuadoID = viewModel.UsuarioRepresentanteAutuadoID;
                viewModel = viewModelRetorno;
            }

            ConfigurarUsuariosAssinatura(ref viewModel);
            return View("~/Views/Processo/AutoInfracao/Confissao/SolicitarAssinatura/Assinatura.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarTermoDeConfissao", _controller)]
        public ActionResult GerarTermoDeConfissao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAutoInfracaoApp.ObterParaInformarConfissaoDivida(id);
            if (!viewModel.EhValido)
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Visualizar", new { id });
            }

            viewModel.ValorJulgamento = _processoAutoInfracaoApp.ObterValorTituloFinanceiroJulgamentoProcessoAI(id, UsuarioLogado);

            return View("~/Views/Processo/AutoInfracao/Confissao/Termo/Novo.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarTermoDeConfissao", _controller)]
        public ActionResult GerarTermoDeConfissao(ConfissaoDividaProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAutoInfracaoApp.GerarTermoConfissao(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());
            if (viewModel.EhValido)
            {
                if (UsuarioLogado.EhFuncionarioDoCrea) return RedirectToAction("SolicitarAssinaturaConfissao", new { id = viewModel.ProcessoAutoInfracaoID });

                return RedirectToAction("IndexAutuado");
            }

            return View("~/Views/Processo/AutoInfracao/Confissao/Termo/Novo.cshtml", viewModel);
        }

        [PermissaoAcesso("GerarTermoDeConfissao", _controller)]
        public PartialViewResult CalcularParcelamentoConfissaoDivida(int id, int quantidade)
        {
            var viewModel = _processoAutoInfracaoApp.CalcularParcelamentoConfissaoDivida(id, quantidade, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);
            return PartialView("~/Views/Processo/AutoInfracao/Confissao/Termo/_Parcelas.cshtml", viewModel);
        }

        private void ConfigurarUsuariosAssinatura(ref ConfissaoDividaProcessoAIViewModel viewModel)
        {
            viewModel.SelectListUsuariosCrea = _usuarioApp.ObterUsuariosLotadosEmAreasAtivas();

            if (viewModel.CpfCnpjAutuado.ValidarCnpj())
                viewModel.SelectListUsuariosEmpresa = _usuarioApp.ObterUsuariosAtivosDaEmpresaGrupoAcessoSelectList(viewModel.PessoaAutuadaID);
        }
        private NovoAnexoViewModel AnexoTermoConfissaoDivida
        {
            get
            {
                var anx = TempData["AnexoTermoConfissaoDivida"];
                return anx != null ? (NovoAnexoViewModel)TempData["AnexoTermoConfissaoDivida"] : null;
            }
            set { TempData["AnexoTermoConfissaoDivida"] = value; }
        }
    }
}