namespace MVC.Controllers.Processo.Administrativo
{
    using Application.ViewModel.Processo.Administrativo.Documento.Assinatura;
    using Architecture;
    using Commons.Util;
    using Commons.Util.PDF;
    using Domain.Logic.Entities.Poco.Autenticacao;
    using MVC.ConsultaAnuidadeConfeaService;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using System.Web.Mvc;

    public partial class ProcessoAdministrativoController
    {
        [HttpPost, PermissaoAcesso("Assinar", controller)]
        public ActionResult ConsultaDocumentosPendentesDeAssinaturaGovBr(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioLogadoGovBr) return RedirectToAction("UsuarioNaoEstaLogado");

            return PartialView("~/Views/Processo/Administrativo/Documento/Assinar/_AssinarGovBr.cshtml", ConsultaAssinarDocumento(viewModel));
        }

        [PermissaoAcesso("Assinar", controller), HttpPost]
        public ActionResult AssinarGovBr(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel)
        {
            if (!UsuarioLogadoGovBr)
                return AlertErro(new List<Mensagem> { new Mensagem("Para utilizar o serviço de Assinatura Eletrônica GOV.BR, faça o seu Login no e-Crea utilizando a sua conta Gov.Br", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });

            viewModel.ConfigurarAssinaturaGovBr();
            if (!viewModel.ValidarSelecao()) return AlertErro(viewModel.ObterMensagens());

            TempData["viewModel"] = viewModel;

            return null;
        }

        [PermissaoAcesso("Assinar", controller)]
        public ActionResult SolicitarAutorizacaoGovBr()
        {
            if (!UsuarioLogadoGovBr) return RedirectToAction("UsuarioNaoEstaLogado");

            var redirectUri = $"{Configuracao.EnderecoDaAplicacao}/ProcessoAdministrativo/BloquearDocumentoAssinaturaGovBr";
            var authorizeUri = $"{Configuracao.ServidorOAuthGovBr}/oauth2.0/authorize?response_type=code&redirect_uri={redirectUri}&scope=signature_session&client_id={Configuracao.ClientIdGovBrAssinatura}";
            return Redirect(authorizeUri);
        }

        [PermissaoAcesso("Assinar", controller)]
        public async Task<ActionResult> BloquearDocumentoAssinaturaGovBr()
        {
            if (!UsuarioLogadoGovBr) return RedirectToAction("UsuarioNaoEstaLogado");

            string code = Request.QueryString["code"];

            if (string.IsNullOrEmpty(code))
            {
                AdicionarMensagem("NÃO foi possível OBTER o ACESSO aos serviços GOV.BR!", ETipoMensagem.ERRO);
                EmiteMensagem();
                return RedirectToAction("Assinar");
            }

            if (TempData["viewModel"] == null)
            {
                AdicionarMensagem("NÃO foi possível recuperar a Lista de Processos Selecionados para Assinatura!", ETipoMensagem.ERRO);
                EmiteMensagem();
                return RedirectToAction("Assinar");
            }

            ConsultaAssinarDocumentoProcessoAdmViewModel viewModel = (ConsultaAssinarDocumentoProcessoAdmViewModel)TempData["viewModel"];

            foreach (var solicitacao in viewModel.Solicitacoes.Where(x => x.Selecionado))
            {
                if (solicitacao.TipoAssinaturaValorID != Domain.Logic.ConstantTypes.Processo.Administrativo.ETipoAssinaturaDocumento.CERTIFICADO_GOVBR)
                {
                    AdicionarMensagem($"Documento ID: {solicitacao.ProcessoAdmDocumentoID}  Possui Tipo de Assinatura Diferente de GovBr!", ETipoMensagem.ERRO);
                    EmiteMensagem();
                    return RedirectToAction("Assinar");
                }
                _processoAdmDocumentoApp.BloquearDocumentoParaAssinatura(solicitacao, UsuarioLogado);
                solicitacao.Bloqueado = _processoAdmDocumentoApp.Entidade.EhValido;
                AdicionarMensagens(_processoAdmDocumentoApp.Entidade.ObterMensagens());
            }

            if (!viewModel.ValidarBloqueioParaAssinaturaDigital())
            {
                EmiteMensagem(viewModel.ObterMensagens());
                return RedirectToAction("Assinar");
            }

            CertificadoGovBr certificado = await ObterCertificadoGovBr(code);

            if (!certificado.EhValido)
            {
                AdicionarMensagem(certificado.Mensagem, ETipoMensagem.ERRO);
                EmiteMensagem();
                return RedirectToAction("Assinar");
            }

            TempData["certificado"] = certificado;
            TempData["cargoID"]     = viewModel.CargoGovBrID;

            return RedirectToAction("AssinarCertificadoGovBr");
        }

        [PermissaoAcesso("Assinar", controller)]
        public async Task<ActionResult> AssinarCertificadoGovBr()
        {
            if (!UsuarioLogadoGovBr) return RedirectToAction("UsuarioNaoEstaLogado");

            int? cargoID = (int?)TempData["cargoID"];
            CertificadoGovBr certificado = (CertificadoGovBr)TempData["certificado"];

            do
            {
                var solicitacaoViewModel = _consultaProcessoAdmControleAssinaturaApp.ObterSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(UsuarioLogado.UsuarioID);

                var viewModel = new ConsultaAssinarDocumentoProcessoAdmViewModel
                {
                    CargoID = cargoID,
                    VersaoAssinador = null,
                    Solicitacoes = new List<SolicitacaoPendenteDeAssinaturaViewModel>()
                };

                if (solicitacaoViewModel == null)
                {
                    AdicionarMensagem("NÃO foi possível Obter Documentos para Assinatura!", ETipoMensagem.ERRO);
                    EmiteMensagem();
                    return RedirectToAction("Assinar");
                }

                solicitacaoViewModel.ArquivoBase64 = solicitacaoViewModel.ArquivoID.HasValue ? _anexoApp.ObterAnexoPdfBase64PorArquivoID(solicitacaoViewModel.ArquivoID.Value) : Convert.ToBase64String(solicitacaoViewModel.Texto.HtmlParaPdf(WebConfig.EnderecoDaAplicacao));
                solicitacaoViewModel.Selecionado = true;
                viewModel.Solicitacoes.Add(solicitacaoViewModel);

                if (!viewModel.ValidarArquivosParaAssinaturaDigital())
                {
                    AdicionarMensagens(viewModel.ObterMensagens());
                    EmiteMensagem();
                    return RedirectToAction("Assinar");
                }

                RetornoBase retorno = await EnviarDocumentosParaAssinaturaGovBr(viewModel, certificado);

                if (!retorno.EhValido)
                {
                    AdicionarMensagem(retorno.Mensagem, ETipoMensagem.ERRO);
                    EmiteMensagem();
                    return RedirectToAction("Assinar");
                }

                viewModel.ConfigurarDocumentoAssinado();

                _processoAdmDocumentoApp.AssinarDocumento(viewModel, UsuarioLogado, WebConfig.NomeDoBancoArquivoAtivo);

                if (!_processoAdmDocumentoApp.Entidade.EhValido)
                {
                    AdicionarMensagens(_processoAdmDocumentoApp.Entidade.ObterMensagens());
                    EmiteMensagem();
                    return RedirectToAction("Assinar");
                }
            } while (_consultaProcessoAdmControleAssinaturaApp.ExisteSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(UsuarioLogado.UsuarioID));

            AdicionarMensagem("O(s) Documento(s) Foram assinados pelo GOV.BR com Sucesso!", ETipoMensagem.SUCESSO);
            
            EmiteMensagem();

            return RedirectToAction("Assinar");
        }

        private async Task<RetornoBase> EnviarDocumentosParaAssinaturaGovBr(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel, CertificadoGovBr certificado)
        {
            var retorno = new RetornoBase();
            retorno.EhValido = true;

            for (int i = 0; i < viewModel.Solicitacoes.Count; i++)
            {
                string arquivoAssinadoBase64 = await AssinarDocumentoNoGovBr(viewModel.Solicitacoes[i].ArquivoBase64, certificado);

                if (string.IsNullOrEmpty(arquivoAssinadoBase64))
                {
                    retorno.EhValido = false;
                    retorno.Mensagem += $"ERRO ao ASSINAR Documentos no Gov.Br! {viewModel.Solicitacoes[i].ProcessoAdmDocumentoID} - {certificado.Mensagem}";
                    return retorno;
                }
                viewModel.Solicitacoes[i].ArquivoAssinadoBase64 = arquivoAssinadoBase64;
                retorno.Mensagem += $"Documento ASSINADO Gov.Br: {viewModel.Solicitacoes[i].ProcessoAdmDocumentoID}";
            }
            return retorno;
        }
    }
}