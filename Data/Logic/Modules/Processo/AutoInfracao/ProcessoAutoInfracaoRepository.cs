namespace Data.Logic.Modules.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Processo;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessoAutoInfracaoRepository : BaseRepositorio<ProcessoAutoInfracao, ECreaContext>, IProcessoAutoInfracaoRepository
    {
        public bool ExisteProcessoAdministrativoVinculado(int processoAdministrativoID)
        {
            return Existe(x => x.ProcessoAdministrativoID == processoAdministrativoID);
        }

        public ProcessoAutoInfracao ObterPorNumeroProtocolo(string numeroProtocolo)
        {
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            var soNumeros = numeroProtocolo.SoNumeros();

            return ObterUltimo(x => (!x.ProcessoAdministrativo.ProtocoloID.HasValue ? x.ProcessoAdministrativo.NumeroProtocolo == numeroProtocolo : x.ProcessoAdministrativo.NumeroProtocolo == soNumeros));
        }

        public ProcessoAutoInfracao ObterPorNumeroProtocoloCpfCnpjAutuado(string numeroProtocolo, string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();
            numeroProtocolo = numeroProtocolo.RemoveMascara();
            var soNumeros = numeroProtocolo.SoNumeros();

            return ObterUltimo(x => (!x.ProcessoAdministrativo.ProtocoloID.HasValue ? x.ProcessoAdministrativo.NumeroProtocolo == numeroProtocolo : x.ProcessoAdministrativo.NumeroProtocolo == soNumeros)
                && x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj == cpfCnpj));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA
                && x.ProcessoAIJulgamentoValido.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO
                && x.ProcessoAIJulgamentoValido.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                && x.ProcessoAIJulgamentoValido.ProcessoAdmDocumento.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO)
                && x.ProcessoAIJulgamentoValido.ProcessoAdmDocumento.Assinaturas.Where(a => a.SituacaoValorID == ESituacao.ATIVO).All(ai => ai.DataAssinatura.HasValue));
        }


        public IQueryable<ProcessoAutoInfracao> ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO
                && x.ProcessoAIJulgamentoValido.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO
                && x.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO)
                && x.ProcessoAIJulgamentoValido.InstrucaoTecnica.Documento.Assinaturas.Where(a => a.SituacaoValorID == ESituacao.ATIVO).All(ai => ai.DataAssinatura.HasValue));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosComParcelasEmAbertoQueForamPagas()
        {
            return ObterSomente(x => x.ConfissoesDeDivida.Any(t => t.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
                && t.Parcelas.Any(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
                && !p.DataPagamento.HasValue
                && p.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO)));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosComConfissaoDividaQueForamAssinadas()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA
                && x.ConfissoesDeDivida.Any(t => t.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
                && t.ProcessoAdmDocumento.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO)
                && t.ProcessoAdmDocumento.Assinaturas.Where(a => a.SituacaoValorID == ESituacao.ATIVO).All(a => a.DataAssinatura.HasValue)));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosComSituacaoEmPagamentoQueForamQuitados()
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoProcessoAutoInfracao.EM_PAGAMENTO
                && x.ConfissoesDeDivida.Any(c => c.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO && c.Parcelas.Any(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO))
                && x.ConfissoesDeDivida.Where(c => c.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO).Any(c => c.Parcelas.Where(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO).All(p => p.DataPagamento.HasValue)));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosQueForamQuitadosSemConfissaoDeDividaENaoEstejamComSituacaoMultaQuitada()
        {
            return ObterSomente(x => x.SituacaoValorID != ESituacaoProcessoAutoInfracao.MULTA_QUITADA
                && x.ProcessoAIJulgamentoValidoID.HasValue
                && x.ProcessoAIJulgamentoValido.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO
                && x.ProcessoAIJulgamentoValido.TituloID.HasValue
                && x.ProcessoAIJulgamentoValido.Titulo.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.Boleto != null)
                && x.ProcessoAIJulgamentoValido.Titulo.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO).All(b => b.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosCujaAsParcelasDaConfissaoEstaoComBoletosSubstituidos()
        {
            return ObterSomente(x => x.ConfissoesDeDivida.Any(c => c.Parcelas.Any(p => p.Boleto.SituacaoValorID == ESituacaoBoleto.SUBSTITUÍDO)));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosCujaAsParcelasDaConfissaoNaoEstaoComBoletoPreenchidosMasJaForamGerados()
        {
            return ObterSomente(x => x.ConfissoesDeDivida.Any(c => c.Parcelas.Any(p => p.BoletoID == null && p.Guias.Any(t => t.BoletoID.HasValue))));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(string cpfCnpj)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();

            return ObterSomente(x => x.SituacaoValorID == ESituacaoProcessoAutoInfracao.EM_PAGAMENTO
                && x.ProcessoAdministrativo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && i.CpfCnpj == cpfCnpj)
                && x.ConfissoesDeDivida.Any(c => c.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO
                    && c.ProcessoAIJulgamento.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO
                    && c.Parcelas.Any(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO)));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosCujoOficioDoJulgamentoFoiAssinadoENaoPossuiVinculoDePostagem()
        {
            var situacoes = new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO, ESituacaoProcessoAutoInfracao.ARQUIVADO, ESituacaoProcessoAutoInfracao.NULIDADE };

            return ObterSomente(p => situacoes.Contains(p.SituacaoValorID)
                && p.Julgamentos.Any(x => x.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO
                    && x.ProcessoAdmDocumentoID.HasValue
                    && !x.ProcessoAdmPostagemID.HasValue
                    && x.Oficios.Any(o => o.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                        && o.ProcessoAdmDocumento.Assinaturas.Any(a => a.SituacaoValorID == ESituacao.ATIVO)
                        && o.ProcessoAdmDocumento.Assinaturas.Where(a => a.SituacaoValorID == ESituacao.ATIVO).All(t => t.DataAssinatura.HasValue))));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosParaDistribuicaoEmLote(int instanciaJulgadoraID, ENivelInstanciaProcesso nivelInstancia, ESituacaoProcessoAutoInfracao situacaoProcessoAI, EBoleano processosComInstrucao, ETipoProcessoAutoInfracao? tipoProcessoProcessoAIValorID = null, int? conselheiroPessoaID = null)
        {
            return ObterSomente(x => x.SituacaoValorID == situacaoProcessoAI && x.ProcessoAIJulgamentoValido.NivelInstanciaValorID == nivelInstancia
                && x.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadoraID == instanciaJulgadoraID
                && !x.UsuarioBloqueioDistribuicaoID.HasValue
                && (processosComInstrucao == EBoleano.NÃO || x.ProcessoAIJulgamentoValido.InstrucaoTecnica.ProcessoAdmDocumentoID.HasValue)
                && (!tipoProcessoProcessoAIValorID.HasValue || tipoProcessoProcessoAIValorID == 0 || x.ProcessoAIJulgamentoValido.ProcessoAutoInfracao.TipoProcessoValorID == tipoProcessoProcessoAIValorID)
                && (!conselheiroPessoaID.HasValue || x.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.RelatorPessoaID == conselheiroPessoaID));
        }


        public IQueryable<ProcessoAutoInfracao> ObterProcessosParaInstrucaoTecnicaEmLote(int instanciaJulgadoraID, ENivelInstanciaProcesso nivelInstancia, ESituacaoProcessoAutoInfracao situacaoProcessoAI, ETipoProcessoAutoInfracao? tipoProcessoProcessoAIValorID = null, int? analistaTecnicoPessoaID = null)
        {
            return ObterSomente(x => x.SituacaoValorID == situacaoProcessoAI && x.ProcessoAIJulgamentoValido.NivelInstanciaValorID == nivelInstancia
                && x.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadoraID == instanciaJulgadoraID
                && !x.UsuarioBloqueioDistribuicaoID.HasValue
                && (x.SituacaoValorID != ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO || x.ProcessoAIJulgamentoValido.InstrucaoTecnica.ProcessoAdmDocumentoID == null)
                && (!tipoProcessoProcessoAIValorID.HasValue || tipoProcessoProcessoAIValorID == 0 || x.ProcessoAIJulgamentoValido.ProcessoAutoInfracao.TipoProcessoValorID == tipoProcessoProcessoAIValorID)
                && (!analistaTecnicoPessoaID.HasValue || x.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID == analistaTecnicoPessoaID));
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosAguardandoDecisaoPorAreaID(int areaID)
        {
            return ObterSomente(x =>
                x.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO &&
                x.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.AreaID == areaID && x.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO);

            //&& !x.ProcessoAIJulgamentoValido.ItensDePauta.Any(i => i.SituacaoValorID == ESituacaoReuniaoPautaItem.ATIVO && i.Pauta.SituacaoValorID == ESituacaoReuniaoPauta.ATIVO));
        }

        public List<ProcessoAutoInfracao> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.ProcessoAutoInfracao.SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<ProcessoAutoInfracao>();
            }
        }

        public List<ProcessoMotivo> ObterTodosOsMotivosPorSituacaoNulidade(int? processoInstanciaID)
        {
            var motivos = new List<ProcessoMotivo>();

            foreach (var processoAutoInfracao in ObterSomente(x => x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.DataDecisaoInstancia.HasValue && j.SituacaoPenalidadeValorID == ESituacaoPenalidade.Nulidade && j.ProcessoMotivoID.HasValue && (!processoInstanciaID.HasValue || j.ProcessoAIInstanciaJulgadoraID == processoInstanciaID))))
            {
                foreach (var julgamento in processoAutoInfracao.Julgamentos.Where(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.DataDecisaoInstancia.HasValue && j.SituacaoPenalidadeValorID == ESituacaoPenalidade.Nulidade && j.ProcessoMotivoID.HasValue))
                {
                    if (motivos.Any(x => x.ProcessoMotivoID == julgamento.ProcessoMotivoID)) continue;

                    motivos.Add(julgamento.ProcessoMotivo);
                }
            }

            return motivos;
        }

        public List<Pessoa> ObterAnalistaRelatoresDiligenciaImpedimentoEmProcessoAutoInfracao(ESituacaoProcessoAutoInfracao situacao)
        {
            return ObterSomente(x => x.SituacaoValorID == situacao && x.AnalistaRelatorDiligenciaImpedimentoPessoaID.HasValue)
                .ToList().GroupBy(x => x.AnalistaRelatorDiligenciaImpedimentoPessoaID)
                .Select(x => new Pessoa
                {
                    PessoaID = x.First().AnalistaRelatorDiligenciaImpedimentoPessoaID ?? 0,
                    CpfCnpj = x.First().AnalistaRelatorDiligenciaImpedimento.CpfCnpj,
                    Nome = x.First().AnalistaRelatorDiligenciaImpedimento.Nome
                }).Distinct().OrderBy(x => x.Nome).ToList();
        }

        public IQueryable<ProcessoAutoInfracao> ObterProcessosParaAtualizarDataPrevisaoTermoInicial()
        {
           return ObterSomente(p => p.ProcessoAdministrativo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                           && new[] { ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO, ESituacaoProcessoAutoInfracao.JULGADO }.Contains(p.SituacaoValorID)
                           && (p.ProcessoAIJulgamentoValido.DataPrevisaoTermoInicial == null || p.ProcessoAIJulgamentoValido.DataPrevisaoTermoInicial <= DateTime.Today)
                           && (p.ProcessoAIJulgamentoValido.Postagem.SituacaoPostagemValorID == ESituacaoPostagem.RECEBIDO_AR
                               && p.ProcessoAIJulgamentoValido.Postagem.UltimoControlePostagem.DataRecebimento.HasValue
                               && !p.ProcessoAIJulgamentoValido.Postagem.UltimoControlePostagem.DataDevolucao.HasValue
                               || p.ProcessoAIJulgamentoValido.Postagem.SituacaoPostagemValorID == ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL
                               && p.ProcessoAIJulgamentoValido.Postagem.DataPublicacao.HasValue));
        }
    }
}