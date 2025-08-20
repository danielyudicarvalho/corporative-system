namespace Domain.Logic.Interfaces.Service.Modules.Financeiro
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Entities.Financeiro;
    using System;
    using System.Linq;

    public interface ITituloFinanceiroService : IBaseService<Titulo>
    {
        Titulo ObterPorID(int tituloID);
        IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null);
        Titulo MontarTituloManual(int pessoaID,int tipoCriterioCobrancaID, int quantidaParcela, DateTime dataVencimento, decimal? valor, int? faixaCriterioCobranID, string mensagem, UsuarioLogado usuarioLogado);
        Titulo Inserir(int pessoaID, int tipoCriterioCobrancaID, int quantidaParcela, DateTime dataVencimento, decimal? valor, int? faixaCriterioCobranID, string mensagem, UsuarioLogado usuarioLogado);
    }
}