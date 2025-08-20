namespace Test.Logic.Modules.Service.Financeiro.Processo.AI
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GeraTituloProcessoAITest : BaseGeraTituloProcessoAITest
    {

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_CriterioCobranca_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>()));

            var titulo = _service.Gerar(processoAutoInfracao, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_CriterioCobranca_Não_Possua_Valor_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(0, ETipoCriterioCobrancaProcessoAutoInfracao.Atualização_Monetária_Sobre_Multas_De_Infrações_PF, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.Gerar(processoAutoInfracao, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_CriterioCobranca_Não_Possua_AcrescimoDescrescimo_De_Atualização_monetária_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Atualização_Monetária_Sobre_Multas_De_Infrações_PF, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Remove(criterioCobranca.AcrescimosDecrescimos.FirstOrDefault(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária));
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.Gerar(processoAutoInfracao, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_AcrescimoDescrescimo_De_Atualização_monetária_Não_Possua_Critério_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Atualização_Monetária_Sobre_Multas_De_Infrações_PF, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária).ToList().ForEach(ad =>
            {
                ad.CriterioID = null;
                ad.Criterio = null;
            });
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.Gerar(processoAutoInfracao, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_AcrescimoDescrescimo_De_Atualização_monetária_Não_Possua_NaturezaFinanceira_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Atualização_Monetária_Sobre_Multas_De_Infrações_PF, ETipoPessoa.FÍSICA);
            criterioCobranca.AcrescimosDecrescimos.Where(ad => ad.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Atualização_monetária).ToList().ForEach(ad =>
            {
                ad.NaturezaFinanceiraID = null;
                ad.NaturezaFinanceira = null;
            });
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);

            var titulo = _service.Gerar(processoAutoInfracao, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_O_Titulo_Financeiro_E_A_Atualizacao_Monetaria_For_Negativa_O_Valor_Do_Titulo_Deve_Ser_Igual_Ao_Valor_Do_Criterio_Cobranca()
        {
            var valorInpc = -3.50m;
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorInpc);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioCobranca.Valor, titulo.Valor);
        }

        [Test]
        public void Ao_Gerar_O_Titulo_Financeiro_E_A_Atualizacao_Monetaria_For_Positivo_O_Valor_Do_Titulo_Deve_Ser_A_Soma_Da_Atualizacao_Monetaria_Com_Ao_Valor_Do_Criterio_Cobranca()
        {
            var valorInpc = 3.50m;
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorInpc);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioCobranca.Valor + valorInpc, titulo.Valor);
        }


        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_SituaçãoValorID_Do_Título_Deve_Ser_Ativo()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTitulo.ATIVO, titulo.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_MensagemBoleto_Do_Título_Deve_Ser_O_Número_Do_Protocolo()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var mensagemBoleto = $"Protocolo {processoAutoInfracao.ProcessoAdministrativo.NumeroProtocolo}";
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(mensagemBoleto, titulo.MensagemBoleto);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_DataVencimento_Do_Título_Deve_Corresponder_Ao_Dia_De_Hoje_Mais_30_Dias()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(Today.AddDays(30), titulo.DataVencimento);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_TipoCriterioCobrancaID_Do_Título_Deve_Corresponder_Ao_TipoCriterioCobrancaID_Do_CriterioCobranca()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(criterioCobranca.TipoCriterioCobrancaID, titulo.TipoCriterioCobrancaID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Título_Deve_Possuir_Guias_Ativas()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Any());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Título_Deve_Possuir_Duas_Guias_Ativas()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(2, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Count());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Título_Deve_Possuir_Uma_Guia_De_Atualização_Monetária_E_Outra_Do_Critério_Do_Processo()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(1, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Count(g => g.EhAtualizacaoMonetaria));
            Assert.AreEqual(1, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Count(g => !g.EhAtualizacaoMonetaria));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Título_Não_Deve_Possuir_Boleto()
        {
            var criterioCobranca = CriterioCobranca(100, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PF________Alínea_A________Grau_Máximo, ETipoPessoa.FÍSICA);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(criterioCobranca.Valor.Value / 2);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).All(g => !g.BoletoID.HasValue));
        }
    }
}