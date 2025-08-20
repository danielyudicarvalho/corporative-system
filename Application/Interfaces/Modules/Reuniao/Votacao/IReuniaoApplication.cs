namespace Application.Interfaces.Modules.Reuniao.Votacao
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System;
    using ViewModel.Reuniao.Votacao;
    using ViewModel.Reuniao.Votacao.Visualizar;
    public interface IReuniaoApplication : IBaseApplication<Reuniao>
    {
        void IniciarReuniao(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel ObterParaVisualizar(Guid codigo);
        GerenciarVotacaoViewModel ObterParaGerenciarVotacao(Guid codigo, int? reuniaoVotacaoID);
        CarregarProcessosReuniaoItemViewModel ObterProcessosParaVisualizacaoPorItemPaiID(Guid codigo, int reuniaoItemPaiID, int ultimaOrdem);
        VisualizarReuniaoViewModel Cancelar(Guid codigo, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel Encerrar(Guid codigo, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel PresidirReuniao(Guid codigo, Guid codigoParticipante, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel ParticiparVotacao(Guid codigo, Guid codigoParticipante, bool participar, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel IniciarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado);
        ConfirmarPresencaViewModel ConfirmarPresenca(ConfirmarPresencaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel EncerrarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado);
        PedirVistasReuniaoViewModel ObterItemParaPedirVistas(Guid codigo, int reuniaoItemID);
        VisualizarReuniaoViewModel PedirVistas(PedirVistasReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        ItemReuniaoViewModel ObterParaEditarItemSubitem(Guid codigo, int reuniaoItemID);
        ItemReuniaoViewModel EditarItem(ItemReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel RemoverPedidoVistas(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel RemoverItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel ReativarItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel MoverItemOuSubitemParaCima(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoViewModel MoverItemOuSubitemParaBaixo(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado);
        ColocarEmVotacaoReuniaoViewModel ObterParaColocarEmVotacao(Guid codigo);
        ColocarEmVotacaoReuniaoViewModel ObterItensAtivosParaColocarEmVotacao(Guid codigo, int reuniaoItemPaiID);
        ColocarEmVotacaoReuniaoViewModel ColocarEmVotacao(ColocarEmVotacaoReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        VotarReuniaoViewModel ObterParaVotar(Guid codigo, UsuarioLogado usuarioLogado);
        VotarReuniaoViewModel Votar(VotarReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        GerenciarVotacaoViewModel IniciarVotacao(Guid codigo, UsuarioLogado usuarioLogado);
        GerenciarVotacaoViewModel CancelarVotacao(Guid codigo, int reuniaoVotacaoID, UsuarioLogado usuarioLogado);
        GerenciarVotacaoViewModel CancelarItemVotacao(Guid codigo, int reuniaoVotacaoItemID, UsuarioLogado usuarioLogado);
        GerenciarVotacaoViewModel EncerrarVotacao(Guid codigo, UsuarioLogado usuarioLogado);
        VotarReuniaoViewModel ObterParaPresidenteVotar(Guid codigo, UsuarioLogado usuarioLogado);
        VotarReuniaoViewModel VotarPresidente(VotarReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        PainelVerificacaoQuorumVotacaoViewModel ObterParaAcompanharVotacao(Guid codigo);
        ItemReuniaoViewModel ObterParaInserirItemSubitem(Guid codigo, int? reuniaoItemPaiID);
        ItemReuniaoViewModel InserirItemSubitem(ItemReuniaoViewModel viewModel, UsuarioLogado usuarioLogado);
        GerenciarVotacaoViewModel AdicionarOpcaoVotacao(AdicionarOpcaoVotacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        GerenciarVotacaoViewModel CancelarOpcaoVotacao(Guid codigo, int reuniaoVotacaoOpcaoID, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioConvocacao(int id, UsuarioLogado usuarioLogado);
    }
}