namespace Data.Logic.Modules.Cadastro.Arquivo.Documento
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using System.Linq;

    public class DocumentoRepository : BaseRepositorio<Documento, ECreaContext>, IDocumentoRepository
    {
        public Documento ObterPendente(int documentoID)
        {
            return Obter(x => x.SituacaoValorID == ESituacaoDocumento.PENDENTE && x.DocumentoID == documentoID);
        }

        public IQueryable<Documento> ObterAtivosPorServicoID(int servicoID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDocumento.ATIVO && x.Servicos.Any(t => t.ServicoID == servicoID));
        }

        public IQueryable<Documento> ObterAtivosQueNaoSaoAutomaticosPorServicoID(int servicoID)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDocumento.ATIVO && !x.EhAutomatico && x.Servicos.Any(t => t.ServicoID == servicoID));
        }

        public Documento ObterAtivoAutomaticoPorServicoIDTipoDocumento(int servicoID, ETipoDocumentoAutomatico tipoDocumentoAutomatico)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoDocumento.ATIVO && x.TipoDocumentoAutomaticoValorID == tipoDocumentoAutomatico && x.Servicos.Any(t => t.ServicoID == servicoID));
        }

        public Documento ObterAtivoAutomaticoPorTipoDocumento(ETipoDocumentoAutomatico tipoDocumentoAutomatico)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoDocumento.ATIVO && x.TipoDocumentoAutomaticoValorID == tipoDocumentoAutomatico);
        }

        public IQueryable<Documento> ObterAtivosPorDescricao(string descricao)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDocumento.ATIVO && x.Descricao.Contains(descricao));
        }
    }
}