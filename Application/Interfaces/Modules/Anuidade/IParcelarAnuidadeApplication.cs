namespace Application.Interfaces.Modules.Anuidade
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using ViewModel.Anuidade;
    using ViewModel.Anuidade.Imprimir;
    public interface IParcelarAnuidadeApplication : IBaseApplication<Titulo>
    {
        void SalvarParcelamento(ParcelarAnuidadeViewModel parcelarAnuidadeViewModel, UsuarioLogado usuarioLogado);
        ParcelarAnuidadeViewModel ValidarTituloParaParcelamentoDeAnuidadeEMontarParcelas(int tituloID, UsuarioLogado usuarioLogado);
        ImpressaoAnuidadeViewModel Gerar2ViaPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);
        ImpressaoAnuidadeViewModel GerarBoletoResidual(int tituloID, UsuarioLogado usuarioLogado);
        void Gerar2ViaAnuidadeProporcional(int tituloID, UsuarioLogado usuarioLogado);
    }
}