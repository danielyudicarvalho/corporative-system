namespace Data.Logic.Modules.Fiscalizacao.Auto
{
    using System;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
    public class AutoInfracaoRepository : BaseRepositorio<AutoInfracao, ECreaContext>, IAutoInfracaoRepository
    {
        public AutoInfracao ObterPorNumero(Guid numero)
        {
            return Obter(x => x.Numero == numero);
        }

        public AutoInfracao ObterAutoPorTituloFinanceiro(int tituloID)
        {
            return Obter(x => x.TituloID == tituloID);
        }

        public IQueryable<AutoInfracao> ObterParaGerarProcesso()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAutoInfracao.GERAR_PROCESSO);
        }

        public IQueryable<AutoInfracao> ObterAutosAguardandoAssinaturaPorFiscalID(int fiscalPessoaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA && x.FiscalPessoaID == fiscalPessoaID);
        }
    }
}