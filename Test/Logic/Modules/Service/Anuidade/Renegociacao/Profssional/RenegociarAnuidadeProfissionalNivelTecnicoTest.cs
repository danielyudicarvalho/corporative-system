namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Profssional
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public class RenegociarAnuidadeProfissionalNivelTecnicoTest : BaseRenegociacaoProfissionalTest
    {
        [Test]
        public void Dado_Profissional_Com_Desconto_90_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeTecnico, PorcentagemMulta), PorcentagemDesconto90PorCento);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComDataInicioDesconto(DateTime.Today)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Sem_Desconto_90_Porcento_Com_Um_Exercício_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Sem_Desconto_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeTecnico, PorcentagemMulta);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Com_Desconto_90_Porcento_No_Exercício_Corrente_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Com_Desconto_No_Exercício_Corrente_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico);
            var valorAnuidadeComMulta = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeTecnico, PorcentagemMulta);
            var valorAnuidade = decimal.Round(valorAnuidadeComMulta + CalcularERetornarValorComPorcentagemDesconto(valorAnuidadeComMulta, PorcentagemDesconto90PorCento), 2);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComDataInicioDesconto(DataPrimeiroDiaAbril)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Sem_Desconto_90_Porcento_Com_Dois_Exercícios_Em_Aberto_Deve_Gerar_Renegociacao_Com_20_Porcento_De_Multa_Apos_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico);
            var valorAnuidade = decimal.Round(CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeTecnico, PorcentagemMulta) * 2, 2);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.AreEqual(anuidade.Valor, valorAnuidade, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Renegociar_Anuidade_Em_Cota_Unica__Profissional_Sem_Desconto_90_Porcento_Com_Três_Exercícios_Em_Aberto_Deve_Gerar_renegociacao()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(profissional), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        /*
        [Test]
        public void Ao_Renegociar_Anuidade_Em_Mais_De_Uma_Parcela_Profissional_Sem_Desconto_90_Porcento_Com_Três_Exercícios_Em_Aberto_Não_Deve_Gerar_renegociacao()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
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
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComEnderecoDeCorrespondencia()
                .ComTituloTecnicoDefinitivoValido()
                .ComTrêsAnuidadesEmAberto(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            var view = RenegociarAnuidadePoco(profissional);
            view.QuantidadeDeParcelas = 2;

            var anuidade = RenegociacaoAnuidadeService.GerarRenegociacao(view, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }
    }
}