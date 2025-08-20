namespace Test.Logic.Modules.Service.Processo.AutoInfracao.AtualizarSituacao
{
    using Builders.Processo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class AtualizarSituacaoProcessoAutoInfracaoTest
    {
        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Nulidade_E_Não_Tenha_Informado_A_Justificativa_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Nulidade_E_Não_O_Processo_De_Auto_De_Infração_Não_Possua_Julgamento_Válido_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            processoAutoInfracao.Julgamentos.Clear();
            processoAutoInfracao.ProcessoAIJulgamentoValido = null;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = null;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Que_Tenha_Informado_A_Nova_Situação_Do_Processo_Como_Nulidade_E_Não_O_Processo_De_Auto_De_Infração_Não_Possua_Julgamento_Válido_De_Penalidade_Do_Tipo_Nulidade_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Manter_em_grau_mínimo;
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_Justificativa_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_Justificativa_Deve_Corresponder_A_Justificativa_Informada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(processoAutoInfracao.Justificativa));
            Assert.AreEqual(situacaoTela.Justificativa, processoAutoInfracao.Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_ProcessoMotivoID_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_ProcessoMotivoID_Deve_Corresponder_Ao_ProcessoMotivoID_Do_Último_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoMotivoID.HasValue);
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoMotivoID, processoAutoInfracao.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_A_Situação_Do_Processo_Administrativo_Deve_Ser_Nulidade()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAdministrativo.ARQUIVADO, processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_Justificativa_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(ultimoHistorico.Justificativa));
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_Justificativa_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Justificativa_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.Justificativa, ultimoHistorico.Justificativa);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(ultimoHistorico.ProcessoMotivoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Atualização_De_Situação_Realizada_Em_Que_A_Nova_Situação_Do_Processo_De_Auto_De_Infração_Seja_Nulidade_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_O_ProcessoMotivoID_Do_Mesmo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValidoNulidade();
            var situacaoTela = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComJustificativa("Teste")
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoNulidade);

            processoAutoInfracao = _service.AtualizarSituacao(situacaoTela, _usuarioLogado);
            var ultimoHistorico = processoAutoInfracao.Historicos.Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoMotivoID, ultimoHistorico.ProcessoMotivoID);
        }

        private ProcessoAdministrativo ProcessoAdministrativoNulidade()
        {
            var processoAdministrativo = ProcessoAutoInfracaoValidoNulidade().ProcessoAdministrativo;
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            processoAdministrativo.ProcessoMotivoID = ProcessoAutoInfracaoValidoNulidade().ProcessoAIJulgamentoValido.ProcessoMotivoID;
            return processoAdministrativo;
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValidoNulidade()
        {
            var processoMotivo = ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(15963)
                .ComDescricao("Motivo Nulidade")
                .AdicionarSituacaoProcessoAutoInfracao(ESituacaoProcessoAutoInfracao.NULIDADE)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(julgamento =>
            {
                julgamento.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;
                julgamento.ProcessoMotivo = processoMotivo;
                julgamento.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            });
            return processoAutoInfracao;
        }
    }
}