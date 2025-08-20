namespace Application.Interfaces.Modules.Anuidade
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using System.Collections.Generic;
    using ViewModel.Anuidade;
    using ViewModel.Anuidade.Imprimir;

    public interface IAnuidadeApplication : IBaseApplication<Titulo>
    {
        ImpressaoAnuidadeViewModel ObterAnuidadeParaImpressao(int tituloID);
        ImpressaoAnuidadeViewModel GerarBoletoPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);
        List<int> ObterExerciciosEmAbertoParaGerarCobrancaAnuidade(ETipoPessoa tipoPessoa);
        AtualizarAnuidadeBaixadaAutomaticaPorRetornoBancarioViewModel ConfigurarViewModelAtualizarAnuidadeBaixadaAutomaticaPorRetornoBancario();
        VisualizarAnuidadeViewModel ConfigurarViewModelVisualizar(VisualizarAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado);
        void AtualizarDividaExercicio(int pessoaID, int ano, UsuarioLogado usuarioLogado);
    }
}