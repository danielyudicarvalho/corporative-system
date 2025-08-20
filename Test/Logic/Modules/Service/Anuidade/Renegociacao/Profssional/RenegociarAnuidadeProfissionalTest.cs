namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Profssional
{
    using Test.Logic.Builders.DividaAtiva;
    using Builders.Anuidade.Cobranca;
    using Builders.Atendimento.Processo;
    using Builders.Atendimento.Solicitacao;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Builders.RecuperacaoCredito;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class RenegociarAnuidadeProfissionalTest : BaseRenegociacaoProfissionalTest
    {
        [Test]
        public void Dado_Profissional_Com_Primeira_Anuidade_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissional.AnuidadesProfissionalValidas.First().QuantidadeDuodecimo = 10;
            profissional.AnuidadesProfissionalValidas.First().DataSolicitacao = new DateTime(ExercicioGeracaoAnuidade, 10, 1);

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Anuidade_Complementar_Em_Aberto_Deve_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissional.AnuidadesProfissionalValidas.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            profissional.AnuidadesProfissionalValidas.First().QuantidadeDuodecimo = 10;
            profissional.AnuidadesProfissionalValidas.First().DataSolicitacao = new DateTime(DataPrimeiroDiaAbril.Year, 10, 1);

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Anuidade_Proporcional_de_Reabilitação_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissional.AnuidadesProfissionalValidas.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            profissional.AnuidadesProfissionalValidas.First().QuantidadeDuodecimo = 10;
            profissional.AnuidadesProfissionalValidas.First().DataSolicitacao = new DateTime(DataPrimeiroDiaAbril.Year, 10, 1);

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Anuidade_Proporcional_de_Interrupção_Em_Aberto_Não_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissional.AnuidadesProfissionalValidas.First(x => x.Ano == ExercicioCorrente).TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Anuidade_Proporcional_de_Interrupção_Em_Aberto_De_Exercício_Maior_Que_O_Renegociado_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior, ExercicioCorrente - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            profissional.AnuidadesProfissionalValidas.First(x => x.Ano == ExercicioCorrente).TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;
            profissional.AnuidadesProfissionalValidas.First(x => x.Ano == ExercicioCorrente - 1).QuantidadeDuodecimo = 10;
            profissional.AnuidadesProfissionalValidas.First(x => x.Ano == ExercicioCorrente - 1).DataSolicitacao = new DateTime(ExercicioCorrente, 10, 1);
            var renegociacaoAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociacaoAnuidadePoco.Exercicio = ExercicioCorrente - 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociacaoAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Renegociação_Em_Aberto_Não_Deve_Gerar_Nova_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComRenegociacaoEmAberto(ExercicioGeracaoAnuidade -1, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Unica_Dado_Profissional_Com_Mais_De_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        /*
        [Test]
        public void Ao_Renegociar_Anuidade_Em_Mais_De_Uma_Parcela_Unica_Dado_Profissional_Com_Mais_De_Dois_Exercícios_Em_Aberto_Não_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var view = RenegociarAnuidadePoco(profissional);
            view.QuantidadeDeParcelas = 2;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
        */

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Mais_De_Uma_Parcela_Unica_Dado_Profissional_Com_Mais_De_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var view = RenegociarAnuidadePoco(profissional);
            view.QuantidadeDeParcelas = 3;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Profissional_Com_Anuidade_Com_Pagamento_Iniciado_Não_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPagamentoIniciadoEmAberto(ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Que_O_Tipo_Da_Anuidade_Seja_Diferente_De_Integral_Deve_Gerar_Renegociação()
        {

            var dataSolicitacao = new DateTime(Today.AddYears(-1).Year,5,1);

            var anuidadeEmAberto = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Complementar)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComQuantidadeDuodecimo(ObterDuodeciomoPorMes(dataSolicitacao.Month))
                .ComDataSolicitacao(dataSolicitacao)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesProfissional.Add(anuidadeEmAberto);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .AdicionarAnuidade(anuidadeEmAberto)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Que_So_Tenha_Anuidade_Do_Exercício_Não_Deve_Gerar_Renegociação_Antes_De_01_De_Abril()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataUltimoDiaMarco, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercícios_Em_Aberto_Que_Estejam_Na_Cobrança_De_Anuidade_Com_A_Situação_Encaminhar_Para_Dívida_Ativa_Não_Deve_Gerar_Renegociação()
        {
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(147)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .AdicionarAnuidadeCobranca(anuidadeCobranca)
                .Criar();
            profissional.AnuidadesProfissionalValidas.ToList().ForEach(anuidadeProfissional =>
            {
                var anuidadeCobrancaExercicio = AnuidadeCobrancaExercicioBuilder
                    .CriarUmaNovaAnuidadeCobrancaExercicio()
                    .ComAnuidadeCobrancaID(new Random().Next(100))
                    .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                    .ComExercicio(anuidadeProfissional.Ano)
                    .Criar();
                anuidadeCobranca.Exercicios.Add(anuidadeCobrancaExercicio);
                anuidadeCobrancaExercicio.AnuidadeCobranca = anuidadeCobranca;
                anuidadeCobrancaExercicio.AnuidadeCobrancaID = anuidadeCobranca.AnuidadeCobrancaID;
            });

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercícios_Em_Aberto_Que_Estejam_Na_DívidaAtiva_Não_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(new Random().Next(100))
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .Criar();


            profissional.AnuidadesProfissionalValidas.ToList().ForEach(anuidadeProfissional =>
            {
                var dividaAtivaAnuidade = DividaAtivaAnuidadeBuilder
                    .CriarUmaNovaDividaAtivaAnuidade()
                    .ComDividaAtivaAnuidadeID(new Random().Next(100))
                    .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                    .ComExercicio(anuidadeProfissional.Ano)
                    .ComAnuidadeProfissional(anuidadeProfissional)
                    .Criar();
                dividaAtiva.Anuidades.Add(dividaAtivaAnuidade);
                dividaAtivaAnuidade.DividaAtiva = dividaAtiva;
                dividaAtivaAnuidade.DividaAtivaID = dividaAtiva.DividaAtivaID;
                anuidadeProfissional.DividasAtiva.Add(dividaAtivaAnuidade);
            });

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril,UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercícios_Em_Aberto_Que_Estejam_No_Calendario_De_Recuperação_De_Crédito_Não_Deve_Gerar_Renegociação()
        {
            var maiorExercicio = Today.AddYears(-2).Year;
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComRecuperacaoCreditoCalendarioID(4)
                .ComExercicio(Today.Year)
                .ComDataInicio(Today.AddMonths(-1))
                .ComDataFim(Today.AddMonths(5))
                .ComDataLimiteDebito(new DateTime(Today.AddYears(-1).Year, 12, 31))
                .ComQuantidadeMaximaParcelas(12)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoRecuperacaoCreditoCalendario.ATIVO)
                .ComDataCadastro(Today)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, maiorExercicio, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            recuperacaoCreditoCalendarioRepository.SetupSequence(x => x.ObterCalendarioVigente()).Returns(calendario).Returns((RecuperacaoCreditoCalendario)null);

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercícios_Em_Aberto_Que_Não_Estejam_No_Calendario_De_Recuperação_De_Crédito_Deve_Gerar_Renegociação()
        {
            var maiorExercicio = Today.AddYears(-2).Year;
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComRecuperacaoCreditoCalendarioID(4)
                .ComExercicio(Today.Year)
                .ComDataInicio(Today.AddMonths(-1))
                .ComDataFim(Today.AddMonths(5))
                .ComDataLimiteDebito(new DateTime(Today.AddYears(-4).Year, 12, 31))
                .ComQuantidadeMaximaParcelas(12)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoRecuperacaoCreditoCalendario.ATIVO)
                .ComDataCadastro(Today)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, maiorExercicio, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            recuperacaoCreditoCalendarioRepository.SetupSequence(x => x.ObterCalendarioVigente()).Returns(calendario).Returns((RecuperacaoCreditoCalendario)null);
            var poco = RenegociarAnuidadePoco(profissional);
            poco.Exercicio = maiorExercicio;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(poco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Renegociação_Gerada_Todas_As_Anuidades_Em_Aberto_Anteriores_Ao_Exercício_Renegociado_Devem_Estar_Na_Renegociação()
        {
            var anuidadeProfissional = new AnuidadeProfissional();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var anuidadesASeremRenegociadas = new List<AnuidadeProfissional>(profissional.ObterAnuidadesASeremRenegociadas(ExercicioGeracaoAnuidade));

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidadeProfissional.TodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(anuidade.TitulosOrigem, anuidadesASeremRenegociadas));
        }

        [Test]
        public void Dada_Renegociação_Gerada_O_Valor_Da_Anuidade_Não_Pode_Se_Diferente_Da_Somatória_Dos_Valores_Das_Guias()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.OValorDoTituloEIgualASomaDosValoresDasGuiasAtivas(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Inativo_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Renegociação_E_O_Profissional_Nao_Possuir_Título_Ativo_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.TitulosAtivos.ToList().ForEach(t=>t.SituacaoValorID = ESituacaoProfissionalTitulo.FINALIZADO);

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Exercícios_Quitados_Não_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Renegociação_Gerada_O_Total_De_Parcelas_Da_Anuidade_Não_Pode_Se_Diferente_Do_Total_Informado_Na_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.TotalParcelas, renegociarAnuidadePoco.QuantidadeDeParcelas, anuidade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Profissional_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Com_10_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Janeiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(DataUltimoDiaJaneiro));
        }

        [Test]
        public void Dado_Profissional_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Com_5_Porcento_De_Desconto_Na_Anuidade_Do_Exercício_Sem_Multa_Em_Fevereiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorExercicioCorrente = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoFevereiro);
            var valorAnuidade = valorComMulta + valorExercicioCorrente;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(DataUltimoDiaFevereiro));
        }

        [Test]
        public void Dado_Profissional_Com_Duas_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação_Sem_Multa_Na_Anuidade_Do_Exercício_Em_Março()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorAnuidade = valorComMulta + ValorAnuidadeSuperior;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaMarco, UsuarioLogado);

            Assert.AreEqual(anuidade.ValorMenosDesconto(), valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Opte_Por_Tres_Parcelas_Deve_Gerar_Renegociação_Sem_Multa_Na_Anuidade_Do_Exercício_Em_Janeiro()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var valorComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorAnuidade = valorComMulta + ValorAnuidadeSuperior;
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 3;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dado_Profissional_Com_Três_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Não_Deve_Gerar_Renegociação()
        //{
        //    var profissional = ProfissionalSistemaBuilder
        //        .CriarUmNovoProfissional()
        //        .ComPessoaID(UsuarioLogado.PessoaID)
        //        .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
        //        .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
        //        .ComTituloSuperiorDefinitivoValido()
        //        .ComEnderecoDeCorrespondencia()
        //        .Criar();
        //    var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
        //    renegociarAnuidadePoco.QuantidadeDeParcelas = 3;

        //    var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

        //    Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dado_Profissional_Com_Mais_De_Dois_Exercícios_Em_Aberto_E_Que_Tenha_Anuidade_Do_Exercício_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 3;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Três_Exercícios_Em_Aberto_E_Dois_Niveis_De_Anuidade_E_Que_Tenha_Anuidade_Do_Exercício_Opte_Por_Tres_Parcelas_Não_Deve_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTrêsAnuidadesEmAbertoENiveisDiferentes(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade)
                .ComTituloSuperiorDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 3;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.IsFalse(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Que_Possua_Debtos_De_Anuidade_Nao_Consecutivos_Deve_Permitir_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade - 2, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 3;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Que_Possua_Anuidade_Em_Aberto_Sem_TituloID_Não_Deve_Permitir_Gerar_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            profissional.AnuidadesProfissionalValidas.ToList().ForEach(a =>
            {
                a.Titulo = null;
                a.TituloID = null;
            });

            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 3;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Anuidade_Renegociada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_As_Anuidades_De_Renegociação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.TitulosOrigem.All(to => anuidade.Guias.Any(g => g.Exercicio == to.DataVencimento?.Year)));
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociacao_As_Guias_Nao_Devem_Possuir_Boletos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.GuiasAtivas.All(x => x.Boleto == null));
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociacao_As_Parcelas_Da_Anuidade_Devem_Possuir_Vinculo_Com_As_Guias()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.AnuidadesProfissionalAtivas.All(x => x.ParcelasValidas.All(p => p.Guias.Any())));
        }

        [Test]
        public void Dada_Renegociação_Gerada_O_Campo_AcrescimoDecrescimoID_Das_Guias_De_Multa_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Multa()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            var acrescimoMulta = CriterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Primeira_Anuidade_Cujo_Profissional_Tem_Direito_A_Desconto_O_Campo_AcrescimoDecrescimoID_Das_Guias_Principais_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Desconto_recém___formado()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            var acrescimoDesconto = CriterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Desconto_recém___formado);
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = profissional.DataSolicitacaoRegistro.Value.Month;
            profissional.AnuidadesProfissional.First().DataSolicitacao = profissional.DataSolicitacaoRegistro.Value.AddDays(20);
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoDesconto.AcrescimoDecrescimoID));
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Primeira_Anuidade_A_Quantidade_De_Duodecimos_E_A_DataSolicitacao_Deve_Estar_Preenchida()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = profissional.DataSolicitacaoRegistro.Value.Month;
            profissional.AnuidadesProfissional.First().DataSolicitacao = profissional.DataSolicitacaoRegistro.Value.AddDays(20);
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.AnuidadesProfissionalAtivas.Where(t => t.TipoAnuidadeValorID == ETipoAnuidade.Primeira_Anuidade).Any(a => a.QuantidadeDuodecimo.HasValue && a.DataSolicitacao.HasValue));
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_De_Reabilitacao_Cujo_Valor_Da_Parcela_For_Inferior_Ao_Minimo_Do_Criterio_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 6;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_De_Reabilitacao_Cuja_A_Data_De_Vencimento_Da_Parcela_Ultrapasse_O_Exercicio_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 2;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_Em_Mais_De_Uma_Parcela_Complementar_Cujo_Valor_Da_Parcela_For_Inferior_Ao_Minimo_Do_Criterio_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 6;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_Em_Cota_Unica_Complementar_Cujo_Valor_Da_Parcela_For_Inferior_Ao_Minimo_Do_Criterio_Retornar_Sucesso()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_Complementar_Cuja_A_Data_De_Vencimento_Da_Parcela_Ultrapasse_O_Exercicio_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 2;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_De_Reabilitacao_O_Tipo_Da_Anuidade_Deve_Ser_Proporcional_de_Reabilitação()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.AnuidadesProfissionalAtivas.Any(t => t.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Reabilitação));
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_Diferente_De_Integral_E_A_Mesma_Nao_Possuir_Quantidade_De_Duodecimos_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = null;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_Diferente_De_Integral_E_A_Mesma_Nao_Possuir_Data_Solicitação_Retornar_Quebra_De_Regra()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = null;
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Reabilitação;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Uma_Renegociação_De_Anuidade_De_Reabilitacao_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDataSolicitacaoRegistro(Today.AddDays(-150))
                .TendoDescontoPrimeiroRegistro()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPrimeiraAnuidadeEmAberto(ValorAnuidadeSuperior / 2, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(profissional);
            renegociarAnuidadePoco.QuantidadeDeParcelas = 1;
            profissional.AnuidadesProfissional.First().QuantidadeDuodecimo = 1;
            profissional.AnuidadesProfissional.First().DataSolicitacao = new DateTime(Today.Year - 1, 12, 1);
            profissional.AnuidadesProfissional.First().TipoAnuidadeValorID = ETipoAnuidade.Complementar;
            profissional.TitulosAtivos.First().DataColacaoConclusaoCurso = Today.AddDays(-180);
            profissional.TitulosAtivos.First().Processo = ProcessoBuilder.CriarUmNovoProcesso().ComSolicitacao(SolicitacaoBuilder.CriarUmaNovaSolicitacao().ComServicoID(EServicoAnuidadePessoaFisica.Registro.ToInt16()).Criar()).Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.AnuidadesProfissionalAtivas.Any(t => t.TipoAnuidadeValorID == ETipoAnuidade.Complementar));
        }
    }
}