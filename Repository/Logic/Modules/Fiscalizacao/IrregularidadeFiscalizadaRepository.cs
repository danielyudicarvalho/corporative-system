namespace Repository.Logic.Modules.Fiscalizacao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using IFiscalizacao;
    using System.Linq;

    public class IrregularidadeFiscalizadaRepository : RepositorioGenerico<IrregularidadeFiscalizada, FiscalizacaoContext>, IIrregularidadeFiscalizadaRepository
    {
        public IQueryable<IrregularidadeFiscalizada> ObterTodasAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoIrregularidadeFiscalizada.ATIVO);
        }

        public IQueryable<IrregularidadeFiscalizada> ObterAtivasPorTipoPessoa(ETipoPessoa tipoPessoaValorID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoIrregularidadeFiscalizada.ATIVO && (!x.TipoPessoaValorID.HasValue || x.TipoPessoaValorID == tipoPessoaValorID));
        }
    }
}