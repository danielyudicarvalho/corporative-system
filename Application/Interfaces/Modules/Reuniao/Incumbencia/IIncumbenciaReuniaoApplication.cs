namespace Application.Interfaces.Modules.Reuniao.Incumbencia
{
    using Commons.Util.PDF;
    using Domain.Architecture;
    using System;
    using Architecture;
    using Application.ViewModel.Reuniao.Incubencia;
    using Application.ViewModel.Reuniao.Incubencia.Decisao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.ConstantTypes.Reuniao;
    public interface IIncumbenciaReuniaoApplication : IBaseApplication<Reuniao>
    {
        GerenciarIncumbenciaViewModel ObterPorCodigo(Guid codigo);
        GerenciarIncumbenciaViewModel GerarDecisaoGenerica(Guid codigo, UsuarioLogado usuarioLogado);
        GerenciarIncumbenciaViewModel GerarDecisaoAI(Guid codigo, UsuarioLogado usuarioLogado);
        GerenciarIncumbenciaViewModel GerarDecisaoAtendimento(Guid codigo, UsuarioLogado usuarioLogado);
        GerenciarIncumbenciaViewModel GerarDecisaoProcessoAdm(Guid codigo, UsuarioLogado usuarioLogado);
        GerenciarIncumbenciaViewModel GerarProcessoAdministrativo(Guid codigo, DocumentoPdf relatorioPauta, DocumentoPdf relatorioListaPresenca,string nomeBanco, UsuarioLogado usuarioLogado);
        GerenciarIncumbenciaViewModel GerarAta(Guid codigo, UsuarioLogado usuarioLogado);
        FinalizarDecisaoReuniaoViewModel ObterParaFinalizarDecisaoPorTipoProcesso(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso, UsuarioLogado usuarioLogado);
        FinalizarDecisaoReuniaoViewModel FinalizarDecisaoGenerica(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        FinalizarDecisaoReuniaoViewModel FinalizarDecisaoProcessoAI(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        FinalizarDecisaoReuniaoViewModel FinalizarDecisaoProcessoAtendimento(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        FinalizarDecisaoReuniaoViewModel FinalizarDecisaoProcessoAdministrativo(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        EditarDecisaoReuniaoViewModel ObterParaEditarDecisao(Guid codigo, int reuniaoDecisaoItemID);
        EditarDecisaoReuniaoViewModel EditarDecisao(EditarDecisaoReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        InformarUltimoNumeroDecisaoViewModel InformarUltimoNumeroDecisao(InformarUltimoNumeroDecisaoViewModel viewModel, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioAta(int reuniaoAtaID);
        EmissorDeRelatorio EmitirRelatorioListaPresenca(Guid codigo);
        GerarPdfDecisoesViewModel GerarPdfDecisoesReuniaoPorTipo(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso, UsuarioLogado usuarioLogado);
    }
}
