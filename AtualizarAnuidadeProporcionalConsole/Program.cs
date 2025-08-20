namespace AtualizarAnuidadeProporcionalConsole
{
    using Application.AutoMapper;
    using Commons.Log;
    using CrossCutting.Logic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Anuidade;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Data.Entity;
    using System.Linq;
    using static System.DateTime;

    class Program
    {
        private static readonly Container Container = new Container();

        static Program()
        {
            Container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(Container);
            Container.Verify();
            AutomapperConfiguracao.CriaMapeamentos();
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Now);

            try
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    //AtualizarProfissionaisQueTiveramDescontoPrimeiroRegistro();
                    //AtualizarAnuidadesDoTipoPrimeiraAnuidadeParaProporcionalDeReabilitacao();
                    //AtualizarAnuidadesProporcionaisParaIncluirDuodecimoComDataSolicitacao();
                    AtribuirTipoDescontoAnuidade();
                }
            }
            catch (Exception e)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var logger = Container.GetInstance<ILogger>();
                    logger.Error(e);
                }

                Console.WriteLine("Erro ao atualizar as anuidades!");
            }

            Console.WriteLine(Now);
            Console.ReadLine();
        }

        private static void AtualizarProfissionaisQueTiveramDescontoPrimeiroRegistro()
        {
            var solicitacaoRegistroPessoaFisicaRepository = Container.GetInstance<ISolicitacaoRepository>();

            var solicitacoes = solicitacaoRegistroPessoaFisicaRepository.ObterSomente(x => new[] { EServicoPF.Registro, EServicoPF.Registro_Definitivo__________Diplomados_no_exterior }.Contains((EServicoPF)x.ServicoID)
                && x.Pessoa is ProfissionalSistema
                && (x.Pessoa as ProfissionalSistema).UFRegistroID == EUF.MS
                && !(x.Pessoa as ProfissionalSistema).TeveDescontoPrimeiroRegistro
                && (x.Pessoa as ProfissionalSistema).AnuidadesProfissional.Any(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA)
                && (!(x.Pessoa as ProfissionalSistema).MotivoSituacaoValorID.HasValue || !new[] { EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO, EMotivoSituacaoProfissionalSistema.INDEFERIMENTO }.Contains((x.Pessoa as ProfissionalSistema).MotivoSituacaoValorID.Value))
                && x.Processo != null
                && (x.Processo as ProcessoPessoaFisica).Titulos.Any(t => t.SituacaoValorID == ESituacaoTituloProcessoPessoaFisica.ATIVO)
                //&& new[] { 59368, 98455, 77762, 82575, 65986, 60023, 53062, 59665, 59916, 102540, 53570, 49159, 15678, 53603, 66029, 65485, 64403 }.Contains(x.PessoaID)
                ).ToList();

            foreach (var solicitacao in solicitacoes)
            {
                var profissional = (ProfissionalSistema)solicitacao.Pessoa;

                profissional.TeveDescontoPrimeiroRegistro = profissional.TeveDescontoPrimeiroRegistroParaUtilizarNaAtualizacaoViaConsole(solicitacao, profissional.AnuidadesProfissionalValidas.OrderBy(a => a.Ano).First());
                profissional.DataSolicitacaoRegistro = solicitacao.ObterDataConclusaoSolicitacaoAguardandoPagamento();

                if (profissional.TeveDescontoPrimeiroRegistro)
                {
                    Console.WriteLine($"{profissional} teve desconto na primeira anuidade!");
                }
            }

            solicitacaoRegistroPessoaFisicaRepository.AtualizarTodos(solicitacoes);
        }
        private static void AtualizarAnuidadesDoTipoPrimeiraAnuidadeParaProporcionalDeReabilitacao()
        {
            var anuidadeProfissionalRepository = Container.GetInstance<IAnuidadeProfissionalRepository>();
            var anuidadesProfissional = anuidadeProfissionalRepository.ObterSomente(x => x.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade
                && x.Titulo.Solicitacoes.Any(s => s.ServicoID == (int)EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________)
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA).ToList();
            anuidadesProfissional.ForEach(anuidade => anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação);
            anuidadeProfissionalRepository.AtualizarTodos(anuidadesProfissional);

            var anuidadeEmpresaRepository = Container.GetInstance<IAnuidadeEmpresaRepository>();
            var anuidadesEmpresa = anuidadeEmpresaRepository.ObterSomente(x => x.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade
                && x.Titulo.Solicitacoes.Any(s => s.ServicoID == (int)EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica)
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA).ToList();
            anuidadesEmpresa.ForEach(anuidade => anuidade.TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação);
            anuidadeEmpresaRepository.AtualizarTodos(anuidadesEmpresa);
        }
        private static void AtualizarAnuidadesProporcionaisParaIncluirDuodecimoComDataSolicitacao()
        {
            var anuidadeProfissionalRepository = Container.GetInstance<IAnuidadeProfissionalRepository>();
            var anuidadesProfissional = anuidadeProfissionalRepository.ObterSomente(x => (!new[] { ETipoAnuidade.Integral, ETipoAnuidade.Proporcional_de_Interrupção }.Contains(x.TipoAnuidadeValorID)
                    && x.Titulo.Solicitacoes.Any(s => s.Processo.VotacoesProcesso.Any(v => v.ExecutouRotina == true)) || x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção)
                && x.TotalParcelas != x.TotalParcelasPagas
                && !x.QuantidadeDuodecimo.HasValue
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA).ToList();
            anuidadesProfissional.ForEach(anuidade =>
            {
                if (anuidade.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção)
                {
                    var dataSolicitacao = anuidade.Titulo.Solicitacoes.Last().Situacoes.Where(s => new[] { ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO }.Contains(s.SituacaoValorID)).Select(s => s.DataCadastro).DefaultIfEmpty().Min();
                    if (dataSolicitacao == MinValue) return;

                    anuidade.InformarQuantidadeDuodecimoEDataSolicitacao(dataSolicitacao.Month, new DateTime(dataSolicitacao.Year, dataSolicitacao.Month, 1));
                    return;
                }

                var ultimaDataAprovacao = anuidade.Titulo.Solicitacoes.Last().Processo.VotacoesProcessoValidas.Select(v => v.DataAdReferendum ?? v.DataCamara).DefaultIfEmpty().Min();
                if (!ultimaDataAprovacao.HasValue) return;

                anuidade.InformarQuantidadeDuodecimoEDataSolicitacao(anuidade.DiferencaDeMesesParaCalculoAnuidadeRegistro((EMes)ultimaDataAprovacao.Value.Month), new DateTime(ultimaDataAprovacao.Value.Year, ultimaDataAprovacao.Value.Month, 1));
            });
            anuidadeProfissionalRepository.AtualizarTodos(anuidadesProfissional);

            var anuidadeEmpresaRepository = Container.GetInstance<IAnuidadeEmpresaRepository>();
            var anuidadesEmpresa = anuidadeEmpresaRepository.ObterSomente(x => (!new[] { ETipoAnuidade.Integral, ETipoAnuidade.Proporcional_de_Interrupção }.Contains(x.TipoAnuidadeValorID)
                    && x.Titulo.Solicitacoes.Any(s => s.Processo.VotacoesProcesso.Any(v => v.ExecutouRotina == true)) || x.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção)
                && x.TotalParcelas != x.TotalParcelasPagas
                && !x.QuantidadeDuodecimo.HasValue
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA).ToList();
            anuidadesEmpresa.ForEach(anuidade =>
            {
                if (anuidade.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção)
                {
                    var dataSolicitacao = anuidade.Titulo.Solicitacoes.Last().Situacoes.Where(s => new[] { ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO }.Contains(s.SituacaoValorID)).Select(s => s.DataCadastro).DefaultIfEmpty().Min();
                    if (dataSolicitacao == MinValue) return;

                    anuidade.InformarQuantidadeDuodecimoEDataSolicitacao(dataSolicitacao.Month, new DateTime(dataSolicitacao.Year, dataSolicitacao.Month, 1));
                    return;
                }

                var ultimaDataAprovacao = anuidade.Titulo.Solicitacoes.Last().Processo.VotacoesProcessoValidas.Select(v => v.DataAdReferendum ?? v.DataCamara).DefaultIfEmpty().Min();
                if (!ultimaDataAprovacao.HasValue) return;

                anuidade.InformarQuantidadeDuodecimoEDataSolicitacao(anuidade.DiferencaDeMesesParaCalculoAnuidadeRegistro((EMes)ultimaDataAprovacao.Value.Month), ultimaDataAprovacao.Value);
            });
            anuidadeEmpresaRepository.AtualizarTodos(anuidadesEmpresa);
        }
        private static void AtribuirTipoDescontoAnuidade()
        {
            const int _limiteRegistros = 1000;
            var anuidadeEmpresaRepository = Container.GetInstance<IAnuidadeEmpresaRepository>();

            AtribuirTipoDescontoAnuidadeEmpresaComDescricaoGuia(_limiteRegistros, anuidadeEmpresaRepository);
            AtribuirTipoDescontoAnuidadeEmpresaSemDescricaoGuia(_limiteRegistros, anuidadeEmpresaRepository);

            var anuidadeProfissionalRepository = Container.GetInstance<IAnuidadeProfissionalRepository>();
            var criterioCobrancaRepository = Container.GetInstance<ICriterioCobrancaRepository>();

            AtribuirTipoDescontoAnuidadeProfissionalComDescricaoGuia(_limiteRegistros, anuidadeProfissionalRepository);
            AtribuirTipoDescontoAnuidadeProfissionalSemDescricaoGuia(_limiteRegistros, criterioCobrancaRepository, anuidadeProfissionalRepository);
            AtribuirTipoDescontoAnuidadeProfissionalPrimeiroRegistro(_limiteRegistros, criterioCobrancaRepository, anuidadeProfissionalRepository);
        }
        private static void AtribuirTipoDescontoAnuidadeEmpresaComDescricaoGuia(int limiteRegistros, IAnuidadeEmpresaRepository anuidadeEmpresaRepository)
        {
            var anuidadesEmpresaComDescricaoGuia = anuidadeEmpresaRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !x.TipoDescontoValorID.HasValue
                && x.Titulo.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.Exercicio == x.Ano && g.Descricao != null)).Take(limiteRegistros).ToList();

            while (anuidadesEmpresaComDescricaoGuia.Any())
            {
                anuidadesEmpresaComDescricaoGuia.ForEach(anuidade => anuidade.TipoDescontoValorID = anuidade.Titulo.GuiasAtivas.FirstOrDefault(g => g.Descricao != null && g.Exercicio == anuidade.Ano)?.ObterTipoDescontoAnuidade());

                if (anuidadesEmpresaComDescricaoGuia.Any(a => a.TipoDescontoValorID.HasValue))
                    anuidadeEmpresaRepository.AtualizarTodos(anuidadesEmpresaComDescricaoGuia);

                anuidadesEmpresaComDescricaoGuia = anuidadeEmpresaRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                    && !x.TipoDescontoValorID.HasValue
                    && x.Titulo.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.Exercicio == x.Ano && g.Descricao != null)).Take(limiteRegistros).ToList();
            }
        }
        private static void AtribuirTipoDescontoAnuidadeEmpresaSemDescricaoGuia(int limiteRegistros, IAnuidadeEmpresaRepository anuidadeEmpresaRepository)
        {
            var anuidadesEmpresa = anuidadeEmpresaRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !x.TipoDescontoValorID.HasValue
                && ((x.EmpresaSistema.EhMatriz && x.EmpresaSistema.UnidadeFederativaCartorioJuntaID.HasValue && x.EmpresaSistema.UnidadeFederativaCartorioJuntaID != EUF.MS) || (!x.EmpresaSistema.EhMatriz && x.EmpresaSistema.CapitalSocialInformadoNaMatriz))).OrderBy(a => a.AnuidadeEmpresaID).Take(limiteRegistros).ToList();

            while (anuidadesEmpresa.Any())
            {
                anuidadesEmpresa.ForEach(anuidade =>
                {
                    var valorAnuidadeDesconto = decimal.Round(anuidade.Titulo.AnuidadesEmpresaAtivas.Select(a => a.FaixaCriterioCobranca.Valor).Max() / 2, 0);
                    var valorSomaGuias = decimal.Round(anuidade.Titulo.GuiasAtivas.Where(g => g.EhGuiaPrincipal && !g.EhMultaDeAnuidade && g.Exercicio == anuidade.Ano && g.Descricao == null).Sum(g => g.Valor - (g.ValorDesconto ?? 0)), 0);

                    if (valorSomaGuias != valorAnuidadeDesconto && anuidade.Titulo.Valor != valorAnuidadeDesconto) return;

                    anuidade.TipoDescontoValorID = anuidade.EmpresaSistema.ObterTipoDescontoAnuidade();
                });

                if (anuidadesEmpresa.Any(a => a.TipoDescontoValorID.HasValue))
                    anuidadeEmpresaRepository.AtualizarTodos(anuidadesEmpresa);

                if (anuidadesEmpresa.Any())
                {
                    var ultimaAnuidadeEmpresaID = anuidadesEmpresa.Select(a => a.AnuidadeEmpresaID).DefaultIfEmpty(0).Max();
                    anuidadesEmpresa = anuidadeEmpresaRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                        && !x.TipoDescontoValorID.HasValue
                        && ((x.EmpresaSistema.EhMatriz && x.EmpresaSistema.UnidadeFederativaCartorioJuntaID.HasValue && x.EmpresaSistema.UnidadeFederativaCartorioJuntaID != EUF.MS) || (!x.EmpresaSistema.EhMatriz && x.EmpresaSistema.CapitalSocialInformadoNaMatriz))
                        && x.AnuidadeEmpresaID > ultimaAnuidadeEmpresaID).OrderBy(a => a.AnuidadeEmpresaID).Take(limiteRegistros).ToList();
                }
            }
        }
        private static void AtribuirTipoDescontoAnuidadeProfissionalComDescricaoGuia(int limiteRegistros, IAnuidadeProfissionalRepository anuidadeProfissionalRepository)
        {
            var anuidadesProfissionalComDescricaoGuia = anuidadeProfissionalRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !x.TipoDescontoValorID.HasValue
                && x.TituloID.HasValue
                && x.Titulo.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.Exercicio == x.Ano && g.Descricao != null)).Take(limiteRegistros).ToList();

            while (anuidadesProfissionalComDescricaoGuia.Any())
            {
                anuidadesProfissionalComDescricaoGuia.ForEach(anuidade => anuidade.TipoDescontoValorID = anuidade.Titulo.GuiasAtivas.FirstOrDefault(g => g.Descricao != null && g.Exercicio == anuidade.Ano)?.ObterTipoDescontoAnuidade());

                if (anuidadesProfissionalComDescricaoGuia.Any(a => a.TipoDescontoValorID.HasValue))
                    anuidadeProfissionalRepository.AtualizarTodos(anuidadesProfissionalComDescricaoGuia);

                anuidadesProfissionalComDescricaoGuia = anuidadeProfissionalRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                    && !x.TipoDescontoValorID.HasValue
                    && x.TituloID.HasValue
                    && x.Titulo.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && g.Exercicio == x.Ano && g.Descricao != null)).Take(limiteRegistros).ToList();
            }
        }
        private static void AtribuirTipoDescontoAnuidadeProfissionalSemDescricaoGuia(int limiteRegistros, ICriterioCobrancaRepository criterioCobrancaRepository, IAnuidadeProfissionalRepository anuidadeProfissionalRepository)
        {
            var anuidadesProfissional = anuidadeProfissionalRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !x.TipoDescontoValorID.HasValue
                && x.ProfissionalSistema.TipoDataDeDescontoValorID.HasValue
                && x.Ano >= DbFunctions.TruncateTime(x.ProfissionalSistema.DataInicioDesconto).Value.Year
                && x.TituloID.HasValue).OrderBy(a => a.AnuidadeProfissionalID).Take(limiteRegistros).ToList();

            while (anuidadesProfissional.Any())
            {
                anuidadesProfissional.ForEach(anuidade =>
                {
                    var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)anuidade.TipoCriterioCobrancaID, anuidade.Ano);
                    if (criterioCobranca == null) return;

                    var valorAnuidadeDesconto = decimal.Round(criterioCobranca.Valor.Value - (criterioCobranca.Valor.Value * 90 / 100), 0);
                    var valorSomaGuias = decimal.Round(anuidade.Titulo.GuiasAtivas.Where(g => g.EhGuiaPrincipal && !g.EhMultaDeAnuidade && g.Exercicio == anuidade.Ano && g.Descricao == null).Sum(g => g.Valor - (g.ValorDesconto ?? 0)), 0);

                    if (valorSomaGuias != valorAnuidadeDesconto && anuidade.Titulo.Valor != valorAnuidadeDesconto) return;

                    anuidade.TipoDescontoValorID = anuidade.ProfissionalSistema.ObterTipoDescontoAnuidade(anuidade.Ano, null);
                });

                if (anuidadesProfissional.Any(a => a.TipoDescontoValorID.HasValue))
                    anuidadeProfissionalRepository.AtualizarTodos(anuidadesProfissional);

                if (anuidadesProfissional.Any())
                {
                    var ultimaAnuidadeProfissionalID = anuidadesProfissional.Select(a => a.AnuidadeProfissionalID).DefaultIfEmpty(0).Max();
                    anuidadesProfissional = anuidadeProfissionalRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                        && !x.TipoDescontoValorID.HasValue
                        && x.ProfissionalSistema.TipoDataDeDescontoValorID.HasValue
                        && x.Ano >= DbFunctions.TruncateTime(x.ProfissionalSistema.DataInicioDesconto).Value.Year
                        && x.TituloID.HasValue
                        && x.AnuidadeProfissionalID > ultimaAnuidadeProfissionalID).OrderBy(a => a.AnuidadeProfissionalID).Take(limiteRegistros).ToList();
                }
            }
        }
        private static void AtribuirTipoDescontoAnuidadeProfissionalPrimeiroRegistro(int limiteRegistros, ICriterioCobrancaRepository criterioCobrancaRepository, IAnuidadeProfissionalRepository anuidadeProfissionalRepository)
        {
            var anuidadesProfissionalPrimeiroRegistro = anuidadeProfissionalRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && !x.TipoDescontoValorID.HasValue
                && x.ProfissionalSistema.TeveDescontoPrimeiroRegistro
                && x.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade
                && x.TituloID.HasValue
                && x.QuantidadeDuodecimo.HasValue).OrderBy(a => a.AnuidadeProfissionalID).Take(limiteRegistros).ToList();

            while (anuidadesProfissionalPrimeiroRegistro.Any())
            {
                anuidadesProfissionalPrimeiroRegistro.ForEach(anuidade =>
                {
                    var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)anuidade.Titulo.TipoCriterioCobrancaID, anuidade.Ano);
                    if (criterioCobranca == null) return;

                    var valorAnuidadeDuoDecimo = criterioCobranca.Valor.Value / 12 * anuidade.QuantidadeDuodecimo.Value;
                    var valorAnuidadeDesconto50PoCento = decimal.Round(valorAnuidadeDuoDecimo - (valorAnuidadeDuoDecimo * 50 / 100), 0);
                    var valorAnuidadeDesconto90PoCento = decimal.Round(valorAnuidadeDuoDecimo - (valorAnuidadeDuoDecimo * 90 / 100), 0);
                    var valorSomaGuias = decimal.Round(anuidade.Titulo.GuiasAtivas.Where(g => g.EhGuiaPrincipal && !g.EhMultaDeAnuidade && g.Exercicio == anuidade.Ano && g.Descricao == null).Sum(g => g.Valor - (g.ValorDesconto ?? 0)), 0);

                    if (valorSomaGuias != valorAnuidadeDesconto50PoCento && valorSomaGuias != valorAnuidadeDesconto90PoCento && anuidade.Titulo.Valor != valorAnuidadeDesconto50PoCento && anuidade.Titulo.Valor != valorAnuidadeDesconto90PoCento) return;

                    anuidade.TipoDescontoValorID = ETipoDescontoAnuidade.Recém___formado;
                });

                if (anuidadesProfissionalPrimeiroRegistro.Any(a => a.TipoDescontoValorID.HasValue))
                    anuidadeProfissionalRepository.AtualizarTodos(anuidadesProfissionalPrimeiroRegistro);

                if (anuidadesProfissionalPrimeiroRegistro.Any())
                {
                    var ultimaAnuidadeProfissionalID = anuidadesProfissionalPrimeiroRegistro.Select(a => a.AnuidadeProfissionalID).DefaultIfEmpty(0).Max();
                    anuidadesProfissionalPrimeiroRegistro = anuidadeProfissionalRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                        && !x.TipoDescontoValorID.HasValue
                        && x.ProfissionalSistema.TeveDescontoPrimeiroRegistro
                        && x.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade
                        && x.TituloID.HasValue
                        && x.QuantidadeDuodecimo.HasValue
                        && x.AnuidadeProfissionalID > ultimaAnuidadeProfissionalID).OrderBy(a => a.AnuidadeProfissionalID).Take(limiteRegistros).ToList();
                }
            }
        }
    }
}