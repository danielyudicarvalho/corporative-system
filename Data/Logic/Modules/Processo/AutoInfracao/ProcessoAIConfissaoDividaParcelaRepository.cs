namespace Data.Logic.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;

    public class ProcessoAIConfissaoDividaParcelaRepository : BaseRepositorio<ProcessoAIConfissaoDividaParcela, ECreaContext>, IProcessoAIConfissaoDividaParcelaRepository
    {
        public bool ExisteParcelaAtivaComNossoNumero(string nossoNumero)
        {
            return Existe(x => x.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO && x.NossoNumero == nossoNumero);
        }
    }
}