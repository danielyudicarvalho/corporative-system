namespace Application.Interfaces.Modules.Receiturario.Externa
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario.Externa;
    using System.Collections.Generic;
    using ViewModel.Receituario.Externa;
    using ViewModel.Receituario.Externa.Visualizar;

    public interface IReceitaAgroExternaApplication : IBaseApplication<ReceitaAgroExterna>
    {
        RetornoReceitaAgroExternaViewModel Inserir(ReceitaAgroExternaRecebimentoViewModel receitaAgroExternaViewModel);
        VisualizarReceitaAgroExternaViewModel ObterParaVisualizar(int receitaAgroExternaID, UsuarioLogado usuarioLogado);
        ProcessarReceitaAgroExternaViewModel ProcessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado);
        ProcessarReceitaAgroExternaViewModel ReprocessarReceitas(int quantidadeRegistros, UsuarioLogado usuarioLogado);
        ProcessarReceitaAgroExternaViewModel ReprocessarReceita(int receitaAgroExternaID, UsuarioLogado usuarioLogado);
        List<VisualizarReceitaAgroExternaViewModel> ObterReceitasQueEstaoAguardandoProcessamentoParaValidarNoWbsIagro(int quantidade);
        ProcessarReceitaAgroExternaViewModel ProcessarReceitasQueForamValidadasNoWbsIagro(List<VisualizarReceitaAgroExternaViewModel> receitas, UsuarioLogado usuarioLogado);
        RetornoConsultaReceitaAgroExternaViewModel ObterPorCpfNumeroReceitaExterna(ConsultaReceitaAgroExternaWbsViewModel consultaReceitaAgroExterna);
    }
}