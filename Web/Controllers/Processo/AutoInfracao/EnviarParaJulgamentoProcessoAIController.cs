namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Processo.AutoInfracao.Julgamento;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Architecture;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("EnviarParaJulgamento", _controller)]
        public ActionResult CarregarModalEnviarProcessoAIParaJulgamento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new EnviarParaJulgamentoProcessoAIViewModel();
            var processoAutoInfracaoViewModel = _processoAutoInfracaoApp.ObterParaEnviarParaJulgamento(id);
            if (!processoAutoInfracaoViewModel.EhValido)
            {
                EmiteMensagem(processoAutoInfracaoViewModel.ObterMensagens());
                viewModel.EhValido = false;
            }
            else
                viewModel.ConfigurarParaEnviarParaJulgamento(processoAutoInfracaoViewModel, _processoAIInstanciaJulgadoraApp.ObterTodasAtivas());

            return PartialView("~/Views/Processo/AutoInfracao/Julgamento/_ModalEnviarParaJulgamento.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("EnviarParaJulgamento", _controller)]
        public ActionResult EnviarParaJulgamento(EnviarParaJulgamentoProcessoAIViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = GerarRelatorioRecurso(viewModel);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            viewModel = _processoAutoInfracaoApp.EnviarParaJulgamento(viewModel, WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return PartialView("~/Views/Processo/AutoInfracao/Visualizar/_Visualizar.cshtml", ConfigurarViewModelVisualizacao(_processoAutoInfracaoApp.ObterParaVisualizar(viewModel.ProcessoAutoInfracaoID), EAbaVisualizarProcessoAutoInfracao.Julgamento));
        }

        private EnviarParaJulgamentoProcessoAIViewModel GerarRelatorioRecurso(EnviarParaJulgamentoProcessoAIViewModel viewModel)
        {
            if (!viewModel.DefesaRecursoID.HasValue)
            {
                viewModel.DocumentoRecurso = null;
                return viewModel;
            }

            try
            {
                _defesaRecursoApp.EntidadeRelatorio = new Relatorio { ID = viewModel.DefesaRecursoID };
                if (!_defesaRecursoApp.ExisteRelatorio())
                {
                    viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do recurso!");
                    return viewModel;
                }

                viewModel.DocumentoRecurso = new DocumentoPdf
                {
                    DocumentoID = viewModel.DefesaRecursoID.Value,
                    Arquivo = new EmitirRelatorio(_defesaRecursoApp.EmitirRelatorio()).ObtemRelatorioBinario(),
                    Data = Now,
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF
                };
                return viewModel;
            }
            catch
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o relatório do recurso!");
                return viewModel;
            }
        }
    }
}