namespace Application.Interfaces.Modules.Tarefa
{
    using Architecture;
    using Application.ViewModel.Tarefa;
    using Application.ViewModel.Tarefa.Anotacao;
    using Application.ViewModel.Tarefa.Apontamento;
    using Application.ViewModel.Tarefa.Classificacao;
    using Application.ViewModel.Tarefa.Visualizar;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Tarefa;
    using Domain.Architecture;
    public interface ITarefaApplication : IBaseApplication<Tarefa>
    {
        VisualizarTarefaViewModel Cancelar(int tarefaID, UsuarioLogado usuarioLogado);
        VisualizarTarefaViewModel ObterParaVisualizarPeloInteressado(int tarefaID, UsuarioLogado usuarioLogado);
        VisualizarTarefaViewModel ObterPorIDParaVisualizar(int tarefaID);
        VisualizarTarefaViewModel ObterParaInteragir(int tarefaID, UsuarioLogado usuarioLogado);
        TarefaViewModel Inserir(TarefaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        AutorizacaoApontamentoViewModel Autorizar(AutorizacaoApontamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        AtribuirApontamentoViewModel Atribuir(AtribuirApontamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        TransferirApontamentoViewModel Transferir(TransferirApontamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        IterarApontamentoViewModel Inteirar(IterarApontamentoViewModel viewModel,string nomeBanco, UsuarioLogado usuarioLogado);
        TarefaClassificacaoViewModel Classificar(TarefaClassificacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        TarefaAnotacaoViewModel Anotar(TarefaAnotacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        AlterarServicoTarefaApontamentoViewModel AlterarServico(AlterarServicoTarefaApontamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        AlterarServicoTarefaApontamentoViewModel ObterParaAlterarServico(int tarefaID, UsuarioLogado usuarioLogado);
        bool PodeAlterarServico(int tarefaID, UsuarioLogado usuarioLogado);
        int QuantidadeSolicitacaoConcluidaUsuario(int usuarioID);
        int QuantidadeOcorrenciaPendenteArea(int usuarioID);
        int QuantidadeOcorrenciaPendenteUsuario(int usuarioID);
        EmissorDeRelatorio EmitirRelatorioTarefa(int tarefaID);
        EmissorDeRelatorio EmitirRelatorioApontamento(UsuarioLogado usuarioLogado);
    }
}