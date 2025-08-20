namespace Domain.Logic.Interfaces.Service.Modules.Anuidade
{
    using Architecture;
    using Entities.Anuidade.Poco;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Financeiro;
    using System;

    public interface IParcelarAnuidadeServiceTest : IBaseService<Titulo>
    {
        Titulo SalvarParcelamento(ParcelaAnuidadePoco parcelaAnuidade, Pessoa pessoa, DateTime dataInicioOperacao, UsuarioLogado usuarioLogado);
        Titulo Gerar2ViaPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);        
        Titulo GerarBoletoResidual(int tituloID, UsuarioLogado usuarioLogado);
        Titulo Gerar2ViaAnuidadeProporcional(int tituloID, UsuarioLogado usuarioLogado);
    }
}