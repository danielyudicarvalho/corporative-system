namespace Test.Logic.Modules.Service.Diaria.Prestacao
{
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Prestacao;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.PrestacaoConta;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Commons.Util;
    using Test.Logic.Builders.Diaria;

    [TestFixture]
    public partial class PrestacaoContaDiariaTest
    {
        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.Analisar(Guid.NewGuid(), AnaliseDeferidaTela(),null, nomeBanco, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Em_Que_A_Situação_Seja_Rejeitada_E_O_Motivo_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseRejeitadaTela(), null, nomeBanco, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseDeferidaTela(), anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.PrestacaoContaValida.Analises.Any());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseDeferidaTela(), anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.PrestacaoContaValida.AnaliseValida);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida_Com_As_Informações_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseDeferidaTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, analise, anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA, solicitacao.PrestacaoContaValida.AnaliseValida.SituacaoValorID);
            Assert.AreEqual(analise.Observacao, solicitacao.PrestacaoContaValida.AnaliseValida.Observacao);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Finalizada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseDeferidaTela(), anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.FINALIZADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Com_Situação_Finalizada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseDeferidaTela(), anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.FINALIZADA));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_O_Relatorio_Da_Viagem_Deve_Ser_Anexado_Ao_Processo_ADM()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseDeferidaTela(), anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            documentoProcessoAdmService.Verify(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(),It.IsAny<string>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_E_A_Solicitação_De_Diária_Possua_Devolução_De_Valor_Ativa_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_DEVOLUÇÃO_DE_VALORES()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var devolucaoValor = DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComSituacao(ESituacaoDiariaDevolucaoValor.PENDENTE)
                .Criar();
            solicitacao.DevolucaoDeValores.Add(devolucaoValor);
            solicitacao.DevolucaoValorValida = devolucaoValor;
            var situacaoOriginal = solicitacao.SituacaoValorID;
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseDeferidaTela(), anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES, solicitacao.SituacaoValorID);

        }
        
        [Test]
        public void Ao_Analisar_Prestação_De_Conta_Que_Seja_Rejeitada_Somente_Com_O_Motivo_Solicitar_Devolucao_De_Valores_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_DEVOLUÇÃO_DE_VALORES_E_A_Prestacao_De_Contas_Deve_Ser_Finalizada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();

            var analise = DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComJustificativa("Justificativa")
                .ComObservacao("Observação")
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA)
                .AdicionarMotivo(DiariaMotivoBuilder.CriarUmaNovaDiariaMotivo()
                    .ComDiariaMotivoID(EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES.ToInt32())
                    .Criar())
                .Criar();

            _motivoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES.ToInt32())
                .ComDescricao(EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES.Descricao())
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar());

            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, analise, anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES, solicitacao.SituacaoValorID); 
            Assert.AreEqual(ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA, solicitacao.PrestacaoContaValida.AnaliseValida.SituacaoValorID);
        }
        
        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Deferida_E_A_Solicitação_De_Diária_Possua_Bloqueio_Ativo_De_Prestação_De_Contas_O_Mesmo_Deve_Ser_Finalizado()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var bloqueio = DiariaSolicitacaoBloqueioBuilder
                .CriarUmaNovaDiariaSolicitacaoBloqueio()
                .ComMotivoBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas)
                .ComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO)
                .Criar();
            solicitacao.Bloqueios.Add(bloqueio);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, AnaliseDeferidaTela(), anexoRelatorio, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.FINALIZADO && b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise.Motivos.First);

            solicitacao = _service.Analisar(solicitacao.Id, analise, null, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.PrestacaoContaValida.Analises.Any());
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise.Motivos.First);

            solicitacao = _service.Analisar(solicitacao.Id, analise, null, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.PrestacaoContaValida.AnaliseValida);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Sem_Motivo_De_Devolução_De_Valor_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Prestação_De_Contas_Rejeitada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise.Motivos.First);

            solicitacao = _service.Analisar(solicitacao.Id, analise, null, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Sem_Motivo_De_Devolução_De_Valor_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Com_Situação_Prestação_De_Contas_Rejeitada()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise.Motivos.First);

            solicitacao = _service.Analisar(solicitacao.Id, analise, null, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Com_Motivo_De_Devolução_De_Valor_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Prestação_De_Contas_Rejeitada_Com_Devolução_De_Valores()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            var motivoDevolucaoValor = new DiariaMotivo { DiariaMotivoID = (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES };
            analise.Motivos.Add(motivoDevolucaoValor);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise.Motivos.First).Returns(motivoDevolucaoValor);

            solicitacao = _service.Analisar(solicitacao.Id, analise, null, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_Com_Motivo_De_Devolução_De_Valor_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Com_Situação_Prestação_De_Contas_Rejeitada_Com_Devolução_De_Valores()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            var motivoDevolucaoValor = new DiariaMotivo { DiariaMotivoID = (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES };
            analise.Motivos.Add(motivoDevolucaoValor);
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise.Motivos.First).Returns(motivoDevolucaoValor);

            solicitacao = _service.Analisar(solicitacao.Id, analise, null, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES));
        }

        [Test]
        public void Dado_Analisar_Prestação_De_Conta_Realizada_Em_Que_A_Situação_Seja_Rejeitada_A_Prestação_De_Conta_Da_Solicitação_De_Diária_Deve_Possuir_Análise_Válida_Com_As_Informações_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarPrestacaoConta();
            var analise = AnaliseRejeitadaTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(analise.Motivos.First);

            solicitacao = _service.Analisar(solicitacao.Id, analise, null, nomeBanco, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA, solicitacao.PrestacaoContaValida.AnaliseValida.SituacaoValorID);
            Assert.AreEqual(analise.Observacao, solicitacao.PrestacaoContaValida.AnaliseValida.Observacao);
            Assert.AreEqual(analise.Justificativa, solicitacao.PrestacaoContaValida.AnaliseValida.Justificativa);
            Assert.True(analise.Motivos.All(m => solicitacao.PrestacaoContaValida.AnaliseValida.Motivos.Any(motivo => motivo.DiariaMotivoID == m.DiariaMotivoID)));
        }

        private DiariaPrestacaoContaAnalise AnaliseDeferidaTela()
        {
            return DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA)
                .ComObservacao("Observação")
                .Criar();
        }
        private DiariaPrestacaoContaAnalise AnaliseRejeitadaTela()
        {
            return DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComJustificativa("Justificativa")
                .ComObservacao("Observação")
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.REJEITADA)
                .AdicionarMotivo(new DiariaMotivo { DiariaMotivoID = 1 })
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaAnalisarPrestacaoConta()
        {
            var prestacaoConta = DiariaPrestacaoContaBuilder
                .CriarUmaNovaPrestacaoDeContas()
                .ComDiariaPrestacaoContaID(1)
                .ComSituacaoValorID(ESituacaoDiariaPrestacaoConta.ATIVA)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS)
                .AdicionarPrestacaoConta(prestacaoConta)
                .ComPrestacaoContaValida(prestacaoConta)
                .Criar();

            prestacaoConta.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}