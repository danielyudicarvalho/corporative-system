namespace Application.Interfaces.Modules.Anuidade.Cobranca
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Anuidade.Cobranca.Gerar;
    using ViewModel.Anuidade.Cobranca.Gerar.Individual;

    public interface IPesquisaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication : IBasePaginacaoApplication<GerarCobrancaAnuidadeViewModel>
    {
        GerarCobrancaIndividualAnuidadeViewModel ConsultarIndividual(GerarCobrancaIndividualAnuidadeViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}