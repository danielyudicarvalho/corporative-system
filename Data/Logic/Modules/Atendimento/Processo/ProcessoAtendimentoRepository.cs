namespace Data.Logic.Modules.Atendimento.Processo
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class ProcessoAtendimentoRepository : BaseRepositorio<Processo, ECreaContext>, IProcessoAtendimentoRepository
    {
        public List<Processo> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa,
            int quantidadeRegistros)
        {
            try
            {
                return context.ProcessoAtendimento
                    .SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<Processo>();
            }
        }
        public IQueryable<Processo> ObterProcessosQueEstaoAguardandoAprovacao(int areaID)
        {
            var situacao = ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara;

            var dataInicio = new DateTime(2023, 2, 22);

            if (areaID == EArea.PLENÁRIO.ToInt16())
                dataInicio = new DateTime(2023, 1, 1);

            if (areaID == EArea.CÂMARA_ESPECIALIZADA_DE_ENGENHARIA_CIVIL_E_AGRIMENSURA.ToInt16())
                dataInicio = new DateTime(2023, 3, 23);

            if (areaID == EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt16())
                dataInicio = new DateTime(2023, 4, 27);

            if (areaID == EArea.CÂMARA_ESPECIALIZADA_DE_ENGENHARIA_DE_SEGURANÇA_DO_TRABALHO.ToInt16())
                dataInicio = new DateTime(2023, 5, 24);


            return ObterSomente(x => x.SituacaoValorID == ESituacaoProcessoAtendimento.DISTRIBUÍDO &&
                                     !x.ItensReuniao.Any(i => i.Votacoes.Any(v => v.SituacaoValorID == ESituacaoReuniaoVotacaoItem.ATIVO)) &&
                                     x.AreasResponsaveis.Any(a => a.AreaID == areaID
                                                                                                                                                                       && a.SituacaoValorID != null
                                                                                                                                                                       && a.SituacaoValorID == ESituacaoAreaResponsavelProcessoAtendimento.AGUARDANDO_PARECER_DA_INSTÂNCIA
                                                                                                                                                                       && a.Historico.Any(h => h.SituacaoValorID == situacao && h.DataCadastro > dataInicio && h.HistoricoRelatoProximoID == null)));
        }

        public IQueryable<Processo> ObterPorNumeroProtocoloOuCpfCnpjOuNome(string protocoloNomeOuCpfCnpj)
        {
            protocoloNomeOuCpfCnpj = protocoloNomeOuCpfCnpj.RemoveMascara();
            var soNumeros = protocoloNomeOuCpfCnpj.SoNumeros();

            return ObterSomente(x =>
                                             !string.IsNullOrEmpty(soNumeros) && x.Solicitacao.Protocolo.NumeroProtocolo.Contains(soNumeros) ||
                                             !string.IsNullOrEmpty(soNumeros) && x.Solicitacao.Pessoa.CpfCnpj.Contains(soNumeros) ||
                                                x.Solicitacao.Pessoa.Nome.Contains(protocoloNomeOuCpfCnpj));
        }

        public List<Processo> ObterComSql(string sql)
        {
            try
            {
                return context.ProcessoAtendimento.SqlQuery(sql).OrderBy(x=>x.ProcessoID).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<Processo>();
            }
        }
    }
}