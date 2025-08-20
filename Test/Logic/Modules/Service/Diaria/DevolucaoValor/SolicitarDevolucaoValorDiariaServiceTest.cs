namespace Test.Logic.Modules.Service.Diaria.DevolucaoValor
{
    using Builders.Diaria;
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Prestacao;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DevolucaoValorDiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.SolicitarDevolucaoValor(Guid.NewGuid(), SolicitacaoDevolucaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Em_Que_A_Situação_Seja_Rejeitada_E_O_Motivo_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarDevolucaoValores();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            solicitacao = _service.SolicitarDevolucaoValor(solicitacao.Id, SolicitacaoDevolucaoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Solicitação_De_Devolução_De_Valor_Pendente()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarDevolucaoValores();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoSolicitacaoDevolucaoValor());

            solicitacao = _service.SolicitarDevolucaoValor(solicitacao.Id, SolicitacaoDevolucaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DevolucaoDeValoresPendentes.Any());
        }

        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Solicitação_De_Devolução_Valida()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarDevolucaoValores();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoSolicitacaoDevolucaoValor());

            solicitacao = _service.SolicitarDevolucaoValor(solicitacao.Id, SolicitacaoDevolucaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.DevolucaoValorValida);
        }

        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Realizada_Em_Que_A_Solicitação_De_Diária_Possua_Prestação_De_Conta_Valida_Com_Análise_Com_Motivo_De_Devolução_De_Valores_A_Solicitação_De_Devolução_Valida_Deve_Possuir_O_Campo_Preenchido()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarDevolucaoValores();
            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID((int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES)
                .Criar();
            var analise = DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComDiariaPrestacaoContaAnaliseID(10)
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA)
                .AdicionarMotivo(motivo)
                .Criar();
            var prestacaoConta = DiariaPrestacaoContaBuilder
                .CriarUmaNovaPrestacaoDeContas()
                .ComDiariaPrestacaoContaID(10)
                .ComSituacaoValorID(ESituacaoDiariaPrestacaoConta.ATIVA)
                .AdicionarAnalise(analise)
                .ComAnaliseValida(analise)
                .Criar();
            solicitacao.PrestacaoContaValida = prestacaoConta;
            solicitacao.PrestacoesDeConta.Add(prestacaoConta);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoSolicitacaoDevolucaoValor());

            solicitacao = _service.SolicitarDevolucaoValor(solicitacao.Id, SolicitacaoDevolucaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DevolucaoValorValida.DiariaPrestacaoContaAnaliseID.HasValue);
            Assert.AreEqual(analise.DiariaPrestacaoContaAnaliseID, solicitacao.DevolucaoValorValida.DiariaPrestacaoContaAnaliseID);
            Assert.AreEqual(analise, solicitacao.DevolucaoValorValida.PrestacaoContaAnalise);
        }

        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Realizada_Em_Que_A_Solicitação_De_Diária_Possua_Prestação_De_Conta_Valida_Com_Anexo_De_Devolução_De_Valor_A_Solicitação_De_Devolução_Valida_Deve_Possuir_Item_Pendente()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarDevolucaoValores();
            var analise = DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA)
                .PossuindoComprovanteDeDevolucaoDeValor()
                .Criar();
            var prestacaoConta = DiariaPrestacaoContaBuilder
                .CriarUmaNovaPrestacaoDeContas()
                .ComSituacaoValorID(ESituacaoDiariaPrestacaoConta.ATIVA)
                .AdicionarAnalise(analise)
                .ComAnaliseValida(analise)
                .Criar();
            solicitacao.PrestacaoContaValida = prestacaoConta;
            solicitacao.PrestacoesDeConta.Add(prestacaoConta);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoSolicitacaoDevolucaoValor());

            solicitacao = _service.SolicitarDevolucaoValor(solicitacao.Id, SolicitacaoDevolucaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DevolucaoValorValida.Itens.Any(i => i.SituacaoValorID == ESituacaoDiariaDevolucaoValorItem.PENDENTE));
        }

        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Realizada_Em_Que_A_Solicitação_De_Diária_Possua_Prestação_De_Conta_Valida_Com_Anexo_De_Devolução_De_Valor_A_Situação_Da_Solicitação_De_Devolução_Valida_Deve_Ser_Aguardando_Análise()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarDevolucaoValores();
            var analise = DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA)
                .PossuindoComprovanteDeDevolucaoDeValor()
                .Criar();
            var prestacaoConta = DiariaPrestacaoContaBuilder
                .CriarUmaNovaPrestacaoDeContas()
                .ComSituacaoValorID(ESituacaoDiariaPrestacaoConta.ATIVA)
                .AdicionarAnalise(analise)
                .ComAnaliseValida(analise)
                .Criar();
            solicitacao.PrestacaoContaValida = prestacaoConta;
            solicitacao.PrestacoesDeConta.Add(prestacaoConta);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoSolicitacaoDevolucaoValor());

            solicitacao = _service.SolicitarDevolucaoValor(solicitacao.Id, SolicitacaoDevolucaoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES, solicitacao.DevolucaoValorValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Solicitar_Devolução_De_Valor_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Solicitação_De_Devolução_Valida_Com_Os_Valores_Informados_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaSolicitarDevolucaoValores();
            var solicitacaoDevolucaoTela = SolicitacaoDevolucaoTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoSolicitacaoDevolucaoValor());

            solicitacao = _service.SolicitarDevolucaoValor(solicitacao.Id, solicitacaoDevolucaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoDevolucaoTela.Valor, solicitacao.DevolucaoValorValida.Valor);
            Assert.AreEqual(solicitacaoDevolucaoTela.DiariaMotivoDevolucaoID, solicitacao.DevolucaoValorValida.DiariaMotivoDevolucaoID);
            Assert.AreEqual(solicitacaoDevolucaoTela.Justificativa, solicitacao.DevolucaoValorValida.Justificativa);
            Assert.AreEqual(solicitacaoDevolucaoTela.PrazoDevolucao, solicitacao.DevolucaoValorValida.PrazoDevolucao);
        }

        private DiariaDevolucaoValor SolicitacaoDevolucaoTela()
        {
            return DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComDiariaMotivoDevolucaoID(10)
                .ComJustificativa("Justificativa")
                .ComValor(10)
                .ComPrazoDevolucao(Today.AddDays(2))
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaSolicitarDevolucaoValores()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS)
                .Criar();
        }
        private DiariaMotivo MotivoSolicitacaoDevolucaoValor()
        {
            return DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
        }
    }
}