namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Cadastro.Arquivo.Anexo;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Architecture;
    using Commons.Util;
    using System.Linq;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    public partial class FichaVisitaController
    {

        [PermissaoAcesso("AtualizarSituacao", _controller)]
        public ActionResult CarregarViewAtualizarSituacao(int id, ESituacaoFichaVisita situacao)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            switch (situacao)
            {
                case ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA:
                    return PartialView("~/Views/Fiscalizacao/FichaVisita/Visualizar/_ViewAtualizarSituacaoAguardandoDecisaoCamara.cshtml", new AtualizarSituacaoFichaVisitaViewModel { ProcessoAdministrativoID = _business.Obter(id)?.ProcessoAdministrativoID });
                case ESituacaoFichaVisita.EM_ANÁLISE:
                    return PartialView("~/Views/Fiscalizacao/FichaVisita/Visualizar/_ViewAtualizarSituacaoEmAnalise.cshtml", new AtualizarSituacaoFichaVisitaViewModel {Motivos =  _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Ficha_de_Visita________Em_Análise).ToList()});
                default:
                    return PartialView("~/Views/Fiscalizacao/FichaVisita/Visualizar/_ViewAtualizarSituacaoPendenteOuAguardandoAssinatura.cshtml", _business.ObterParaAtualizarSituacaoParaPendenteOuAguardandoAssinatura(id));
            }
        }



        [HttpPost, PermissaoAcesso("AtualizarSituacao", _controller)]
        public ActionResult AtualizarSituacao(AtualizarSituacaoFichaVisitaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _business.AtualizarSituacao(ConfigurarAnexosParaAtualizarSituacao(viewModel), _processoAdministrativoApp, _processoAdmDocumentoApp, _documentoApp, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            if (!viewModel.EhValido)
            {
                viewModel.LimparMensagem(ETipoMensagem.SUCESSO);
                viewModel.LimparMensagem(ETipoMensagem.INFORMATIVO);
                viewModel.LimparMensagem(ETipoMensagem.AVISO);
                return AlertErro(viewModel.ObterMensagens());
            }

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Fiscalizacao/FichaVisita/Visualizar/_Visualizar.cshtml", ConfigurarViewModelParaVisualizacao(new FichaVisitaViewModel { FichaVisita = _business.Entidade?? _business.Obter(viewModel.FichaVisitaID) }));
        }

        private AtualizarSituacaoFichaVisitaViewModel ConfigurarAnexosParaAtualizarSituacao(AtualizarSituacaoFichaVisitaViewModel viewModel)
        {
            try
            {
                switch (viewModel.SituacaoValorID)
                {
                    case ESituacaoAtualizarSituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA:
                        if (!viewModel.IncluirPdfFichaVisita) return viewModel;

                        viewModel.AnexoFichaVisita = new NovoAnexoViewModel
                        {
                            NomeArquivo = $"Ficha de Visita Nº {viewModel.FichaVisitaID}.pdf",
                            Arquivo = new EmitirRelatorio(_fichaVisitaApp.EmitirRelatorio(viewModel.FichaVisitaID)).ObtemRelatorioBinario()
                        };
                        break;
                    case ESituacaoAtualizarSituacaoFichaVisita.PENDENTE:
                        if (!viewModel.DocumentosSelecionadosProcessoAdm.Any()) return viewModel;

                        viewModel.DocumentosProcessoAdm = _business.ObterDocumentosAtivosDoProcessoAdmDaFichaDeVisita(viewModel.FichaVisitaID);
                        viewModel.DocumentosProcessoAdm.Where(documento => !documento.EhAnexo).ToList().ForEach(documento =>
                        {
                            documento.Anexo = new NovoAnexoViewModel
                            {
                                Arquivo = new EmitirRelatorio(_processoAdmLogGeracaoPdfApp.EmitirRelatorioProcessoAdmDocumentoTexto(documento.ProcessoAdmDocumentoID)).ObtemRelatorioBinario(),
                                NomeArquivo = $"{documento.Titulo}.pdf"
                            };
                        });
                        break;
                }
            }
            catch
            {
                // ignored
            }

            return viewModel;
        }
    }
}