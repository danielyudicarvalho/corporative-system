namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Reanálise_E_Não_Tenha_Informado_A_Justificativa_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Reanálise_E_Não_Tenha_Informado_O_Motivo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Reanálise_E_Tenha_Informado_Um_Motivo_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Reanálise_E_Tenha_Informado_Um_Motivo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var processoMotivo = ProcessoMotivoReanalise();
            processoMotivo.SituacaoValorID = ESituacao.CANCELADO;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Reanálise_E_Tenha_Informado_Um_Motivo_Que_Não_Pertença_A_Mesma_Situação_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var processoMotivo = ProcessoMotivoReanalise();
            processoMotivo.SituacoesProcessoAI.Clear();
            processoMotivo.SituacoesProcessoAI.Add(new Valor((int)ESituacaoProcessoAutoInfracao.ARQUIVADO, ESituacaoProcessoAutoInfracao.ARQUIVADO.Descricao(), 0));
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Reanálise_E_O_Processo_Não_Tenha_Julgamento_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            processoAutoInfracao.Julgamentos.Clear();
            processoAutoInfracao.ProcessoAIJulgamentoValido = null;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Reanálise_E_O_Processo_Só_Tenha_Julgamento_Com_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_Justificativa_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_Justificativa_Deve_Corresponder_A_Justificativa_Informada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
            Assert.AreEqual(processoAutoInfracao.Justificativa, situacaoTela.Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_ProcessoMotivoID_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_ProcessoMotivoID_Deve_Corresponder_Ao_ProcessoMotivoID_Informado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.ProcessoMotivoID, situacaoTela.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_Justificativa_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(ultimoHistorico.Justificativa));
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_Justificativa_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Justificativa_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.Justificativa, processoAutoInfracao.Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoHistorico.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_O_ProcessoMotivoID_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.ProcessoMotivoID, processoAutoInfracao.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_A_Situação_Do_Último_Julgamento_Deve_Ser_Cancelado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.Julgamentos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoJulgamento.SituacaoValorID, ESituacaoProcessoAIJulgamento.CANCELADO);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_DataAtualizacao_Do_Último_Julgamento_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.Julgamentos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoJulgamento.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_DataAtualizacao_Do_Último_Julgamento_Deve_Corresponder_ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoJulgamento = processoAutoInfracao.Julgamentos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoJulgamento.DataAtualizacao.HasValue);
            Assert.AreEqual(ultimoJulgamento.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_AcaoValorID_Do_Último_Histórico_Do_ProcessoAdm_Deve_Ser_Atualizar_O_Andamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.ProcessoAdministrativo.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.AcaoValorID, EAcaoProcessoAdministrativo.Atualizar_o_Andamento);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Reanálise_O_Campo_Descricao_Do_Último_Histórico_Do_ProcessoAdm_Deve_Ser_A_Justificativa_Do_Processo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoReanalise();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .ComProcessoMotivoID(1)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoReanalise());
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAndamentoAtualizado(situacaoTela.Justificativa));

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.ProcessoAdministrativo.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ultimoHistorico.Descricao, processoAutoInfracao.Justificativa);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValidoReanalise()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var proximaInstanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Instância")
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CREA___MS)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .ComProximaInstanciaJulgadora(proximaInstanciaJulgadora)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAdmDocumento(processoAdmDocumento)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.Clear();
            processoAutoInfracao.ProcessoAIJulgamentoValido = null;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = null;
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            processoAutoInfracao.Julgamentos.Add(julgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = julgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = julgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }
        private ProcessoMotivo ProcessoMotivoReanalise()
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Motivo")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.REANÁLISE)
                .Criar();
        }
    }
}