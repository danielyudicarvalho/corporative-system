namespace Domain.Logic.Interfaces.Repository.Modules.Financeiro
{
    using Entities.Financeiro;
    using Architecture;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Cadastro;

    public interface ITipoCriterioCobrancaRepository : IBaseRepositorio<TipoCriterioCobranca>
    {
        IEnumerable<TipoCriterioCobranca> ObterTiposCriterioCobrancaQuerPermitemGeracaoDeBoletoManual(bool? permiteBoletoManual);
        IEnumerable<TipoCriterioCobranca> ObterTiposCriteriosPorTipoPessoa(ETipoPessoa tipoPessoa);
    }
}