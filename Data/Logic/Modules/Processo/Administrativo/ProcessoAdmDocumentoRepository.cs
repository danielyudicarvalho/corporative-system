using Commons.Util;

namespace Data.Logic.Modules.Processo.Administrativo
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using System;
    using System.Linq;

    public class ProcessoAdmDocumentoRepository : BaseRepositorio<ProcessoAdmDocumento, ECreaContext>, IProcessoAdmDocumentoRepository
    {
        public IQueryable<ProcessoAdmDocumento> ObterDocumentosParaDesbloquearAssinatura(int usuarioID)
        {
            var data = DateTime.Now.AddMinutes(-30);

            return ObterSomente(x => x.DataOperacaoAssinatura.HasValue && x.DataOperacaoAssinatura < data
                && x.Assinaturas.Any(a => a.UsuarioDeveAssinarID == usuarioID && a.SituacaoValorID == ESituacao.ATIVO));
        }

        public bool ProcessoAdmDocumentoPossuiAssinaturasValidasOuCienciasValidas(int processoAdmDocumentoID)
        {
            return Existe(x => x.ProcessoAdmDocumentoID == processoAdmDocumentoID
                && x.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                && (x.Ciencias.Any(c => c.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO && c.DataVisto.HasValue) || x.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO && a.DataAssinatura.HasValue)));
        }

        public ProcessoAdmDocumento ObterDocumentoPorCodigoVerificador(string codigoVerificador)
        {
            return ObterUltimo(x => x.CodigoVerificador == codigoVerificador);
        }

        public ProcessoAdmDocumento ObterPorIDeCodigoVerificador(int processoAdmDocumentoID, string codigoVerificador)
        {
            return ObterUltimo(x => x.ProcessoAdmDocumentoID == processoAdmDocumentoID && x.CodigoVerificador == codigoVerificador);
        }

        public bool ProcessoAdmDocumentoEhTexto(int processoAdmDocumentoID)
        {
            return Existe(x => x.ProcessoAdmDocumentoID == processoAdmDocumentoID && x.Texto != null);
        }

        public IQueryable<ProcessoAdmDocumento> ObterPorIDDocOuTitulo(string idOuTitulo)
        {
            var id = !string.IsNullOrEmpty(idOuTitulo.SoNumeros()) ? Convert.ToInt32(idOuTitulo.SoNumeros()) : 0;

            return ObterSomente(x =>  x.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                                      && (id == 0 || x.ProcessoAdmDocumentoID == id || x.ProcessoAdmDocumentoOrigemID == id) || x.Titulo.Contains(idOuTitulo));
        }
    }
}
