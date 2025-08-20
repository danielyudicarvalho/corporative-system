namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Entities.Financeiro;
    using Architecture;
    using ConstantTypes.Financeiro;
    using System.Collections.Generic;
    using System.Linq;

    public interface ITituloFinanceiroRepository : IBaseRepositorio<Titulo>
    {
        Titulo ObterUltimoTituloAtivoPorCriterioCobranca(int criterioCobrancaID, int pessoaID);
        Titulo ObterPorNossoNumeroDeBoleto(string nossoNumero);
        Titulo ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(int pessoaID, int ano, IList<ETipoCriterioCobranca> tiposCriterioCobranca);
        IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null);
        bool InserirEmLote(IList<Titulo> titulos);
    }
}