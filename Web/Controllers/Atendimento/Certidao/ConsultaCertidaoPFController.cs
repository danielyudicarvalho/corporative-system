namespace MVC.Controllers.Atendimento.Certidao
{
    using Application.ViewModel.Relatorios;
    using Application.ViewModel.Atendimento.Certidao.PF;
    using Architecture;
    using AutoMapper;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System.Web.Mvc;
    public partial class CertidaoPFController
    {
        [PermissaoAcesso("Index", controller)]
        public ActionResult Index(int? certidaoPessoaFisicaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaCertidaoPFViewModel();
            if (UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO)
                viewModel = Mapper.Map<ConsultaCertidaoPFViewModel>(UsuarioLogado);

            if (certidaoPessoaFisicaID.HasValue)
            {
                viewModel.CertidaoPessoaFisicaID = certidaoPessoaFisicaID;
                ConsultaCertidao(viewModel);
            }

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Atendimento/Certidao/PF/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult PesquisarCertidao(ConsultaCertidaoPFViewModel viewModel)
        {
            ConsultaCertidao(viewModel);
            return PartialView("~/Views/Atendimento/Certidao/PF/_ResultadoPesquisaMnt.cshtml", viewModel);
        }


        private void ConsultaCertidao(ConsultaCertidaoPFViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaCertidaoPessoaFisicaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }


        [PermissaoAcesso("ImprimirCatSemRegistro", controller)]
        public ActionResult ImprimirCatSemRegistro(string numero)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirCertidaoPorNumeroETipo", new { numero = numero, tipo = ETipoCertidaoPF.Acervo_Técnico_sem_registro })));
        }

        [PermissaoAcesso("ImprimirCatComRegistro", controller)]
        public ActionResult ImprimirCatComRegistro(string numero)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirCertidaoPorNumeroETipo", new { numero = numero, tipo = ETipoCertidaoPF.Acervo_Técnico_com_registro })));
        }

        [PermissaoAcesso("ImprimirRegistroPessoaFisica", controller)]
        public ActionResult ImprimirRegistroPessoaFisica(string numero)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirCertidaoPorNumeroETipo", new { numero = numero, tipo = ETipoCertidaoPF.Registro_de_Pessoa_Física })));
        }

        [PermissaoAcesso("ImprimirGeorreferenciamento", controller)]
        public ActionResult ImprimirGeorreferenciamento(string numero)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirCertidaoPorNumeroETipo", new { numero = numero, tipo = ETipoCertidaoPF.Georreferenciamento })));
        }

        [PermissaoAcesso("ImprimirRegistroDesatualizadaPessoaFisica", controller)]
        public ActionResult ImprimirRegistroDesatualizadaPessoaFisica(string numero)
        {

            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirRegistroDesatualizada", new { numero = numero })));
        }

        [PermissaoAcesso("ImprimirRegistroDesatualizadaPessoaFisica", controller)]
        public ActionResult ImprimirRegistroDesatualizada(string numero)
        {
            _certidaoPessoaFisicaApp.ValidarImpressaoCertidaoDeRegistroDesatualizada(numero, UsuarioLogado);

            if (!_certidaoPessoaFisicaApp.Entidade.EhValido)
                return File(_certidaoPessoaFisicaApp.Entidade.ObterMensagensPorExtenso().TextoParaPdf(), "application/pdf");

            return new EmitirRelatorio(_certidaoPessoaFisicaApp.EmitirRelatorio(numero, WebConfig.EnderecoDaAplicacao));
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ImprimirCertidao(string numero, ETipoCertidaoPFConsulta tipo)
        {
            switch (tipo)
            {
                case ETipoCertidaoPFConsulta.Registro_de_Pessoa_Física:
                    return RedirectToAction("ImprimirRegistroPessoaFisica", new { numero });
                case ETipoCertidaoPFConsulta.Acervo_Técnico_sem_registro:
                    return RedirectToAction("ImprimirCatSemRegistro", new { numero });
                case ETipoCertidaoPFConsulta.Georreferenciamento:
                    return RedirectToAction("ImprimirGeorreferenciamento", new { numero });
                default:
                    return null;
            }
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult ImprimirCertidaoPorNumeroETipo(string numero, ETipoCertidaoPF tipo)
        {
            if (!_certidaoPessoaFisicaApp.ExisteRelatorio(numero))
                return File($"Não existe certidão com o número {numero}!".TextoParaPdf(), "application/pdf");

            switch (tipo)
            {
                case ETipoCertidaoPF.Registro_de_Pessoa_Física:
                    _certidaoPessoaFisicaApp.ValidarImpressaoCertidaoDeRegistro(numero, UsuarioLogado);
                    if (!_certidaoPessoaFisicaApp.Entidade.EhValido)
                        return File(_certidaoPessoaFisicaApp.Entidade.ObterMensagensPorExtenso().TextoParaPdf(), "application/pdf");
                    return new EmitirRelatorio(_certidaoPessoaFisicaApp.EmitirRelatorio(numero, WebConfig.EnderecoDaAplicacao));
                case ETipoCertidaoPF.Acervo_Técnico_sem_registro:
                    return new EmitirRelatorio(_certidaoPessoaFisicaApp.EmitirRelatorioAcervoTecnicoSemRegistro(numero, WebConfig.EnderecoDaAplicacao));
                case ETipoCertidaoPF.Georreferenciamento:
                    return new EmitirRelatorio(_certidaoPessoaFisicaApp.EmitirRelatorioGeorreferenciamento(numero, WebConfig.EnderecoDaAplicacao));
                case ETipoCertidaoPF.Acervo_Técnico_com_registro:
                    return new EmitirRelatorio(_certidaoPessoaFisicaApp.EmitirRelatorioAcervoTecnicoComRegistro(numero, WebConfig.EnderecoDaAplicacao));
                default:
                    return null;
            }
        }
    }
}