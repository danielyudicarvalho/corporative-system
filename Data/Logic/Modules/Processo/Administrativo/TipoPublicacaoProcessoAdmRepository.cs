using Domain.Logic.Entities.Processo.Administrativo.TipoPublicacao;

namespace Data.Logic.Modules.Processo.Administrativo
{
    using Architecture;
    using Context;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;

    public class TipoPublicacaoProcessoAdmRepository : BaseRepositorio<TipoPublicacaoProcessoAdm, ECreaContext>, ITipoPublicacaoProcessoAdmRepository
    {
        public IQueryable<TipoPublicacaoProcessoAdm> ObterAtivas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO);
        }

        public IQueryable<TipoPublicacaoProcessoAdm> ObterAtivasQuePossuaVinculoComProcessoAtivo()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && 
                            x.TipoPublicacoes.Any(p=>p.SituacaoValorID == ESituacaoProcessoAdmTipoPublicacao.ATIVO
                                                        && p.ProcessoAdministrativo.NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Externo 
                                                        && p.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO));
        }
    }
}