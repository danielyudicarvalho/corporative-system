namespace Test.Logic.Modules.Service.Financeiro.Processo.AI
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public class GeraTituloPJMinimoProcessoAITest : GeraTituloProcessoAITest
    {
        private decimal ValorGrauA => new decimal(219.18);
        private decimal ValorGrauB => new decimal(657.58);
        private decimal ValorGrauC => new decimal(1095.95);
        private decimal ValorGrauD => new decimal(1095.95);
        private decimal ValorGrauE => new decimal(1095.95);

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_TipoCriterioCobrancaMinimoPessoaJuridicaID_Da_Penalidade_Da_Irregularidade_Do_Processo_De_Auto_De_Infração_Não_Esteja_Preenchido_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.Interessados.ToList().ForEach(i => i.CpfCnpj = "47469889000114");
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoPenalidadeValorID = ESituacaoPenalidade.Manter_em_grau_mínimo);
            processoAutoInfracao.IrregularidadeFiscalizada.Penalidade.TipoCriterioCobrancaMinimoPessoaJuridicaID = null;

            var titulo = _service.Gerar(processoAutoInfracao, _usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_A_Realizada_O_Valor_Do_Título_Deve_Ser_O_Valor_Da_Alinea_A_Mais_A_Atualização_Monetária_Da_Aline_A()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauA, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_A________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauA / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauA + valorAtualizacaoMonetaria, titulo.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_A_Realizada_O_Valor_Da_Guia_Do_Título_Deve_Ser_O_Valor_Da_Alinea_A()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauA, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_A________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauA / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauA, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_A_Realizada_O_Valor_Da_Guia_De_Atualização_Monetária_Do_Título_Deve_Ser_O_Valor_Da_Atualização_Monetária_Da_Aline_A()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauA, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_A________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauA / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAtualizacaoMonetaria, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_B_Realizada_O_Valor_Do_Título_Deve_Ser_O_Valor_Da_Alinea_B_Mais_A_Atualização_Monetária_Da_Aline_B()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauB, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_B________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauB / 3;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauB + valorAtualizacaoMonetaria, titulo.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_B_Realizada_O_Valor_Da_Guia_Do_Título_Deve_Ser_O_Valor_Da_Alinea_B()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauB, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_B________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauB / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauB, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_B_Realizada_O_Valor_Da_Guia_De_Atualização_Monetária_Do_Título_Deve_Ser_O_Valor_Da_Atualização_Monetária_Da_Aline_B()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauB, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_B________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauB / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAtualizacaoMonetaria, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_C_Realizada_O_Valor_Do_Título_Deve_Ser_O_Valor_Da_Alinea_C_Mais_A_Atualização_Monetária_Da_Aline_C()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauC, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_C________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauC / 4;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauC + valorAtualizacaoMonetaria, titulo.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_C_Realizada_O_Valor_Da_Guia_Do_Título_Deve_Ser_O_Valor_Da_Alinea_C()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauC, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_C________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauC / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauC, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_C_Realizada_O_Valor_Da_Guia_De_Atualização_Monetária_Do_Título_Deve_Ser_O_Valor_Da_Atualização_Monetária_Da_Aline_C()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauC, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_C________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauC / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAtualizacaoMonetaria, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_D_Realizada_O_Valor_Do_Título_Deve_Ser_O_Valor_Da_Alinea_D_Mais_A_Atualização_Monetária_Da_Aline_D()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauD, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_D________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauD / 5;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauD + valorAtualizacaoMonetaria, titulo.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_D_Realizada_O_Valor_Da_Guia_Do_Título_Deve_Ser_O_Valor_Da_Alinea_D()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauD, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_D________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauD / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauD, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_D_Realizada_O_Valor_Da_Guia_De_Atualização_Monetária_Do_Título_Deve_Ser_O_Valor_Da_Atualização_Monetária_Da_Aline_D()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauD, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_D________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauD / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAtualizacaoMonetaria, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_E_Realizada_O_Valor_Do_Título_Deve_Ser_O_Valor_Da_Alinea_E_Mais_A_Atualização_Monetária_Da_Aline_E()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauE, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_E________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauE / 6;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauE + valorAtualizacaoMonetaria, titulo.Valor);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_E_Realizada_O_Valor_Da_Guia_Do_Título_Deve_Ser_O_Valor_Da_Alinea_E()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauE, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_E________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauE / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ValorGrauE, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => !g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_De_Alinea_E_Realizada_O_Valor_Da_Guia_De_Atualização_Monetária_Do_Título_Deve_Ser_O_Valor_Da_Atualização_Monetária_Da_Aline_E()
        {
            var criterioCobranca = CriterioCobranca(ValorGrauE, ETipoCriterioCobrancaProcessoAutoInfracao.Processo_AI________PJ________Alínea_E________Grau_Mínimo, ETipoPessoa.JURÍDICA);
            var valorAtualizacaoMonetaria = ValorGrauE / 2;
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(valorAtualizacaoMonetaria);

            var titulo = _service.Gerar(ProcessoAutoInfracaoValido(), _usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAtualizacaoMonetaria, titulo.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.EhAtualizacaoMonetaria).Sum(g => g.Valor));
        }
    }
}