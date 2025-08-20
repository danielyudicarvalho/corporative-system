namespace Data.Logic.Modules.Processo.Administrativo
{
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;

    public class ProcessoAdmDocumentoCienciaRepository : BaseRepositorio<ProcessoAdmDocumentoCiencia, ECreaContext>, IProcessoAdmDocumentoCienciaRepository
    {
        public IQueryable<ProcessoAdmDocumentoCiencia> ObterDocumentosPendentesDeVisto(int usuarioID, List<int> areas)
        {
            return ObterSomente(x => x.ProcessoAdmDocumento.Processo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && x.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                && x.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO
                && !x.DataVisto.HasValue
                && !x.DataVisto.HasValue
                && (x.UsuarioNotificadoID == usuarioID || areas.Any(areaID => areaID == x.AreaNotificadaID
                    && (x.ProcessoAdmDocumento.Processo.NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito || x.ProcessoAdmDocumento.Processo.NivelAcessos.Any(na => na.SituacaoValorID == ESituacao.ATIVO && na.UsuarioID == usuarioID)))));
        }
    }
}