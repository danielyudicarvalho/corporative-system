using System.Linq;
using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Processo.Administrativo;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;

namespace Data.Logic.Modules.Processo.Administrativo
{
    public class ProcessoAdmControleAssinaturaRepository : BaseRepositorio<ProcessoAdmControleAssinatura,ECreaContext>, IProcessoAdmControleAssinaturaRepository
    {
        public IQueryable<ProcessoAdmControleAssinatura> ObterTodasSolicitacoesPendentesDeAssinaturaPorUsuarioID(int usuarioID)
        {
            return ObterSomente(x =>
                                    x.UsuarioDeveAssinarID == usuarioID 
                                    && x.SituacaoValorID == ESituacao.ATIVO 
                                    && x.DataAssinatura == null
                                    && (x.Documento.UsuarioAssinadorID == null || x.Documento.UsuarioAssinadorID == usuarioID)
                                    && x.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                                    && x.Documento.Processo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO);
        }

        public ProcessoAdmControleAssinatura ObterSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID)
        {
            return Obter(x =>
                x.UsuarioDeveAssinarID == usuarioID
                && x.SituacaoValorID == ESituacao.ATIVO
                && x.DataAssinatura == null
                && x.Documento.UsuarioAssinadorID == usuarioID
                && x.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                && x.Documento.Processo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO);
        }

        public bool ExisteSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID)
        {
            return Existe(x =>
                x.UsuarioDeveAssinarID == usuarioID
                && x.SituacaoValorID == ESituacao.ATIVO
                && x.DataAssinatura == null
                && x.Documento.UsuarioAssinadorID == usuarioID
                && x.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                && x.Documento.Processo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO);
        }
    }
    
}
