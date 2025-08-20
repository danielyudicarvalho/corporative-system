namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Processo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        private readonly int _processoMotivoIDArquivamento = 10;

        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Arquivado_E_Não_Tenha_Informado_A_Justificativa_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Arquivado_E_Não_Tenha_Informado_O_Motivo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Arquivado_E_Tenha_Informado_Um_Motivo_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Arquivado_E_Tenha_Informado_Um_Motivo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.CANCELADO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Arquivado_E_Tenha_Informado_Um_Motivo_Que_Não_Pertença_A_Mesma_Situação_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_Justificativa_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_Justificativa_Deve_Corresponder_A_Justificativa_Informada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
            Assert.AreEqual(processoAutoInfracao.Justificativa, situacaoTela.Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_ProcessoMotivoID_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_ProcessoMotivoID_Deve_Corresponder_Ao_ProcessoMotivoID_Informado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.ProcessoMotivoID, situacaoTela.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_A_Situação_Do_Processo_Administrativo_Deve_Ser_Arquivado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID, ESituacaoProcessoAdministrativo.ARQUIVADO);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_Justificativa_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(ultimoHistorico.Justificativa));
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_Justificativa_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Justificativa_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.Justificativa, processoAutoInfracao.Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoHistorico.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Arquivado_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_O_ProcessoMotivoID_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarAcaoProcessoAdministrativo(EAcaoProcessoAdministrativo.Arquivar)
                .Criar();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .ComProcessoMotivoID(_processoMotivoIDArquivamento)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.ProcessoMotivoID, processoAutoInfracao.ProcessoMotivoID);
        }

        private ProcessoAdministrativo ProcessoAdministrativoArquivado()
        {
            var processoAdministrativo = ProcessoAutoInfracaoValido().ProcessoAdministrativo;
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            processoAdministrativo.ProcessoMotivoID = _processoMotivoIDArquivamento;
            return processoAdministrativo;
        }
    }
}