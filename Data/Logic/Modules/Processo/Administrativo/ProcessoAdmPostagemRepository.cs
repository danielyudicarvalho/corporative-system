using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Processo.Administrativo.Postagem;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;

namespace Data.Logic.Modules.Processo.Administrativo
{
    public class ProcessoAdmPostagemRepository : BaseRepositorio<ProcessoAdmPostagem,ECreaContext>, IProcessoAdmPostagemRepository
    {
        public IQueryable<ProcessoAdmPostagem> ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(int areaID, int? usuarioCadastroID = null)
        {
            return ObterSomente(x =>
                                                                        x.SituacaoValorID == ESituacaoProcessoAdmPostagem.ATIVO 
                                                                        && x.SituacaoPostagemValorID == ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR
                                                                        && x.AreaCadastroID == areaID 
                                                                        && x.ProcessoAdministrativo.Documentos.Any(d=>d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO)
                                                                        && (usuarioCadastroID == null || x.ProcessoAdmDocumento.UsuarioCadastroID == usuarioCadastroID)
                                                                        && x.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO 
                                                                        && x.ProcessoAdministrativo.AreaAtualID == areaID);
        }
    }
}
