namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Alterar_Situação_Da_Diária_Em_Que_A_Solicitação_De_Diária_Não_Existam_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.AlterarSituacao(AlterarSituacaoReanaliseTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_A_Justificativa_Da_Solicitação_De_Diária_Deve_Estar_Preenchida_E_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var alterarSituacaoReanaliseTela = AlterarSituacaoReanaliseTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoAlterarSituacao());

            solicitacao = _service.AlterarSituacao(alterarSituacaoReanaliseTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(solicitacao.JustificativaRejeicaoCorrecao));
            Assert.AreEqual(alterarSituacaoReanaliseTela.JustificativaRejeicaoCorrecao, solicitacao.JustificativaRejeicaoCorrecao);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_O_Motivo_Da_Solicitação_De_Diária_Deve_Estar_Preenchido_E_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var alterarSituacaoReanaliseTela = AlterarSituacaoReanaliseTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoAlterarSituacao());

            solicitacao = _service.AlterarSituacao(alterarSituacaoReanaliseTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DiariaMotivoID.HasValue);
            Assert.AreEqual(alterarSituacaoReanaliseTela.DiariaMotivoID, solicitacao.DiariaMotivoID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Reanálise()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoAlterarSituacao());

            solicitacao = _service.AlterarSituacao(AlterarSituacaoReanaliseTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.REANÁLISE, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Reanálise_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var alterarSituacaoReanaliseTela = AlterarSituacaoReanaliseTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoAlterarSituacao());

            solicitacao = _service.AlterarSituacao(alterarSituacaoReanaliseTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação
                && h.SituacaoValorID == ESituacaoDiariaSolicitacao.REANÁLISE
                && h.DiariaMotivoID == alterarSituacaoReanaliseTela.DiariaMotivoID
                && h.JustificativaRejeicaoCorrecao == alterarSituacaoReanaliseTela.JustificativaRejeicaoCorrecao));
        }

        [Test]
        public void Dado_Alterar_Situação_Realizado_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Validos()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoAlterarSituacao());

            solicitacao = _service.AlterarSituacao(AlterarSituacaoReanaliseTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Documentação_Recebida_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Documentação_Recebida()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA)
                .Criar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.AlterarSituacao(alterarSituacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Documentação_Recebida_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA)
                .Criar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.AlterarSituacao(alterarSituacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.DOCUMENTAÇÃO_RECEBIDA));
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Autorizada_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Autorizada()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AUTORIZADA)
                .Criar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.AlterarSituacao(alterarSituacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AUTORIZADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Autorizada_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AUTORIZADA)
                .Criar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.AlterarSituacao(alterarSituacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AUTORIZADA));
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Aguardando_Documentação_Realizada_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Documentação()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AUTORIZADA;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO)
                .Criar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.AlterarSituacao(alterarSituacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Alterar_Situação_Para_Aguardando_Documentação_Realizada_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AUTORIZADA;
            var alterarSituacaoTela = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO)
                .Criar();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.AlterarSituacao(alterarSituacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && h.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_DOCUMENTAÇÃO));
        }

        private DiariaSolicitacao AlterarSituacaoReanaliseTela()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComJustificativaRejeicaoCorrecao("Justificativa")
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaSolicitacao.REANÁLISE)
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaAlterarSituacao()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES)
                .Criar();
        }
        private DiariaMotivo MotivoAlterarSituacao()
        {
            return DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
        }
    }
}