namespace Data.Logic.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using static System.DateTime;
    public class ProfissionalSistemaRepository : BaseRepositorio<ProfissionalSistema, ECreaContext>, IProfissionalSistemaRepository
    {
        public ProfissionalSistema ObterPorID(int profissionalSistemaID)
        {
            return Obter(x => x.PessoaID == profissionalSistemaID);
        }

        public ProfissionalSistema ObterPorCpf(string cpf)
        {
            cpf = cpf.RemoveMascara();
            return Obter(x => x.CpfCnpj == cpf);
        }

        public string ObterCpfPorID(int profissionalSistemaID)
        {
            return ObterPorID(profissionalSistemaID)?.CpfCnpj;
        }

        public IQueryable<ProfissionalSistema> ObterTodosNivelSuperiorGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros)
        {
            //var predicado = MontarFiltroGeracaoAnuidadeAutomatica(profissionalSistemaID, exercicio);
            //predicado = predicado.And(x => x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO));

            //return ObterUtlilizandoPredicadoPaginandoCrescente(predicado, x => x.PessoaID, 0, quantidadeMaximaRegistros);

            return ObterProfissionaisGerarAnuidadeAutomatica(exercicio, profissionalSistemaID, quantidadeMaximaRegistros, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior.ToInt32());
        }

        public IQueryable<ProfissionalSistema> ObterTodosNivelMedioGeracaoAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros)
        {
            //var predicado = MontarFiltroGeracaoAnuidadeAutomatica(profissionalSistemaID, exercicio);
            //predicado = predicado.And(x => !x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO));
            //predicado = predicado.And(x => x.Movimentos.All(t => t.MotivoSituacaoValorID != EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO));

            //return ObterUtlilizandoPredicadoPaginandoCrescente(predicado, x => x.PessoaID, 0, quantidadeMaximaRegistros);

            return ObterProfissionaisGerarAnuidadeAutomatica(exercicio, profissionalSistemaID, quantidadeMaximaRegistros, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico.ToInt32());
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisParaGerarDividaAutomatica(int exercicio)
        {
            var tipo = ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade.ToInt32();

            return ObterSomente(x => x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO)
                && (x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO || x.AnuidadesProfissional.Any(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade && a.TotalParcelas != a.TotalParcelasPagas))
                && !x.Restricoes.Any(r => r.Tipos.Any(rt => rt.ValorID == tipo) && r.SituacaoValorID == ESituacaoRestricao.ATIVO)
                && !x.AnuidadesProfissional.Any(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.Ano == exercicio));
        }

        public bool ExistePorProfissionalSistemaID(int profissionalSistemaID)
        {
            return Existe(x => x.PessoaID == profissionalSistemaID);
        }

        public bool ExistePorCpf(string cpf)
        {
            cpf = cpf.RemoveMascara();
            return Existe(x => x.CpfCnpj == cpf);
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int[] exercicios)
        {
            //var baixas = new[] { ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO, ESituacaoBaixaAnuidade.BAIXADO_POR_SOLICITAÇÃO, ESituacaoBaixaAnuidade.BAIXADO_PELO_CONFEA };

            return ObterSomente(x => x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO
                && x.RegistroNacionalProfissional != null
                && x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && (!t.DataFim.HasValue || t.DataFim >= Today))
                && !x.AnuidadesProfissional.Any(a => exercicios.Contains(a.Ano) && a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                    && (a.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida || a.DataPagamento.HasValue && a.TotalParcelasPagas > 0
                    && a.TotalParcelasPagas == a.TotalParcelas && a.Parcelas.Any(t => t.SituacaoBaixaValorID != ESituacaoBaixaAnuidade.BAIXADO_MANUAL || t.NossoNumero == null))));

            //&& (!exercicios.All(a => x.AnuidadesProfissional.Any(ap => ap.SituacaoValorID == ESituacaoAnuidade.ATIVA && a == ap.Ano))
            //    || !x.AnuidadesProfissional.Where(ap => ap.SituacaoValorID == ESituacaoAnuidade.ATIVA && exercicios.Contains(ap.Ano)).All(ap =>
            //        ap.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && p.SituacaoBaixaValorID.HasValue
            //            && (baixas.Contains(p.SituacaoBaixaValorID.Value) || p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && p.NossoNumero != null)))));
        }

        public IEnumerable<ProfissionalSistema> ObterProfissionaisParaBuscarAnuidadesPagasEmOutrosCreas(int ultimoProfissionalID, int quantidadeMaximaRegistros)
        {

            return ObterUtlilizandoPredicadoPaginandoCrescente(MontarFiltroBuscarAnuidaeConfea(ultimoProfissionalID), x => x.PessoaID, 0, quantidadeMaximaRegistros);

        }

        private Expression<Func<ProfissionalSistema, bool>> MontarFiltroBuscarAnuidaeConfea(int ultimoProfissionalID)
        {
            Expression<Func<ProfissionalSistema, bool>> predicado = c => true;
            predicado = predicado.And(x =>
                                            x.PessoaID > ultimoProfissionalID &&
                                            x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO &&
                                            x.RegistroNacionalProfissional != null &&
                                            x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && (!t.DataFim.HasValue || t.DataFim >= Today)) &&
                                            !x.AnuidadesProfissional.Any(a => a.Ano == Today.Year && a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                                                                                                  && (a.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida ||
                                                                                                      (a.DataPagamento.HasValue && a.TotalParcelasPagas > 0 && a.TotalParcelasPagas == a.TotalParcelas &&
                                                                                                       a.Parcelas.Any(t => t.SituacaoBaixaValorID != ESituacaoBaixaAnuidade.BAIXADO_MANUAL || t.NossoNumero == null)))));

            return predicado;
        }

        public IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(int ultimoProfissionalID, int quantidadeMaximaRegistros, int ufRegistroID)
        {

            return ObterUtlilizandoPredicadoPaginandoCrescente(MontarFiltroBuscarAnuidadeConfeaRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(ultimoProfissionalID, ufRegistroID), x => x.PessoaID, 0, quantidadeMaximaRegistros);

        }

        private Expression<Func<ProfissionalSistema, bool>> MontarFiltroBuscarAnuidadeConfeaRegistrosOuVistosNaoPagoMSOuPgtoOutroCrea(int ultimoProfissionalID, int ufRegistroID)
        {
            int exercicio = Now.Year;
            int[] exercicios = { Now.Year, Now.Year - 1 };
            int[] exerciciosSemAtual = { Now.Year - 1, Now.Year - 2, Now.Year - 3, Now.Year - 4 };

            Expression<Func<ProfissionalSistema, bool>> predicado = c => true;
            predicado = predicado.And(x =>
                                            x.PessoaID > ultimoProfissionalID &&
                                            x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO &&
                                            x.RegistroNacionalProfissional != null &&

                                            x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && (!t.DataFim.HasValue || t.DataFim >= Today))

                                            &&
                                            x.AnuidadesProfissional.Any(a => a.Ano == exercicio && a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                                                                             && a.TipoAnuidadeValorID != ETipoAnuidade.Primeira_Anuidade
                                                                             && a.TotalParcelasPagas.HasValue && a.TotalParcelas != a.TotalParcelasPagas)


                                            &&
                                            (!x.AnuidadesProfissional.Any(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && exercicios.Contains(a.Ano)
                                                                            && ((a.SituacaoPagamentoValorID == ESituacaoPagamento.Quite && !a.CodigoCreaPagamento.HasValue)
                                                                                        || (a.Parcelas.Any(ap => ap.DataPagamento.HasValue && ap.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO))))

                                            || x.AnuidadesProfissional.Any(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.Ano < exercicio && exerciciosSemAtual.Contains(a.Ano) && a.CodigoCreaPagamento.HasValue)
                                            )

                                            );
            
            if (ufRegistroID == EUF.MS.ToInt32())
                predicado = predicado.And(x => x.UFRegistroID == EUF.MS);
            else
                predicado = predicado.And(x => x.UFRegistroID != EUF.MS);

            return predicado;
        }

        public IEnumerable<ProfissionalSistema> ObterRegistrosOuVistosComExercicioAtualNaoQuite(int ultimoProfissionalID, int quantidadeMaximaRegistros)
        {

            return ObterUtlilizandoPredicadoPaginandoCrescente(MontarFiltroBuscarAnuidadeConfeaRegistrosOuVistosComExercicioAtualNaoQuite(ultimoProfissionalID), x => x.PessoaID, 0, quantidadeMaximaRegistros);

        }

        private Expression<Func<ProfissionalSistema, bool>> MontarFiltroBuscarAnuidadeConfeaRegistrosOuVistosComExercicioAtualNaoQuite(int ultimoProfissionalID)
        {
            int exercicio = Now.Year;

            Expression<Func<ProfissionalSistema, bool>> predicado = c => true;
            predicado = predicado.And(x =>
                                            x.PessoaID > ultimoProfissionalID &&
                                            x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO &&
                                            x.RegistroNacionalProfissional != null &&

                                            x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && (!t.DataFim.HasValue || t.DataFim >= Today))
                                            &&
                                            x.AnuidadesProfissional.Any(a => a.Ano == exercicio && a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                                                                             && a.TipoAnuidadeValorID != ETipoAnuidade.Primeira_Anuidade
                                                                             && a.TotalParcelasPagas.HasValue && a.TotalParcelas != a.TotalParcelasPagas)
                                            );

            return predicado;
        }

        public IEnumerable<ProfissionalSistema> ObterProfissionaisComIdMaiorQue(int profissionalID, int quantidadeMaximaRegistros)
        {
            return ObterSomentePaginando(x => x.PessoaID > profissionalID && x.MotivoSituacaoValorID != EMotivoSituacaoProfissionalSistema.FALECIMENTO, x => x.PessoaID, 0, quantidadeMaximaRegistros);
        }

        public int ObterTotalDeProfissionaisComIdMaiorQue(int profissionalID)
        {
            return ContarSomente(x => x.PessoaID > profissionalID && x.MotivoSituacaoValorID != EMotivoSituacaoProfissionalSistema.FALECIMENTO);
        }

        public IEnumerable<ProfissionalSistema> ObterProfissionaisParaRenovacaoDoTerco(int exercicio, DateTime dataLimitePagamento)
        {
            return ObterSomente(x => x.Titulos.Any(t => t.ExercicioCadastro <= exercicio && t.TituloProfissional.NivelFormacaoID != ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO)
                && x.Enderecos.Any(e => e.Municipio.UnidadeFederativaID == (int)EUF.MS && e.SituacaoValorID == ESituacaoEndereco.ATIVO)
                && x.AnuidadesProfissional.Any(a => a.Ano == exercicio && a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                    && a.DataPagamento.HasValue && a.DataPagamento <= dataLimitePagamento
                    && (a.CodigoCreaPagamento == null || a.CodigoCreaPagamento == EConselhoRegional.CREA___MS)
                    && a.TotalParcelasPagas > 0 && a.TotalParcelasPagas == a.TotalParcelas
                    && a.Parcelas.Any(t => t.SituacaoBaixaValorID != ESituacaoBaixaAnuidade.BAIXADO_MANUAL || t.NossoNumero == null)));
        }

        public IQueryable<ProfissionalSistema> ObterTodosPorNomeOuCpfOuNumeroRegistroOuNumeroVisto(string parametro)
        {
            parametro = parametro.RemoveMascara();
            return ObterSomente(ps => ps.CpfCnpj.StartsWith(parametro) || ps.Nome.ToLower().Contains(parametro.ToLower()) || ps.NumeroRegistro.Contains(parametro) || ps.NumeroVisto.Contains(parametro));
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisLotadosNaArea(int areaID)
        {
            return ObterSomente(x => x.PessoasAreas.Any(a => a.DataFinal == null && a.AreaID == areaID));
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisParaDistribuiProcessoAutoInfracaoPorArea(int areaID)
        {
            return ObterSomente(x => x.Conselheiros.Any(c => (!c.ProfissionalSistemaConselheiroEfetivoID.HasValue || c.ConselheiroEfetivo.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO) && c.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO)
                                     && x.PessoasAreas.Any(a => !a.DataFinal.HasValue && a.Area.InstanciasJulgadoras.Any(i => i.AreaID == areaID && i.Cargos.Any(c => c.CargoID == a.CargoID))));
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisQuePodemRelatarPelaInstanciaJulgadoraExcetoProfissionalPessoaID(int instanciaJulgadoraID, int profissionalPessoaID)
        {
            var dataFinal = Today.AddDays(30);

            return ObterSomente(x => x.Conselheiros.Any(c => (!c.ProfissionalSistemaConselheiroEfetivoID.HasValue || c.ConselheiroEfetivo.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.LICENCIADO) && c.SituacaoValorID == ESituacaoProfissionalSistemaConselheiro.ATIVO)
                && x.PessoaID != profissionalPessoaID && x.PessoasAreas.Any(a => a.DataFinal == null && a.DataPrevisaoTermino > dataFinal && a.Area.InstanciasJulgadoras.Any(i => i.ProcessoAIInstanciaJulgadoraID == instanciaJulgadoraID && i.Cargos.Any(c => c.CargoID == a.CargoID))));
        }

        public IQueryable<ProfissionalSistema> ObterAnalistasTecnicosQuePodemRelatarInstrucaoTecnicaPelaInstanciaJulgadoraExcetoProfissionalPessoaID(int instanciaJulgadoraID, int profissionalPessoaID)
        {
            return ObterSomente(x => x.PessoaID != profissionalPessoaID
                                     && x.AutorizacoesAnalistaTecnicos.Any(a => a.DataFinal == null && a.TipoAutorizacaoValorID == ETipoAutorizacaoAnalistaTecnico.PARECER_TÉCNICO_PROCESSO_AI)
                                     && x.PessoasAreas.Any(a => a.DataFinal == null
                                                                && a.Area.InstanciasJulgadoras.Any(i => i.ProcessoAIInstanciaJulgadoraID == instanciaJulgadoraID)));
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelato()
        {
            return ObterSomente(x => x.JulgamentosRelatores.Any(rel => rel.Julgamento.ProcessoAIJulgamentoID == rel.Julgamento.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID && rel.Julgamento.ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)).OrderBy(x => x.Nome);
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiAtribuidosParaRelatoPorInstanciaJulgadora(int instanciaJulgadoraID)
        {
            return ObterSomente(x => x.JulgamentosRelatores.Any(rel => rel.Julgamento.ProcessoAIJulgamentoID == rel.Julgamento.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID && rel.Julgamento.ProcessoAIInstanciaJulgadoraID == instanciaJulgadoraID && rel.Julgamento.ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)).OrderBy(x => x.Nome);
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnica()
        {
            return ObterSomente(x => x.JulgamentosInstrucoesTecnicas.Any(rel => rel.Julgamento.ProcessoAIJulgamentoID == rel.Julgamento.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID && rel.Julgamento.ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO)).OrderBy(x => x.Nome);
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisAnalistasQuePossuamProcessosAiAtribuidosParaInstrucaoTecnicaPorInstanciaJulgadora(int instanciaJulgadoraID)
        {
            return ObterSomente(x => x.JulgamentosInstrucoesTecnicas.Any(rel => rel.Julgamento.ProcessoAIJulgamentoID == rel.Julgamento.ProcessoAutoInfracao.ProcessoAIJulgamentoValidoID && rel.Julgamento.ProcessoAIInstanciaJulgadoraID == instanciaJulgadoraID && rel.Julgamento.ProcessoAutoInfracao.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO)).OrderBy(x => x.Nome);
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatados()
        {
            return ObterSomente(x => x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO));
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresQuePossuamProcessosAiRelatadosNoPeriodo(DateTime dataInicio, DateTime dataFinal)
        {
            return ObterSomente(x => x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.ProcessoAIJulgamentoRelator.DataCadastro >= dataInicio.Date && j.ProcessoAIJulgamentoRelator.DataCadastro <= dataFinal.Date));
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisRelatoresDeInstrucaoTecnicaNoPeriodo(DateTime dataInicio, DateTime dataFinal)
        {
            var dataFim = dataFinal.AddDays(1);
            return ObterSomente(x => x.JulgamentosInstrucoesTecnicas.Any(j => j.Julgamento.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO && j.DataCadastro >= dataInicio.Date && j.DataCadastro < dataFim));
        }

        public IQueryable<ProfissionalSistema> ObterPorIds(List<int> ids)
        {
            return ObterSomente(x => ids.Any(id => id == x.PessoaID));
        }

        public IQueryable<ProfissionalSistema> ObterParaTransmissaoConfeaPorSituacaoEMotivo(ESituacaoProfissionalSistema situacao, EMotivoSituacaoProfissionalSistema? motivoSituacaoProfissional)
        {
            return ObterSomente(x => x.RegistroNacionalProfissional != null
                && x.UFRegistroID == EUF.MS
                && x.SituacoesConfea.All(s => !new[] { ESituacaoProfissionalSistemaCONFEA.Migrado_CFT_Industriais, ESituacaoProfissionalSistemaCONFEA.Migrado_CFTA }.Contains(s.SituacaoProfissionalConfeaID))
                && x.SituacaoProfissionalValorID == situacao && x.MotivoSituacaoValorID == motivoSituacaoProfissional);
        }

        public List<ProfissionalSistema> ObterVistosParaTransmitirParaAoConfea()
        {
            return ObterSomente(x => x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO && x.RegistroNacionalProfissional != null && !x.DataTransmissao.HasValue && x.UFRegistroID != EUF.MS
                                       && x.Telefones.Any(t => t.SituacaoValorID == ESituacaoTelefone.ATIVO)
                                       && x.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO)).Take(300).OrderByDescending(p => p.PessoaID).ToList();
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisAtivosSemRNP()
        {
            return ObterSomente(x => x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO && x.RegistroNacionalProfissional == null && x.DataRegistro != null);
        }

        public IQueryable<ProfissionalSistema> ObterProfissionaisAtivosComRNPPorUfDeRegistro(EUF uf)
        {
            return ObterSomente(x => x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO && x.RegistroNacionalProfissional != null && x.UFRegistroID == uf);
        }

        public IQueryable<ProfissionalSistema> ObterAtivosPorAutorizacaoAnalistaTecnico(ETipoAutorizacaoAnalistaTecnico autorizacao)
        {
            return ObterSomente(x => x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO && x.AutorizacoesAnalistaTecnicos.Any(a => a.DataFinal == null && a.TipoAutorizacaoValorID == autorizacao));
        }

        public ProfissionalSistema ObterPorNumeroRegistroUFRegistro(string numeroRegistro, EUF ufRegistro)
        {
            return ObterUltimo(x => x.NumeroRegistro == numeroRegistro && x.UFRegistroID == ufRegistro);
        }

        public ProfissionalSistema ObterPresidenteOuVicePresidenteEmExercicio()
        {
            var presidente = ObterUltimo(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)ECargo.PRESIDENTE));
            if (presidente != null) return presidente;

            presidente = ObterUltimo(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)ECargo._1º_VICE___PRESIDENTE));
            if (presidente != null) return presidente;

            return ObterUltimo(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)ECargo._2º_VICE___PRESIDENTE));
        }

        public ProfissionalSistema ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(int areaID)
        {
            var coordenador = ObterUltimo(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)ECargo.COORDENADOR && pa.AreaID == areaID));
            if (coordenador != null) return coordenador;

            return ObterUltimo(x => x.PessoasAreas.Any(pa => !pa.DataFinal.HasValue && pa.CargoID == (int)ECargo.COORDENADOR_ADJUNTO && pa.AreaID == areaID));
        }

        private Expression<Func<ProfissionalSistema, bool>> MontarFiltroGeracaoAnuidadeAutomatica(int ultimoProfissionalID, int exercicio)
        {
            var tipo = ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade.ToInt32();

            Expression<Func<ProfissionalSistema, bool>> predicado = c => true;
            predicado = predicado.And(x => !x.Restricoes.Any(r => r.Tipos.Any(t => t.ValorID == tipo) && r.SituacaoValorID == ESituacaoRestricao.ATIVO)
                && x.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO && e.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA)
                && x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO
                && !x.AnuidadesProfissional.Any(a => a.Ano == exercicio && a.SituacaoValorID == ESituacaoAnuidade.ATIVA)
                && !x.AnuidadesProfissional.Any(a=>a.Ano < exercicio -2 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TotalParcelas != a.TotalParcelasPagas && !a.DividasAtiva.Any())

                && (x.AnuidadesProfissional.Any(a => a.Ano == exercicio - 1 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TotalParcelas == a.TotalParcelasPagas && a.TotalParcelasPagas > 0 && a.Parcelas.Where(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA).All(p => p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO))
                
                || (x.AnuidadesProfissional.Any(a => a.Ano == exercicio - 1 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA && a.TotalParcelasPagas == 0))

                || (x.AnuidadesProfissional.Any(a => a.Ano == exercicio - 1 && a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                               && a.TotalParcelasPagas < a.TotalParcelas && a.TotalParcelasPagas > 0
                               && a.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)
                               && !a.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.DataPagamento.HasValue && p.DataVencimento < DateTime.Today))))
                && x.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && (!t.DataFim.HasValue || t.DataFim.Value.Year >= exercicio))



                && x.PessoaID > ultimoProfissionalID);
            return predicado;
        }

        public List<ProfissionalSistema> ObterProfissionaisParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros)
        {
            try
            {
                return context.ProfissionalSistema.SqlQuery(PaginacaoSqlQuery($@"SELECT profissional.*, pf.*, pessoa.*
                                            FROM dbo.ProfissionalSistema profissional
                                                        JOIN dbo.PessoaFisica pf ON pf.PessoaID = profissional.PessoaID
                                                        JOIN dbo.Pessoa pessoa ON pessoa.PessoaID = pf.PessoaID
	                                                    LEFT JOIN eCreaJsonPRD.dbo.ProfissionalSistemaJsonSincronizacaoMobile profissionaljson ON profissionaljson.ProfissionalSistemaID = profissional.PessoaID AND profissionaljson.SituacaoValorID = 21
                                            WHERE profissional.SituacaoProfissionalValorID = 21 AND (profissionaljson.ProfissionalSistemaID IS NULL OR profissional.DataAtualizacaoProfissional > profissionaljson.DataAtualizacao) ", "profissional.PessoaID", 0, quantidadeDeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<ProfissionalSistema>();
            }
        }

        private IQueryable<ProfissionalSistema> ObterProfissionaisGerarAnuidadeAutomatica(int exercicio, int profissionalSistemaID, int quantidadeMaximaRegistros, int criterio) 
        {




            return context.ProfissionalSistema.SqlQuery(PaginacaoSqlQuery($@"SELECT pe.*,pf.*,p.* FROM dbo.ProfissionalSistema p
                                        JOIN dbo.PessoaFisica pf ON pf.PessoaID = p.PessoaID
                                        JOIN dbo.Pessoa pe ON pe.PessoaID = pf.PessoaID
                                        JOIN dbo.Endereco e ON e.PessoaID = p.PessoaID AND e.SituacaoValorID =  21 AND e.TipoEnderecoValorID = 3
                                        LEFT JOIN dbo.AnuidadeProfissional anu ON anu.ProfissionalSistemaID = p.PessoaID AND anu.SituacaoValorID = 21 AND anu.Ano = {exercicio}

                                        WHERE p.SituacaoProfissionalValorID = 21  AND anu.AnuidadeProfissionalID IS NULL AND p.PessoaID > {profissionalSistemaID}
                                        
                                        AND (p.UFRegistroID = 12 OR  EXISTS (SELECT * FROM dbo.AnuidadeProfissional a 										
										JOIN dbo.Endereco ee ON ee.PessoaID = a.ProfissionalSistemaID and ee.SituacaoValorID =  21 AND ee.TipoEnderecoValorID = 3 
										JOIN dbo.Municipio mu ON mu.MunicipioID = ee.MunicipioID AND mu.UnidadeFederativaID = 12
										WHERE a.CodigoCreaPagamento = 13 AND a.ProfissionalSistemaID = p.PessoaID AND a.SituacaoValorID = 21 AND a.TotalParcelasPagas > 0))
                                        AND NOT EXISTS ( SELECT * 
											FROM dbo.AnuidadeProfissional ap
										  LEFT JOIN dbo.DividaAtivaAnuidade dva ON dva.AnuidadeProfissionalID = ap.AnuidadeProfissionalID AND dva.SituacaoValorID = 21
										  WHERE
										   dva.AnuidadeProfissionalID IS NULL AND  ap.SituacaoValorID = 21 AND ap.ProfissionalSistemaID = p.PessoaID AND
										  (ap.TotalParcelasPagas IS NULL OR ap.TotalParcelasPagas < ap.TotalParcelas) AND ap.Ano < {exercicio -1} ) ", "p.PessoaID", 0, quantidadeMaximaRegistros)).AsQueryable(); 


        }




        public List<int> ObterIdDosProfissionaisQueDevemTerSuasAnuidadeEnviadasAoConfea(int totalRegistros)
        {
            return ObterSomente(x => x.RegistroNacionalProfissional != null
                && (x.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO || (x.MotivoSituacaoValorID.HasValue && !new[] { EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO, EMotivoSituacaoProfissionalSistema.FALECIMENTO }.Contains(x.MotivoSituacaoValorID.Value)))
                && x.AnuidadesProfissional.Any(
                    a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA
                        && new[] { ESituacaoEnvioRecebimento.Enviada, ESituacaoEnvioRecebimento.Pendente }.Contains(a.SituacaoEnvioRecebimentoValorID) && a.TotalParcelasPagas == a.TotalParcelas
                        && a.LogsTransmissaoConfea.All(log => DbFunctions.TruncateTime(log.Data).Value != Today)
                        && a.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA
                            && p.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Pendente
                            && (p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO || p.NossoNumero.Contains("Dívida Ativa") )
                    ))).Take(totalRegistros).Select(x => x.PessoaID).ToList();
        }

        public List<ProfissionalSistema> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            try
            {
                return context.ProfissionalSistema.SqlQuery(PaginacaoSqlQuery(sql, ordenacao, inicioPesquisa, quantidadeRegistros)).ToList();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return new List<ProfissionalSistema>();
            }
        }
    }
}