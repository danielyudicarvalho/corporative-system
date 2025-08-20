namespace Test.Logic.Modules.Service.Financeiro.Boleto
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarSegundaViaBoletoServiceTest
    {
        [Test]
        public void Dada_Geração_2ª_Via_De_Anuidade_Em_Que_Possua_Cobrança_De_Anuidade_Com_Situação_Encaminhar_Para_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            var exercicio = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComExercicio(Today.Year)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var cobrancaAnuidade = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .AdicionarExercicio(exercicio)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(boleto.Guias.First().Titulo.Pessoa as PessoaFisica)
                .AdicionarAnuidadeCobranca(cobrancaAnuidade)
                .Criar();
            boleto.Guias.First().Titulo.Pessoa = profissionalSistema;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_2ª_Via_De_Anuidade_Em_Que_Dívida_Ativa_Valida_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.CADIN)
                .Criar();
            var dividaAtivaAnuidade = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtiva(dividaAtiva)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(Today.Year)
                .AdicionarDividaAtivaAnuidade(dividaAtivaAnuidade)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarAnuidade(anuidade)
                .AdicionarPessoaFisica(boleto.Guias.First().Titulo.Pessoa as PessoaFisica)
                .Criar();
            boleto.Guias.First().Titulo.Pessoa = profissionalSistema;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_2ª_Via_De_Anuidade_Em_Que_A_Mesma_Seja_Integral_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(Today.Year)
                .Criar();
            boleto.Guias.First().Titulo.AnuidadesProfissional.Add(anuidade);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_2ª_Via_De_Anuidade_Em_Que_A_Mesma_Seja_Proporcional_E_Não_Seja_Do_Exercício_Corrente_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior;
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(Today.Year - 1)
                .Criar();
            boleto.Guias.First().Titulo.AnuidadesProfissional.Add(anuidade);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_2ª_Via_De_Anuidade_Em_Que_A_Mesma_Seja_Primeira_Anuidade_Parcelada_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TotalParcelas = 2;
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Primeira_Anuidade)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(Today.Year)
                .Criar();
            boleto.Guias.First().Titulo.AnuidadesProfissional.Add(anuidade);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_2ª_Via_De_Anuidade_Em_Que_A_Mesma_Seja_Proporcional_De_Reabilitação_Parcelada_Deve_Retornar_Quebra_De_Regra()
        {
            var boleto = BoletoValidoParaSegundaVia();
            boleto.Guias.First().CriterioCobranca.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TipoCriterioCobrancaID = (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior;
            boleto.Guias.First().Titulo.TotalParcelas = 2;
            var anuidade = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Proporcional_de_Reabilitação)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(Today.Year)
                .Criar();
            boleto.Guias.First().Titulo.AnuidadesProfissional.Add(anuidade);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(boleto);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(boleto.Guias.First(g => !g.EhINPC).CriterioCobranca.QuantidadeDiasAVencer));
            _feriadoRepository.Setup(_ => _.EhDiaUtil(It.IsAny<DateTime>())).Returns(true);
            _criterioRepository.Setup(x => x.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca(boleto.Guias.First().CriterioCobranca.ETipoCriterioCobranca));

            var novoBoleto = _service.GerarSegundaVia(boleto.BoletoID, _usuarioLogado);

            Assert.False(novoBoleto.EhValido, novoBoleto.ObterMensagensPorExtenso());
        }
    }
}