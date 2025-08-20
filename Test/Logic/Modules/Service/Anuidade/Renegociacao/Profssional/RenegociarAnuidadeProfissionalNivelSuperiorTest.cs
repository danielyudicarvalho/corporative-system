namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Profssional
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class RenegociarAnuidadeProfissionalNivelSuperiorTest : BaseRenegociacaoProfissionalTest
    {
        [Test]
        public void Dado_Profissional_Com_Desconto_90_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), PorcentagemMulta);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComDataInicioDesconto(DateTime.Today)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Sem_Desconto_90_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Sem_Desconto_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTituloSuperiorDefinitivoValido()
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Desconto_90_Porcento_No_Exercício_Corrente_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_No_Exercício_Corrente_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);
            var valorAnuidadeComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            var valorComDesconto = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            var valorAnuidade = valorAnuidadeComMulta + CalcularERetornarValorComPorcentagemDeMulta(valorComDesconto, PorcentagemMulta);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComDataInicioDesconto(DataPrimeiroDiaAbril)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Sem_Desconto_90_Porcento_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);
            var valorAnuidade = decimal.Round(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta) * 2, 2);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Unica_Sem_Desconto_90_Porcento_Com_Três_Exercícios_Em_Aberto_Deve_Gerar_renegociacao()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        /*
        [Test]
        public void Ao_Renegociar_Anuidade_Em_Mais_De_Uma_Parcela_Profissional_Sem_Desconto_90_Porcento_Com_Três_Exercícios_Em_Aberto_Não_Deve_Gerar_renegociacao()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var view = RenegociarAnuidadePoco(profissional);
            view.QuantidadeDeParcelas = 2;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
        */

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Mais_De_Uma_Parcela_Profissional_Sem_Desconto_90_Porcento_Com_Mais_De_Dois_Exercícios_Em_Aberto_Deve_Gerar_renegociacao()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var view = RenegociarAnuidadePoco(profissional);
            view.QuantidadeDeParcelas = 3;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        /*
        [Test]
        public void Dado_Profissional_Com_Desconto_90_Porcento_No_Exercício_Corrente_Com_Três_Exercícios_Em_Aberto_Deve_Gerar_renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_No_Exercício_Corrente_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);
            decimal valorAnuidadeComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta);
            decimal valorComDesconto = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90Porcento);
            decimal valorAnuidade = valorAnuidadeComMulta * 2 + CalcularERetornarValorComPorcentagemDeMulta(valorComDesconto, PorcentagemMulta);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComDataInicioDesconto(DataPrimeiroDiaAbril)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondecia()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(profissional, RenegociarAnuidadePoco, DataPrimeiroDiaAbril);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Sem_Desconto_90_Porcento_Com_Três_Exercícios_Em_Aberto_Deve_Gerar_renegociacao_Com_20_Porcento_De_Multa_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior);
            decimal valorAnuidade = decimal.Round(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeSuperior, PorcentagemMulta) * 3, 2);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondecia()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(profissional, RenegociarAnuidadePoco, DataPrimeiroDiaAbril);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }
        */
    }
}