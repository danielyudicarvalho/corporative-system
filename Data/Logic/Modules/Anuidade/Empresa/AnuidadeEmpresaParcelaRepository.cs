namespace Data.Logic.Modules.Anuidade.Empresa
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using System.Collections.Generic;
    using System.Linq;

    public class AnuidadeEmpresaParcelaRepository : BaseRepositorio<AnuidadeEmpresaParcela, ECreaContext>, IAnuidadeEmpresaParcelaRepository
    {
        public IEnumerable<AnuidadeEmpresaParcela> ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas()
        {
            return ObterSomente(x => (!x.DataPagamento.HasValue || x.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL)
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && x.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO).Take(500).OrderBy(app => app.NumeroParcela);
        }

        public IQueryable<AnuidadeEmpresaParcela> ObterParcelasCujoBoletoTenhaSidoSubstituidoOuCancelado()
        {
            return ObterSomente(x => new[] { ESituacaoBoleto.SUBSTITUÍDO, ESituacaoBoleto.CANCELADO }.Contains(x.Boleto.SituacaoValorID)
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !x.DataPagamento.HasValue
                && x.ValorPago == 0);
        }
    }
}