namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia.Decisao
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Entities.Reuniao.Votacao;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Poco.Reuniao;
    public interface IDecisaoReuniaoService : IBaseService<Reuniao>
    {
        Reuniao InformarUltimoNumeroDecisao(Guid codigo, int numero, UsuarioLogado usuarioLogado);
        Reuniao ObterPorCodigo(Guid codigo);
        Reuniao GerarDecisaoProcessoAI(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao EditarDecisao(Guid codigo, ReuniaoDecisaoItem decisao, UsuarioLogado usuarioLogado);
        Reuniao FinalizarDecisaoProcessoAI(Guid codigo,int reuniaoDecisaoItemID, string nomeBanco, UsuarioLogado usuarioLogado);
        Reuniao FinalizarDecisaoProcessoAI(Guid codigo, List<int> reuniaoDecisaoItensIDs, string nomeBanco, UsuarioLogado usuarioLogado);
        Reuniao FinalizarDecisaoProcessoAtendimento(Guid codigo, List<int> reuniaoDecisaoItensIDs, string nomeBanco, UsuarioLogado usuarioLogado);
        Reuniao GerarDecisaoProcessoAtendimento(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao GerarDecisaoProcessoAdministrativo(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao FinalizarDecisaoProcessoAdministrativo(Guid codigo, List<int> reuniaoDecisaoItensIDs, string nomeBanco, UsuarioLogado usuarioLogado);
        Reuniao GerarDecisaoGenerica(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao FinalizarDecisaoGenerica(Guid codigo, List<int> reuniaoDecisaoItensIDs, string nomeBanco, UsuarioLogado usuarioLogado);
        GerarPdfDecisoesPoco GerarPdfDecisoesReuniaoPorTipo(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso, UsuarioLogado usuarioLogado);
    }
}
