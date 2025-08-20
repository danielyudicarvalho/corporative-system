namespace Data.Logic.Modules.Financeiro
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using static System.DateTime;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes;
    public class TipoCriterioCobrancaRepository : BaseRepositorio<TipoCriterioCobranca, ECreaContext>, ITipoCriterioCobrancaRepository
    {
        public IEnumerable<TipoCriterioCobranca> ObterTiposCriterioCobrancaQuerPermitemGeracaoDeBoletoManual(bool? permiteBoletoManual)
        {
            return ObterSomente(x => x.CriteriosCobranca.Any(c => c.AnoReferencia == Today.Year && (!permiteBoletoManual.HasValue || c.PermiteBoletoManual == permiteBoletoManual)));
        }
        public IEnumerable<TipoCriterioCobranca> ObterTiposCriteriosPorTipoPessoa(ETipoPessoa tipoPessoa)
        {
            return ObterSomente(x => x.TipoPessoaValorID == tipoPessoa 
                                                && x.CriteriosCobranca.Any(c => c.SituacaoValorID == ESituacao.ATIVO 
                                                    && c.AnoReferencia == Today.Year
                                                    &&(c.ValorMutavel == true || c.Valor > 0 || c.Faixas.Any())));
        }
    }
}