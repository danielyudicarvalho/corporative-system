namespace Data.Logic.Modules.Diaria
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class DiariaSolicitacaoRepository : BaseRepositorio<DiariaSolicitacao, ECreaContext>, IDiariaSolicitacaoRepository
    {
        public DiariaSolicitacao ObterPorGuid(Guid id)
        {
            try
            {
                return Obter(x => x.Id == id);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        public List<DiariaSolicitacao> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.DiariaSolicitacao.SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<DiariaSolicitacao>();
            }
        }

        public DiariaSolicitacao ObterPorProtocolo(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara().SoNumeros();
            return ObterUltimo(x => x.ProtocoloID.HasValue && x.Protocolo.NumeroProtocolo.Equals(numeroProtocolo));
        }

        public IQueryable<DiariaSolicitacao> ObterComSituacaoAguardandoAutorizacaoOuBloqueada()
        {
            var situacoes = new[]
                {
                    ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO,
                    ESituacaoDiariaSolicitacao.BLOQUEADA
                };

            return ObterSomente(x => situacoes.Contains(x.SituacaoValorID));
        }

        public IQueryable<DiariaSolicitacao> ObterComSituacaoGerarProcesso()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoDiariaSolicitacao.GERAR_PROCESSO && !x.ProcessoAdministrativoID.HasValue);
        }

        public IQueryable<DiariaSolicitacao> ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()
        {
            return ObterSomente(x => new[] { ESituacaoDiariaSolicitacao.AGUARDANDO_ASSINATURA, ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA }.Contains(x.SituacaoValorID)
                && x.Anexos.Any(a => a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO && a.UsuarioDeveAssinarID.HasValue)
                && x.Anexos.Where(a => a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO && a.UsuarioDeveAssinarID.HasValue).All(t => t.ProcessoAdmDocumento.Assinaturas.Where(ass => ass.SituacaoValorID == ESituacao.ATIVO).All(ass => ass.DataAssinatura.HasValue)));
        }

        public IQueryable<DiariaSolicitacao> ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()
        {
            return ObterSomente(x => new[]
            {
                ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,                
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES,
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA
            }.Contains(x.SituacaoValorID)
            && !x.Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.ATIVO && b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
        }

        public bool BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(int pessoaFisicaID)
        {
            return Existe(x => x.SituacaoValorID != ESituacaoDiariaSolicitacao.CANCELADA && x.PessoaFisicaID == pessoaFisicaID && x.Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.ATIVO));
        }

        public IQueryable<DiariaSolicitacao> ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()
        {
            return ObterSomente(x => x.Reembolsos.Any(r => new[] { ESituacaoDiariaReembolso.AUTORIZADO, ESituacaoDiariaReembolso.FINALIZADO }.Contains(r.SituacaoValorID) && !x.ProcessoAdministrativo.Documentos.Any(d => d.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO && d.SumarioAnexoID == r.SumarioAnexoID)));
        }
    }
}