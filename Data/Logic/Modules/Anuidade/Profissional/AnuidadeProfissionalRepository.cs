namespace Data.Logic.Modules.Anuidade.Profissional
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Text;
    using static System.DateTime;
    public class AnuidadeProfissionalRepository : BaseRepositorio<AnuidadeProfissional, ECreaContext>, IAnuidadeProfissionalRepository
    {
        public IEnumerable<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaComLimiteDeRegistros(int totalDeRegistros)
        {
            return ObterAnuidadesNaoEnviadasAoConfea().OrderByDescending(ap => ap.AnuidadeProfissionalID).Take(totalDeRegistros);
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesEnviadasAoConfeaQueEstejamEmAbertoComPagamentoIniciadoComLimiteDeRegistros(int totalDeRegistros)
        {
            return ObterAnuidadesEnviadasAoConfeaQueEstejamEmAbertoComPagamentoIniciado().OrderByDescending(ap => ap.AnuidadeProfissionalID).Take(totalDeRegistros);
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfeaPorProfissional(int profissionalSistemaID)
        {
            return ObterAnuidadesNaoEnviadasAoConfea(profissionalSistemaID);
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesEnviadasAoConfeaQueEstejamEmAbertoComPagamentoIniciadoPorProfissional(int profissionalSistemaID)
        {
            return ObterAnuidadesEnviadasAoConfeaQueEstejamEmAbertoComPagamentoIniciado(profissionalSistemaID);
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesAtivasNaoRecebidasPorProfissionalID(int profissionalSistemaID)
        {
            return ObterAnuidadesAtivaPorProfissionalID(profissionalSistemaID).Where(x => !new[] { ESituacaoEnvioRecebimento.Recebida, ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade }.Contains(x.SituacaoEnvioRecebimentoValorID));
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesAtivaPorProfissionalID(int profissionalID)
        {
            return ObterSomente(x => x.ProfissionalSistemaID == profissionalID && x.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        }

        public IEnumerable<AnuidadeProfissional> ObterAnuidadesAtivaPorTituloID(int tituloID)
        {
            return ObterSomente(x => x.TituloID == tituloID && x.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        }

        public AnuidadeProfissional ObterAnuidadePorParcelaID(int anuidadeProfissionalParcelaID)
        {
            return Obter(x => x.Parcelas.Any(p => p.AnuidadeProfissionalParcelaID == anuidadeProfissionalParcelaID));
        }

        public AnuidadeProfissional ObterAnuidadeGeradaNoEcreaParaCancelamento(int profissionalID, int ano)
        {
            return Obter(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && a.SituacaoEnvioRecebimentoValorID != ESituacaoEnvioRecebimento.Recebida
                && a.TipoAnuidadeValorID == ETipoAnuidade.Integral
                && a.DataPagamento == null && a.Ano == ano
                && a.ProfissionalSistemaID == profissionalID);
        }

        public bool ExisteAnuidadeGeradaComSituacao(ESituacaoAnuidade situacaoValorID, int ano, int profissionalSistemaID, ETipoAnuidade tipoAnuidade, int tituloID)
        {
            return Existe(x => x.TituloID == tituloID && x.SituacaoValorID == situacaoValorID && x.Ano == ano && x.ProfissionalSistemaID == profissionalSistemaID && x.TipoAnuidadeValorID == tipoAnuidade);
        }

        public bool ExisteAnuidadeGeradaComSituacao(ESituacaoAnuidade situacaoValorID, int ano, int profissionalSistemaID, ETipoAnuidade tipoAnuidade)
        {
            return Existe(x => x.SituacaoValorID == situacaoValorID && x.Ano == ano && x.ProfissionalSistemaID == profissionalSistemaID && x.TipoAnuidadeValorID == tipoAnuidade);
        }

        public List<AnuidadeProfissional> ObterAnuidadesCancelamentoComTituloRenegociacaoParaCancelamento(DateTime dataLimite)
        {
            var anuidade = context.AnuidadeProfissional.SqlQuery("SELECT DISTINCT a.* FROM AnuidadeProfissional a "
                                                            + " JOIN Titulo t ON t.TituloID = a.TituloID"
                                                            + " JOIN TituloRenegociacao tr ON tr.TituloDestinoID = t.TituloID"
                                                            + " LEFT JOIN TituloMovimento tm ON tm.TituloID = t.TituloID"
                                                            + " LEFT JOIN dbo.DividaAtivaAnuidade da ON da.AnuidadeProfissionalID = a.AnuidadeProfissionalID AND da.SituacaoValorID = 21"
                                                            + " WHERE tm.TituloID IS NULL AND  da.DividaAtivaAnuidadeID IS NULL  AND t.DataCadastro < '" + dataLimite.ToString("yyyy-MM-dd") + "' AND t.SituacaoValorID = 21").ToList();

            return anuidade;
        }

        public List<int> ObterExerciciosEmAbertoParaGerarCobrancaAnuidade()
        {
            return ObterSomente(x => x.Ano < Today.Year
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && x.TotalParcelasPagas != x.TotalParcelas
                && x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.DataPagamento.HasValue)).Select(a => a.Ano).Distinct().OrderBy(e => e).ToList();
        }

        private IQueryable<AnuidadeProfissional> ObterAnuidadesNaoEnviadasAoConfea(int profissionalID = 0)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && x.ProfissionalSistema.RegistroNacionalProfissional != null
                && (x.ProfissionalSistema.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO || (x.ProfissionalSistema.MotivoSituacaoValorID.HasValue && !new[] { EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO, EMotivoSituacaoProfissionalSistema.FALECIMENTO }.Contains(x.ProfissionalSistema.MotivoSituacaoValorID.Value)))
                && new[] { ESituacaoEnvioRecebimento.Enviada, ESituacaoEnvioRecebimento.Pendente }.Contains(x.SituacaoEnvioRecebimentoValorID) && x.TotalParcelasPagas == x.TotalParcelas
                && x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente && (p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO || p.NossoNumero.Contains("Dívida Ativa")))
                && (profissionalID == 0 && x.LogsTransmissaoConfea.All(log => DbFunctions.TruncateTime(log.Data).Value != Today) || x.ProfissionalSistemaID == profissionalID)).OrderByDescending(ap => ap.AnuidadeProfissionalID);
        }
        private IQueryable<AnuidadeProfissional> ObterAnuidadesEnviadasAoConfeaQueEstejamEmAbertoComPagamentoIniciado(int profissionalID = 0)
        {
            return ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && x.ProfissionalSistema.RegistroNacionalProfissional != null
                && (x.ProfissionalSistema.SituacaoProfissionalValorID != ESituacaoProfissionalSistema.INATIVO || x.ProfissionalSistema.MotivoSituacaoValorID.HasValue || new[] { EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO, EMotivoSituacaoProfissionalSistema.FALECIMENTO }.Contains(x.ProfissionalSistema.MotivoSituacaoValorID.Value))
                && x.DataEnvioRecebimento.HasValue
                && x.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Enviada
                && x.SituacaoPagamentoValorID == ESituacaoPagamento.Aberto
                && x.Parcelas.Any(p => (p.AnuidadeProfissional.ProfissionalSistema.NumeroVisto == null || p.ValorPago > 0) && p.SituacaoValorID == ESituacaoAnuidade.ATIVA && p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente)
                && (profissionalID == 0 && x.LogsTransmissaoConfea.All(log => DbFunctions.TruncateTime(log.Data).Value != Today) || x.ProfissionalSistemaID == profissionalID)).OrderByDescending(ap => ap.AnuidadeProfissionalID);
        }

        public IQueryable<AnuidadeProfissional> ObterParaGerarBoletoAutomaticoPorExercicio(int exercicio)
        {
            var lista = new[] { ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior.ToInt32(), ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Técnico.ToInt32() };
            var exercicioAnterior = (exercicio - 1);

            return ObterSomente(x => x.Ano == exercicio
                                     && x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                                     && x.TotalParcelasPagas == 0 && x.TotalParcelas == 1
                                     && x.ProfissionalSistema.AnuidadesProfissional.Any(a => a.Ano == exercicioAnterior && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.CodigoCreaPagamento == null)
                                     && x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.BoletoID.HasValue
                                                            && p.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO
                                                                              && !g.BoletoID.HasValue
                                                                              && lista.Contains(g.CriterioCobranca.TipoCriterioCobrancaID))));
        }

        public List<int> ObterTitulosIDsParaGerarBoletoAutomaticoPorExercicio(int exercicio)
        {
            var exercicoAnterior = exercicio -1;

            var str = new StringBuilder(" SELECT DISTINCT a.TituloID");
            str.Append(" FROM dbo.AnuidadeProfissional a ");
            str.Append(" JOIN dbo.AnuidadeProfissionalParcela pg ON pg.AnuidadeProfissionalID = a.AnuidadeProfissionalID ");
            str.Append(" JOIN dbo.Guia g ON g.TituloID = a.TituloID ");
            str.Append(" WHERE a.SituacaoValorID = 21 AND g.SituacaoValorID = 21 ");
            str.Append(" AND pg.SituacaoValorID = 21 AND pg.BoletoID IS NULL ");
            str.Append(" AND a.TotalParcelasPagas = 0 AND a.TotalParcelas = 1 ");
            str.Append($" AND a.Ano ={exercicio}");
            str.Append(" AND EXISTS (SELECT * FROM dbo.AnuidadeProfissional aa WHERE aa.ProfissionalSistemaID = a.ProfissionalSistemaID ");
            str.Append($" AND aa.SituacaoValorID = 21 AND aa.Ano = {exercicoAnterior})");

            return  context.Database.SqlQuery<int>(str.ToString()).ToList();


            //           return context.AnuidadeProfissional.SqlQuery($"SELECT DISTINCT a.TituloID "
            // " FROM dbo.AnuidadeProfissional a"
            // " "JOIN dbo.AnuidadeProfissionalParcela pg ON pg.AnuidadeProfissionalID = a.AnuidadeProfissionalI"
            // " JOIN dbo.Guia g ON g.TituloID = a.TituloID"
            // " "
            // " WHERE a.SituacaoValorID = 21 AND g.SituacaoValorID = "2"
            // " AND pg.SituacaoValorI"D = 21 AND pg.BoletoID IS NUL"
            // " AND a.TotalParcelasPagas = 0 AND a.TotalParcelas = 1 "
            // " AND a.Ano =@exercicio"
            //+ " AND EXISTS (SELECT * FROM dbo.AnuidadeProfissional aa WHERE aa.ProfissionalSistemaID = a.ProfissionalSistemaI"
            //+ " AND aa.SituacaoValorID = 21 AND aa.Ano = @exercicoAnterior AND aa.CodigoCreaPagamento IS NULL)",);
        }
    }
}