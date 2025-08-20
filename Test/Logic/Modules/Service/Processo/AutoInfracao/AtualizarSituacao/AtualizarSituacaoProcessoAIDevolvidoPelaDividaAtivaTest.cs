namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Administracao;
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Devolvido_Pela_Dívida_Ativa_E_Não_Tenha_Informado_A_Justificativa_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Devolvido_Pela_Dívida_Ativa_E_Não_Tenha_Informado_O_Motivo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Devolvido_Pela_Dívida_Ativa_E_Tenha_Informado_Um_Motivo_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Devolvido_Pela_Dívida_Ativa_E_Tenha_Informado_Um_Motivo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var processoMotivo = ProcessoMotivoDevolvidoPelaDividaAtiva();
            processoMotivo.SituacaoValorID = ESituacao.CANCELADO;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Devolvido_Pela_Dívida_Ativa_E_Tenha_Informado_Um_Motivo_Que_Não_Pertença_A_Mesma_Situação_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var processoMotivo = ProcessoMotivoDevolvidoPelaDividaAtiva();
            processoMotivo.SituacoesProcessoAI.Clear();
            processoMotivo.SituacoesProcessoAI.Add(new Valor((int)ESituacaoProcessoAutoInfracao.ARQUIVADO, ESituacaoProcessoAutoInfracao.ARQUIVADO.Descricao(), 0));
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Processo_Administrativo_Deve_Ser_Recebido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAutoInfracao.ProcessoAdministrativo.UsuarioRecebimentoAtualID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Campo_Justificativa_Deve_Estar_Preenchido_E_Deve_Corresponder_A_Justificativa_Informada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
            Assert.AreEqual(situacaoTela.Justificativa, processoAutoInfracao.Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Campo_ProcessoMotivoID_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Campo_ProcessoMotivoID_Deve_Corresponder_Ao_ProcessoMotivoID_Informado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.ProcessoMotivoID, situacaoTela.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Campo_Justificativa_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Ser_A_Justificativa_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Historicos.Last().Justificativa));
            Assert.AreEqual(processoAutoInfracao.Justificativa, processoAutoInfracao.Historicos.Last().Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Ser_O_ProcessoMotivoID_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Historicos.Last().ProcessoMotivoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.ProcessoMotivoID, processoAutoInfracao.Historicos.Last().ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Histórico_Do_ProcessoAdm_Deve_Possuir_O_Campo_AcaoValorID_Como_Atualizar_Andamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAdministrativo.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAdministrativo.Atualizar_o_Andamento));
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Campo_Descricao_Do_Histórico_De_Atualizar_Andamento_Do_ProcessoAdm_Deve_Ser_A_Justificativa_Do_Processo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAdministrativo.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAdministrativo.Atualizar_o_Andamento));
            Assert.AreEqual(processoAutoInfracao.Justificativa, processoAutoInfracao.ProcessoAdministrativo.Historicos.Last(h => h.AcaoValorID == EAcaoProcessoAdministrativo.Atualizar_o_Andamento).Descricao);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Devolvido_Pela_Dívida_Ativa_O_Campo_AreAtualID_Do_ProcessoAdm_Deve_Ser_A_Área_Do_Departamento_De_Assessoria_Técnica()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoDevolvidoDividaAtiva();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoDevolvidoPelaDividaAtiva());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _tramitarProcessoAdministrativoService.Setup(_ => _.Tramitar(It.IsAny<ProcessoAdmTramitar>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoTramitadoComAtualizacaoAndamento(processoAutoInfracao.ProcessoAdministrativo, (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, situacaoTela.ProcessoMotivoID ?? 0, situacaoTela.Justificativa));
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoRecebido());

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA, (EArea)processoAutoInfracao.ProcessoAdministrativo.AreaAtualID);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValidoDevolvidoDividaAtiva()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.Clear();
            processoAutoInfracao.ProcessoAIJulgamentoValido = null;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = null;
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA;
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao(EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA.Descricao())
                .ComAreaID((int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA)
                .Criar();
            processoAutoInfracao.ProcessoAdministrativo.AreaAtual = areaAtual;
            processoAutoInfracao.ProcessoAdministrativo.AreaAtualID = areaAtual.AreaID;
            return processoAutoInfracao;
        }
        private ProcessoMotivo ProcessoMotivoDevolvidoPelaDividaAtiva()
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativoRecebido()
        {
            var processoAdministrativo = ProcessoAutoInfracaoValido().ProcessoAdministrativo;
            processoAdministrativo.UsuarioRecebimentoAtualID = _usuarioLogado.UsuarioID;
            return processoAdministrativo;
        }
    }
}