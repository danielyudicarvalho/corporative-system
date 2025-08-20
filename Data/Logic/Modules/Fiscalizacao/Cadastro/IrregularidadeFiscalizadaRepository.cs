namespace Data.Logic.Modules.Fiscalizacao.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
    using System.Linq;

    public class IrregularidadeFiscalizadaRepository : BaseRepositorio<IrregularidadeFiscalizada, ECreaContext>, IIrregularidadeFiscalizadaRepository
    {
        public IQueryable<IrregularidadeFiscalizada> ObterTodasAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoIrregularidadeFiscalizada.ATIVO);
        }

        public IQueryable<IrregularidadeFiscalizada> ObterAtivasPorTipoPessoa(ETipoPessoa tipoPessoaValorID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoIrregularidadeFiscalizada.ATIVO && (!x.TipoPessoaValorID.HasValue || x.TipoPessoaValorID == tipoPessoaValorID));
        }

        public IQueryable<IrregularidadeFiscalizada> ObterAtivasECanceladasPorTipoPessoa(ETipoPessoa tipoPessoaValorID)
        {
            return ObterSomente(x => !x.TipoPessoaValorID.HasValue || x.TipoPessoaValorID == tipoPessoaValorID);
        }
    }
}