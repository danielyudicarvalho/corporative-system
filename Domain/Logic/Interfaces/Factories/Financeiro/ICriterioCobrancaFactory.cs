namespace Domain.Logic.Interfaces.Factories.Financeiro
{
    using Entities.Financeiro;

    public interface ICriterioCobrancaFactory
    {
        CriterioCobranca CriterioCobrancaSuperior(int anoReferencia, decimal valor);
        CriterioCobranca CriterioCobrancaTecnico(int anoReferencia, decimal valor);
        CriterioCobranca CriterioCobrancaEmpresa(int anoReferencia, decimal faixa1, decimal faixa2, decimal faixa3, decimal faixa4, decimal faixa5, decimal faixa6, decimal faixa7);
        CriterioCobranca CriterioCobrancaRenegociacaoEmpresa(int anoReferencia, decimal faixa1, decimal faixa2, decimal faixa3, decimal faixa4, decimal faixa5, decimal faixa6, decimal faixa7);
    }
}