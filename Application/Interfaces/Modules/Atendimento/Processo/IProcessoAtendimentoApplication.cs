namespace Application.Interfaces.Modules.Atendimento.Processo
{
    using System.Web.Mvc;
    using Architecture;
    using System.Collections.Generic;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.DepartamentoAssessoriaTecnica.Processo;
    using Application.ViewModel.Processo.Atendimento;
    using Domain.Architecture;
    public interface IProcessoAtendimentoApplication : IBaseApplication<Processo>
    {
        ProcessoViewModel GerarProcessoAdm(int processoID, UsuarioLogado usuarioLogado);
        GerarPdfProcessoAtendimentoViewModel ObterDocumentosParaMergeDoPDF(int processoID);
        GerarPdfProcessoAtendimentoViewModel GerarPdf(GerarPdfProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado);
        AutorizarRejeitarRelatoViewModel ObterParaAutorizarRelato(int processoID,UsuarioLogado usuarioLogado);
        AutorizarRejeitarRelatoViewModel AutorizarRejeitarRelato(AutorizarRejeitarRelatoViewModel viewModel, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioCapaProcesso(GerarPdfProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioDiligencia(int diligenciaRelatoID);
        EmissorDeRelatorio EmitirRelatorioRelato(int relatoID);
        IList<Select2> ObterProcessosPorNumeroProtocoloCpfNome(Select2Query param);
        IList<SelectListItem> ObterPorIDSelectList(int processoID);
    }
}