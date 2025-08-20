namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Empresa
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Anuidade.Empresa;
    using Builders.RecuperacaoCredito;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class RenegociarAnuidadeEmpresaTest : BaseRenegociacaoEmpresaTest
    {
        [Test]
        public void Dada_Empresa_Com_Primeira_Anuidade_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadePrimeiraAnuidadeEmAberto(CapitalSocialFaixa7, ExercicioCorrente)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = 10;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = new DateTime(ExercicioCorrente, EMes.MARÇO.ToInt32(), 1);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Renegociacao_Da_Primeira_Anuidade_A_Quantidade_De_Duodecimoes_E_DataSolicitacao_Devem_Estar_Preenchidos()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadePrimeiraAnuidadeEmAberto(CapitalSocialFaixa7, ExercicioCorrente)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = 10;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = new DateTime(ExercicioCorrente, EMes.MARÇO.ToInt32(), 1);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.AnuidadesEmpresaAtivas.Any(x => x.QuantidadeDuodecimo.HasValue && x.DataSolicitacao.HasValue));
        }

        [Test]
        public void Ao_Gerar_Renegociacao_Em_Mais_De_Uma_Parcela_Cujo_Valor_Da_Parcela_For_Menor_Que_O_Valor_Minimo_Retornar_Quebra_De_Regra()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadePrimeiraAnuidadeEmAberto(CapitalSocialFaixa1, ExercicioCorrente)
                .ComUnidadeFederativaCartorioJunta(EUF.SP)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar();
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = 1;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = new DateTime(ExercicioCorrente - 1, EMes.DEZEMBRO.ToInt32(), 1);
            var renegociacaoPoco = RenegociarAnuidadePoco(empresa);
            renegociacaoPoco.QuantidadeDeParcelas = 6;
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociacaoPoco, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Renegociacao_Em_Parcela_Unica_Cujo_Valor_Da_Parcela_For_Menor_Que_O_Valor_Minimo_Retornar_Sucesso()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadePrimeiraAnuidadeEmAberto(CapitalSocialFaixa1, ExercicioCorrente)
                .ComUnidadeFederativaCartorioJunta(EUF.SP)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar();
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = 1;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = new DateTime(ExercicioCorrente - 1, EMes.DEZEMBRO.ToInt32(), 1);
            var renegociacaoPoco = RenegociarAnuidadePoco(empresa);
            renegociacaoPoco.QuantidadeDeParcelas = 1;
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociacaoPoco, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Renegociacao_De_Primeira_Anuidade_E_O_Parcelamento_Ultrapassar_O_Exercicio_Retornar_Quebra_De_Regra()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadePrimeiraAnuidadeEmAberto(CapitalSocialFaixa1, ExercicioCorrente)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar();
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = 3;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = new DateTime(ExercicioCorrente - 1, EMes.SETEMBRO.ToInt32(), 1);
            var renegociacaoPoco = RenegociarAnuidadePoco(empresa);
            renegociacaoPoco.QuantidadeDeParcelas = 4;
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociacaoPoco, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Renegociacao_De_Primeira_Anuidade_E_A_Mesma_Nao_Possuir_Quantidade_De_Duodecimo_Retornar_Quebra_De_Regra()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadePrimeiraAnuidadeEmAberto(CapitalSocialFaixa1, ExercicioCorrente)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar();
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = null;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = new DateTime(ExercicioCorrente - 1, EMes.SETEMBRO.ToInt32(), 1);
            var renegociacaoPoco = RenegociarAnuidadePoco(empresa);
            renegociacaoPoco.QuantidadeDeParcelas = 4;
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociacaoPoco, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Renegociacao_De_Primeira_Anuidade_E_A_Mesma_Nao_Possuir_Data_Da_Solicitacao_Retornar_Quebra_De_Regra()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadePrimeiraAnuidadeEmAberto(CapitalSocialFaixa1, ExercicioCorrente)
                .ComUnidadeFederativaCartorioJunta(EUF.MS)
                .ComCapitalSocial(CapitalSocialFaixa1)
                .Criar();
            empresa.AnuidadesEmpresa.First().QuantidadeDuodecimo = 3;
            empresa.AnuidadesEmpresa.First().DataSolicitacao = null;
            var renegociacaoPoco = RenegociarAnuidadePoco(empresa);
            renegociacaoPoco.QuantidadeDeParcelas = 4;
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociacaoPoco, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Renegociação_Em_Aberto_Não_Deve_Gerar_Nova_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ComAnuidadeRenegociacaoEmAberto(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Unica_Da_Empresa_Com_Mais_De_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTrêsAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        /*
        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Em_Mais_De_Uma_Parcela_Da_Empresa_Com_Mais_De_Dois_Exercícios_Em_Aberto_Não_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTrêsAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var view = RenegociarAnuidadePoco(empresa);
            view.QuantidadeDeParcelas = 3;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
        */

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Em_Mais_De_Uma_Parcela_Da_Empresa_Com_Mais_De_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTrêsAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var view = RenegociarAnuidadePoco(empresa);
            view.QuantidadeDeParcelas = 3;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dada_Empresa_Com_Anuidade_Com_Pagamento_Iniciado_Não_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComPagamentoIniciadoEmAberto(ExercicioGeracaoAnuidade)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Que_So_Tenha_Anuidade_Do_Exercício_Não_Deve_Gerar_Renegociação_Antes_De_01_De_Abril()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataUltimoDiaMarco, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Exercícios_Em_Aberto_Que_Estejam_Na_Cobrança_De_Anuidade_Com_A_Situação_Encaminhar_Para_Dívida_Ativa_Não_Deve_Gerar_Renegociação()
        {
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(147)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .AdicionarAnuidadeCobranca(anuidadeCobranca)
                .Criar();
            empresa.AnuidadesEmpresaValidas.ToList().ForEach(anuidadeEmpresa =>
            {
                var anuidadeCobrancaExercicio = AnuidadeCobrancaExercicioBuilder
                    .CriarUmaNovaAnuidadeCobrancaExercicio()
                    .ComAnuidadeCobrancaID(new Random().Next(100))
                    .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                    .ComExercicio(anuidadeEmpresa.Ano)
                    .Criar();
                anuidadeCobranca.Exercicios.Add(anuidadeCobrancaExercicio);
                anuidadeCobrancaExercicio.AnuidadeCobranca = anuidadeCobranca;
                anuidadeCobrancaExercicio.AnuidadeCobrancaID = anuidadeCobranca.AnuidadeCobrancaID;
            });
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Exercícios_Em_Aberto_Que_Estejam_No_Calendario_De_Recuperação_De_Crédito_Não_Deve_Gerar_Renegociação()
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
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, maiorExercicio)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);
            _recuperacaoCreditoCalendarioRepository.SetupSequence(x => x.ObterCalendarioVigente()).Returns(calendario).Returns((RecuperacaoCreditoCalendario)null);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Exercícios_Em_Aberto_Que_Não_Estejam_No_Calendario_De_Recuperação_De_Crédito_Deve_Gerar_Renegociação()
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
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, maiorExercicio)
                .ComEnderecoDeCorrespondencia()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            _recuperacaoCreditoCalendarioRepository.SetupSequence(x => x.ObterCalendarioVigente()).Returns(calendario).Returns((RecuperacaoCreditoCalendario)null);
            var poco = RenegociarAnuidadePoco(empresa);
            poco.Exercicio = maiorExercicio;
            RepositorioCriterio.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(CriterioPorAno(maiorExercicio)).Returns(CriterioPorAno(maiorExercicio - 1));

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(poco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Com_Exercícios_Quitados_Não_Deve_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeFaixa1)
                .ComSituacao(ESituacaoEmpresaSistema.INATIVA)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Renegociação_Gerada_O_Total_De_Parcelas_Da_Anuidade_Não_Pode_Se_Diferente_Do_Total_Informado_Na_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            var renegociarAnuidadePoco = RenegociarAnuidadePoco(empresa);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociarAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.TotalParcelas, renegociarAnuidadePoco.QuantidadeDeParcelas, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Renegociação_Gerada_Todas_As_Anuidades_Em_Aberto_Anteriores_Ao_Exercício_Renegociado_Devem_Estar_Na_Renegociação()
        {
            var anuidadeEmpresa = new AnuidadeEmpresa();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            var anuidadesASeremRenegociadas = new List<AnuidadeEmpresa>(empresa.ObterAnuidadesASeremRenegociadas(ExercicioGeracaoAnuidade));
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidadeEmpresa.TodasAsAnuidadesAnterioresForamIncuidasNaRenegociacao(anuidade.TitulosOrigem, anuidadesASeremRenegociadas));
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Proporcional_de_Interrupção_Em_Aberto_Não_Deve_Gerar_Renegociação()
        {
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Interrupção)
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(CapitalSocialFaixa7, ExercicioCorrente)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            var anuidadeEmAbertoIntegral = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .Criar();
            anuidadeEmAbertoIntegral.Titulo.AnuidadesEmpresa.Add(anuidadeEmAbertoIntegral);
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .AdicionarAnuidade(anuidadeEmAberto)
                .AdicionarAnuidade(anuidadeEmAbertoIntegral)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Empresa_Com_Anuidade_Proporcional_de_Interrupção_Em_Aberto_De_Exercício_Maior_Que_O_Renegociado_Deve_Gerar_Renegociação()
        {
            var anuidadeEmAberto = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Interrupção)
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(CapitalSocialFaixa7, ExercicioCorrente)
                .Criar();
            anuidadeEmAberto.Titulo.AnuidadesEmpresa.Add(anuidadeEmAberto);
            var anuidadeEmAbertoIntegral = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioCorrente - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .EmAberto(CapitalSocialFaixa7, ExercicioCorrente - 1)
                .Criar();
            anuidadeEmAbertoIntegral.Titulo.AnuidadesEmpresa.Add(anuidadeEmAbertoIntegral);
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .AdicionarAnuidade(anuidadeEmAberto)
                .AdicionarAnuidade(anuidadeEmAbertoIntegral)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.SetupSequence(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(_criterioCobranca).Returns(CriterioPorAno(anuidadeEmAbertoIntegral.Ano));
            var renegociacaoAnuidadePoco = RenegociarAnuidadePoco(empresa);
            renegociacaoAnuidadePoco.Exercicio = anuidadeEmAbertoIntegral.Ano;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(renegociacaoAnuidadePoco, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Unica_Da_Empresa_Que_Possua_Anuidade_Em_Aberto_Do_Exercício_Anterior_Ao_Exercício_Corrente_E_Não_Possua_Anuidade_Do_Exercício_Corrente_Deve_Permitir_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade - 2)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Nao_Consecutivas_Deve_Permitir_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade - 2)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var view = RenegociarAnuidadePoco(empresa);
            view.QuantidadeDeParcelas = 2;

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(view, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Renegociação_Gerada_O_Valor_Da_Anuidade_Não_Pode_Se_Diferente_Da_Somatória_Dos_Valores_Das_Guias()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.OValorDoTituloEIgualASomaDosValoresDasGuiasAtivas(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_A_Renegociacao_Todas_As_Guias_Nao_Devem_Possuir_Boleto()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.GuiasComSituacao(ESituacaoGuia.ATIVO).All(x => x.Boleto == null));
        }

        [Test]
        public void Ao_Gerar_A_Renegociacao_As_Parcelas_Da_Anuidade_Devem_Possuir_Guias_Vinculadas()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.GuiasComSituacao(ESituacaoGuia.ATIVO).All(x => x.Boleto == null));
            Assert.True(anuidade.AnuidadesEmpresaAtivas.All(x => x.ParcelasAtivas.Any(p => p.Guias.Any())));
        }

        [Test]
        public void Dada_Renegociação_Gerada_O_Campo_AcrescimoDecrescimoID_Das_Guias_De_Multa_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Multa()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            var acrescimoMulta = _criterioCobranca.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(_criterioCobranca);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
        }

        private CriterioCobranca CriterioPorAno(int exercicio)
        {
            return CriterioCobrancaBuilder
                 .CriarUmNovoCriterio()
                 .AnuidadeEmpresaSistema(exercicio, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7)
                 .ComQuantidadeMaximaParcelamento(6)
                 .ComAnoReferencia(exercicio)
                 .ComValorMinimoParcela(valorMinimoParcela)
                 .Criar();
        }
    }
}