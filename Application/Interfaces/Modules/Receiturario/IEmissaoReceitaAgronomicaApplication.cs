namespace Application.Interfaces.Modules.Receiturario
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using ViewModel.Receituario;
    using ViewModel.Receituario.Visualizar;
    public interface IEmissaoReceitaAgronomicaApplication : IBaseApplication<ReceitaAgronomica>
    {
        ProdutorReceitaAgronomicaViewModel ObterPorIePropriedadeEProfissionalID(string ie, int profissionalID);
        ProdutorReceitaAgronomicaViewModel ObterPorCpfCnpJProdutorEProfissionalID(string cpfCnpj, int profissionalID);
        ProdutorReceitaAgronomicaViewModel ObterReceitaProdutorPendente(int id, UsuarioLogado usuarioLogado);
        ProdutorReceitaAgronomicaViewModel ProdutorPasso1(ProdutorReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado);
        RecomendacaoReceitaAgronomicaViewModel ObterParaInformaRecomendacaoTecnica(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
        RecomendacaoTecnicaViewModel AdicionarRecomendacaoTecnica(RecomendacaoTecnicaViewModel viewModel, UsuarioLogado usuarioLogado);
        RecomendacaoReceitaAgronomicaViewModel RemoverRecomendacaoTecnica(int receitaAgronomicaID, int recomendacaoTecnicaID, UsuarioLogado usuarioLogado);
        RecomendacaoReceitaAgronomicaViewModel Passo2RecomendacaoTecnica(RecomendacaoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarReceitaAgronomicaViewModel Finalizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
        VisualizarReceitaAgronomicaViewModel Excluir(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
    }
}