namespace MVC.Controllers.Art
{
    using Application.ViewModel.Art;
    using Application.ViewModel.Art.ObraServico;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Galera;
    using Cadastro.Componentes;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ArtController
    {
        [PermissaoAcesso("Index", controller)]
        public PartialViewResult MontaCabecalho(int id)
        {
            if (!UsuarioEstaLogado) RedirectToAction("UsuarioNaoEstaLogado");

            if (id != 0) return PartialView("~/Views/Cadastro/Componentes/Art/_ProfissionalSistema.cshtml", _emissaoArtApp.ObterCabecalhoArt(id));

            var profissional = profissionalSistemaApp.ObterConvertendoEmViewModel(UsuarioLogado.PessoaID);
            var cabecalho = Mapper.Map<CabecalhoArtViewModel>(profissional) ?? new CabecalhoArtViewModel();
            return PartialView("~/Views/Cadastro/Componentes/Art/_ProfissionalSistema.cshtml", cabecalho);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult MenuAssistentePassos(int id, int passo)
        {
            var viewModel = _emissaoArtApp.ObterPassosParaMenu(id);
            viewModel.PassoAtual = passo;
            return PartialView("~/Views/Art/Emissao/_Menu.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult Emitir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var url = ControllerContext.RouteData.Values["controller"].ToString();
            var tipo = url.Contains("Multipla") ? ETipoArt.MULTIPLA_MENSAL : url.Contains("Cargo") ? ETipoArt.CARGO__FUNÇÃO : ETipoArt.OBRA_SERVIÇO;

            var viewModel = _emissaoArtApp.EmitirArt(tipo, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            switch (viewModel.TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    return RedirectToAction("TipoParticipacaoTecnica", "ArtObraServico", new { id = viewModel.ArtID });
                case ETipoArt.MULTIPLA_MENSAL:
                    return RedirectToAction("Empresa", "ArtMultiplaMensal", new { id = viewModel.ArtID });
                case ETipoArt.CARGO__FUNÇÃO:
                    return RedirectToAction("DadosContratante", "Art", new { id = viewModel.ArtID });
            }

            return RedirectToAction("Index");
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult ContinuarEmissao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterPassosParaMenu(id);
            if (viewModel.TipoArtValorID == 0) return RedirectToAction("Index");

            return RedirectToAction(viewModel.ObterActionPorPasso(viewModel.PassoAtual), viewModel.ObterControllerPorPasso(viewModel.PassoAtual), new { id = viewModel.ArtID });
        }

        [PermissaoAcesso("Emitir", controller)]
        public JsonResult ExisteConvenio(ETipoAcaoInstitucional tipoAcao, string numero)
        {
            return Json(new { text = _convenioApp.ExisteConvenioPorTipoENumero(tipoAcao, numero) ? "OK" : "Convênio não encontrado!" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult DadosContratante(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarDadosContratante(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            MontaDropMunicipio(viewModel.EnderecoArt);
            return View("~/Views/Art/Emissao/DadosContratante.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult DadosContratante(ContratanteArtViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarDadosContratante(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return viewModel.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO ?
                RedirectToAction("EmitirVinculoContratual", "ArtCargoFuncao", new { id = viewModel.ArtID }) :
                RedirectToAction("DadosObraServico", "ArtObraServico", new { id = viewModel.ArtID });

            MontaDropMunicipio(viewModel.EnderecoArt);
            return View("~/Views/Art/Emissao/DadosContratante.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult DeclaracoesEntidadeClasseLei(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaInformarDeclaracoesEntidadeClasseLei(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Index");

            viewModel.EntidadesClasse = ObterEntidadeClasse(viewModel.EntidadeClasseID);
            return View("~/Views/Art/Emissao/DeclaracoesEntidadeClasseLei.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Emitir", controller)]
        public ActionResult DeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _emissaoArtApp.InformarDeclaracoesEntidadeClasseLei(viewModel, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido)
            {
                switch (viewModel.TipoArtValorID)
                {
                    case ETipoArt.OBRA_SERVIÇO:
                        return RedirectToAction("DeclaracaoSubEmpreitada", "ArtObraServico", new { id = viewModel.ArtID });
                    case ETipoArt.MULTIPLA_MENSAL:
                    case ETipoArt.CARGO__FUNÇÃO:
                        return RedirectToAction("ConfirmacaoEmissao", new { id = viewModel.ArtID });
                }
            }

            viewModel.EntidadesClasse = ObterEntidadeClasse(viewModel.EntidadeClasseID);
            return View("~/Views/Art/Emissao/DeclaracoesEntidadeClasseLei.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("ConfirmacaoEmissao", "Art")]
        public ActionResult ConfirmacaoEmissao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ObterParaConfirmacaoEmissao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());
            if (!viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/ConfirmacaoEmissao.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("ConfirmacaoEmissao", "Art")]
        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.ConfirmarEmissao(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return View("~/Views/Art/Emissao/ConfirmacaoEmissao.cshtml", viewModel);

            if (_emissaoArtApp.Entidade.ArtVinculadaID.HasValue) _enviarEmail.EnviarEmailNotificadorArt(_emissaoArtApp.Entidade);

            if (_emissaoArtApp.Entidade.EhSubstituicao && _emissaoArtApp.Entidade.PossuiArtSubstituicao) return RedirectToAction("Visualizar", "ArtSubstituicao", new { id = viewModel.ArtID });

            if (_emissaoArtApp.Entidade.EhAposteriori || !string.IsNullOrEmpty(_emissaoArtApp.Entidade.NumeroArtSubstituida)) return RedirectToAction("Index");

            return RedirectToAction("ImpressaoDocumentacao", new { id = viewModel.ArtID });
        }

        [HttpGet, PermissaoAcesso("ConfirmacaoEmissao", "Art")]
        public ActionResult SalvarRascunho(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _emissaoArtApp.SalvarRascunho(id, UsuarioLogado);
            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("Index");

            return View("~/Views/Art/Emissao/ConfirmacaoEmissao.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public JsonResult BuscarDadosContratante(string cpfcnpj)
        {
            return Json(_contratanteArtApp.ObterUltimoContratante(cpfcnpj, UsuarioLogado)?.NomeContratante ?? string.Empty, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult BuscarEnderecoContratante(string cpfcnpj, ETipoArt tipoArt)
        {
            var viewModel = _contratanteArtApp.ObterUltimoContratante(cpfcnpj, UsuarioLogado);
            viewModel.TipoArtValorID = tipoArt;
            return PartialView("~/Views/Art/_EnderecoContratanteAgrupador.cshtml", viewModel);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult ObterEnderecoContratante(string cep)
        {
            var endereco = Mapper.Map<ContratanteArtViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            return PartialView("~/Views/Art/_EnderecoContratante.cshtml", endereco);
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult ObterEnderecoContratanteInternacional()
        {
            return PartialView("~/Views/Art/_EnderecoContratanteInternacional.cshtml", new ContratanteArtViewModel());
        }

        [PermissaoAcesso("Emitir", controller)]
        public ActionResult RedirecionarArtGalera()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var profGaleraBusiness = new ProfissionalGaleraBusiness { UsuarioLogado = UsuarioLogado };
            profGaleraBusiness.GerarAcessoGalera();
            if (profGaleraBusiness.EhValido)
            {
                var url = Configuracao.TipoPublicacao.Equals("Producao") ? string.Empty : "testeGalera/";
                TempData["AcessoGalera"] = $"http://extranet.creams.org.br/{url}creams/artweb/AutenticacaoHash.php?hasch={profGaleraBusiness.Entidade.Senha}";
            }

            EmiteMensagem(profGaleraBusiness.ObterMensagens());
            return RedirectToAction("Index");
        }

        protected void MontaDropMunicipio(ArtObraServicoDadosViewModel dados)
        {
            dados.EnderecoArt = dados.EnderecoArt ?? new EnderecoArtViewModel();
            dados.EnderecoArt.UnidadeFederativaID = dados.EnderecoArt.UnidadeFederativaID ?? EUF.MS;
            dados.EnderecoArt.Municipios = _municipioApp.ObterPorUF(dados.EnderecoArt.UnidadeFederativaID ?? 0).ToList();
        }
    }
}