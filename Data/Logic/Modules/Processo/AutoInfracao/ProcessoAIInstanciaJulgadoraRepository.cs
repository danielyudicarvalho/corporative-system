namespace Data.Logic.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using System.Linq;

    public class ProcessoAIInstanciaJulgadoraRepository : BaseRepositorio<ProcessoAIInstanciaJulgadora, ECreaContext>, IProcessoAIInstanciaJulgadoraRepository
    {
        public IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO).OrderBy(x => x.Descricao);
        }

        public IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasExcetoCONFEA()
        {
            return ObterTodasAtivas().Where(x => x.TipoInstanciaJulgadoraValorID != ETipoInstanciaJulgadora.Plenário_do_CONFEA).OrderBy(x => x.Descricao);
        }

        public IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasPorTipoInstanciaJulgadora(ETipoInstanciaJulgadora tipoInstanciaJulgadora)
        {
            return ObterTodasAtivas().Where(x => x.TipoInstanciaJulgadoraValorID == tipoInstanciaJulgadora);
        }

        public IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasPorNivel(ENivelInstanciaProcesso nivelInstancia)
        {
            return ObterTodasAtivas().Where(x => x.Niveis.Any(t => t.ValorID == (int)nivelInstancia)).OrderBy(x => x.Descricao);
        }

        public IQueryable<ProcessoAIInstanciaJulgadora> ObterTodasAtivasPorNivelQueUsuarioEstaLotadoNaArea(ENivelInstanciaProcesso nivelInstancia, int pessoaID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && x.Area.PessoasAreas.Any(a => a.PessoaID == pessoaID && a.DataFinal == null) && x.Niveis.Any(t => t.ValorID == (int)nivelInstancia)).OrderBy(x => x.Descricao);
        }
    }
}