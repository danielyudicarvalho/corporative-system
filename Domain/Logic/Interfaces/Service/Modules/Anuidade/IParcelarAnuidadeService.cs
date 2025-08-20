namespace Domain.Logic.Interfaces.Service.Modules.Anuidade
{
    using Architecture;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Financeiro;

    public interface IParcelarAnuidadeService : IBaseService<Titulo>
    {
        Titulo SalvarParcelamento(ParcelaAnuidadePoco parcelaAnuidade, UsuarioLogado usuarioLogado);
        ParcelaAnuidadePoco ValidarTituloParaParcelamentoDeAnuidadeEMontarParcelas(int tituloID, UsuarioLogado usuarioLogado);
        Titulo Gerar2ViaPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);
        Titulo GerarBoletoResidual(int tituloID, UsuarioLogado usuarioLogado);
        Titulo Gerar2ViaAnuidadeProporcional(int tituloID, UsuarioLogado usuarioLogado);
    }
}