using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;

namespace Repository.Logic.Modules.Financeiro
{
    using Architecture;
    using Data.Logic.Context;
    using IFinanceiro;

    public class SolicitacaoBaixaAnuidadeAnoRepository : RepositorioGenerico<SolicitacaoBaixaAnuidadeAno, ECreaContext>, ISolicitacaoBaixaAnuidadeAnoRepository
    {
    }
}