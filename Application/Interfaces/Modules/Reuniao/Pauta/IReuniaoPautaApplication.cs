namespace Application.Interfaces.Modules.Reuniao.Pauta
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using ViewModel.Reuniao.Pauta.Inserir;
    using ViewModel.Reuniao.Pauta.Visualizar;

    public interface IReuniaoPautaApplication : IBaseApplication<ReuniaoPauta>
    {
        VisualizarReuniaoPautaViewModel ObterParaVisualizarPauta(int reuniaoPautaID);
        VisualizarReuniaoPautaViewModel Inserir(int agendaReuniaoID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel Cancelar(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        InserirPautaItemViewModel InserirItem(InserirPautaItemViewModel viewModel, UsuarioLogado usuarioLogado);
        InserirPautaItemViewModel ObterItemParaEditar(int reuniaoPautaID, int reuniaoPautaItemID);
        InserirPautaItemViewModel EditarItem(InserirPautaItemViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel CancelarItem(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel InserirItensProcessoAtendimento(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel InserirItensProcessoAI(int reuniaoPautaID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel MoverItemOuSubItemParaCima(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel MoverItemOuSubItemParaBaixo(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado);
        CarregarProcessosReuniaoPautaItemViewModel ObterProcessosParaVisualizacaoPorPautaItemPaiID(int reuniaoPautaID, int reuniaoPautaItemPaiID, int ultimaOrdem);
        bool ExisteRelatorio(int reuniaoPautaID);
        EmissorDeRelatorio EmitirRelatorio(int reuniaoPautaID);
    }
}