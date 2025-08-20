namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Votacao
{
    using Architecture;
    using ConstantTypes.Reuniao;
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;
    using System.Collections.Generic;
    public interface IReuniaoService : IBaseService<Reuniao>
    {
        Reuniao IniciarReuniao(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        Reuniao ObterPorCodigo(Guid codigo);
        Reuniao Cancelar(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao Encerrar(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao PresidirReuniao(Guid codigo, Guid codigoParticipante, UsuarioLogado usuarioLogado);
        Reuniao ParticiparVotacao(Guid codigo, Guid codigoParticipante, bool participar, UsuarioLogado usuarioLogado);
        Reuniao IniciarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao ConfirmarPresenca(Guid codigo, string senha, UsuarioLogado usuarioLogado);
        Reuniao EncerrarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao ObterParaEditarItemSubitem(Guid codigo, int reuniaoItemID);
        Reuniao EditarItem(Guid codigo, int reuniaoItemID, string resumo, EAcaoReuniaoPautaItem? acaoValorID, UsuarioLogado usuarioLogado);
        ReuniaoItem ObterItemParaPedirVistas(Guid codigo, int reuniaoItemID);
        Reuniao PedirVistas(Guid codigo, int reuniaoItemID, Guid codigoParticipante, UsuarioLogado usuarioLogado);
        Reuniao RemoverPedidoVistas(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        Reuniao RemoverItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        Reuniao ReativarItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        Reuniao MoverItemOuSubitemParaCima(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        Reuniao MoverItemOuSubitemParaBaixo(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        Reuniao IniciarVotacao(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao ObterParaColocarEmVotacao(Guid codigo);
        Reuniao ColocarEmVotacao(Guid codigo, ETipoVotacaoReuniao tipoVotacao, List<int> itens, UsuarioLogado usuarioLogado);
        Reuniao ObterParaVotar(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao ObterParaPresidenteVotar(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao CancelarVotacao(Guid codigo, int reuniaoVotacaoID, UsuarioLogado usuarioLogado);
        Reuniao CancelarItemVotacao(Guid codigo, int reuniaoVotacaoItemID, UsuarioLogado usuarioLogado);
        Reuniao Votar(Guid codigo, ETipoOpcaoVotoReuniao? votoValorID, int? reuniaoVotacaoOpcaoID, string senha, UsuarioLogado usuarioLogado);
        Reuniao VotarPresidente(Guid codigo, ETipoOpcaoVotoReuniao? votoValorID, int? reuniaoVotacaoOpcaoID, string senha, UsuarioLogado usuarioLogado);
        Reuniao EncerrarVotacao(Guid codigo, UsuarioLogado usuarioLogado);
        Reuniao ObterParaInserirItemSubitem(Guid codigo, int? reuniaoItemPaiID);
        Reuniao InserirItemSubitem(Guid codigo, int? reuniaoItemPaiID, EAcaoReuniaoPautaItem acaoValorID, string resumo, UsuarioLogado usuarioLogado);
        Reuniao AdicionarOpcaoVotacao(Guid codigo, string descricao, UsuarioLogado usuarioLogado);
        Reuniao CancelarOpcaoVotacao(Guid codigo, int reuniaoVotacaoOpcaoID, UsuarioLogado usuarioLogado);
    }
}