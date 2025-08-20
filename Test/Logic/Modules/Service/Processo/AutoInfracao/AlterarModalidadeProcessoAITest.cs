namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AlterarModalidadeProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processoAutoInfracao = _service.AlterarModalidade(ProcessoAutoInfracaoModalidadeTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_A_Situação_Do_Processo_Adm_Do_Processo_De_Auto_De_Infração_Não_Seja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AlterarModalidade(ProcessoAutoInfracaoModalidadeTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_A_Nova_Modalidade_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            processoAutoInfracaoTela.ModalidadeValorID = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_O_Processo_De_Auto_De_Infração_Já_Possua_Modalidae_Informada_E_O_Motivo_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ModalidadeValorID = EModalidadeCurso.QUÍMICA;
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            processoAutoInfracaoTela.ProcessoMotivoModalidadeID = null;
            processoAutoInfracaoTela.JustificativaModalidade = "Justificativa";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_O_Processo_De_Auto_De_Infração_Já_Possua_Modalidae_Informada_E_O_Motivo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ModalidadeValorID = EModalidadeCurso.QUÍMICA;
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            var motivo = ProcessoMotivoModalidade();
            motivo.SituacaoValorID = ESituacao.CANCELADO;
            processoAutoInfracaoTela.ProcessoMotivoModalidadeID = motivo.ProcessoMotivoID;
            processoAutoInfracaoTela.JustificativaModalidade = "Justificativa";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_O_Processo_De_Auto_De_Infração_Já_Possua_Modalidae_Informada_E_O_Motivo_Não_Seja_De_Ação_De_Processo_De_Auto_De_Infração_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ModalidadeValorID = EModalidadeCurso.QUÍMICA;
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            var motivo = ProcessoMotivoModalidade();
            motivo.AcoesProcessoAI.Clear();
            processoAutoInfracaoTela.ProcessoMotivoModalidadeID = motivo.ProcessoMotivoID;
            processoAutoInfracaoTela.JustificativaModalidade = "Justificativa";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_O_Processo_De_Auto_De_Infração_Já_Possua_Modalidae_Informada_E_A_Justificativa_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ModalidadeValorID = EModalidadeCurso.QUÍMICA;
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            processoAutoInfracaoTela.ProcessoMotivoModalidadeID = 10;
            processoAutoInfracaoTela.JustificativaModalidade = null;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoModalidade());

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Em_Que_O_Processo_De_Auto_De_Infração_Já_Possua_Modalidae_Informada_E_A_Nova_Modalidade_Seja_A_Mesma_Do_Processo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ModalidadeValorID = EModalidadeCurso.QUÍMICA;
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            processoAutoInfracaoTela.ModalidadeValorID = processoAutoInfracao.ModalidadeValorID;
            processoAutoInfracaoTela.ProcessoMotivoModalidadeID = 10;
            processoAutoInfracaoTela.JustificativaModalidade = "Justificativa";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Modalidade_Realizada_A_Modalidade_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoModalidade());

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracaoTela.ModalidadeValorID, processoAutoInfracao.ModalidadeValorID);
        }

        [Test]
        public void Dado_Alterar_Modalidade_Realizada_Em_Que_O_Processo_De_Auto_De_Infração_Já_Possua_Modalidae_Informada_A_Justificativa_Da_Modalidade_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ModalidadeValorID = EModalidadeCurso.SEGURANÇA_DO_TRABALHO;
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            var motivo = ProcessoMotivoModalidade();
            processoAutoInfracaoTela.ProcessoMotivoModalidadeID = motivo.ProcessoMotivoID;
            processoAutoInfracaoTela.JustificativaModalidade = "Justificativa";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracaoTela.JustificativaModalidade, processoAutoInfracao.JustificativaModalidade);
        }

        [Test]
        public void Dado_Alterar_Modalidade_Realizada_Em_Que_O_Processo_De_Auto_De_Infração_Já_Possua_Modalidae_Informada_O_Motivo_Da_Modalidade_Do_Processo_De_Auto_De_Infração_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ModalidadeValorID = EModalidadeCurso.SEGURANÇA_DO_TRABALHO;
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            var motivo = ProcessoMotivoModalidade();
            processoAutoInfracaoTela.ProcessoMotivoModalidadeID = motivo.ProcessoMotivoID;
            processoAutoInfracaoTela.JustificativaModalidade = "Justificativa";
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(motivo);

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(motivo.ProcessoMotivoID, processoAutoInfracao.ProcessoMotivoModalidadeID);
        }

        [Test]
        public void Dado_Alterar_Modalidade_Realizada_O_Processo_De_Auto_De_Infração_Deve_Possuir_Histórico_Valido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAutoInfracaoTela = ProcessoAutoInfracaoModalidadeTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoModalidade());

            processoAutoInfracao = _service.AlterarModalidade(processoAutoInfracaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAutoInfracao.Alterar_Modalidade && h.JustificativaModalidade == processoAutoInfracaoTela.JustificativaModalidade && h.ProcessoMotivoModalidadeID == processoAutoInfracaoTela.ProcessoMotivoModalidadeID));
        }

        [Test]
        public void Dado_Alterar_Modalidade_Realizada_Os_Campos_De_Atualização_Do_Processo_De_Auto_De_Infração_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAutoInfracao);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivoModalidade());

            processoAutoInfracao = _service.AlterarModalidade(ProcessoAutoInfracaoModalidadeTela(), _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
            Assert.True(processoAutoInfracao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, processoAutoInfracao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAutoInfracao.UsuarioAtualizacaoID);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoModalidadeTela()
        {
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(10)
                .ComModalidade(EModalidadeCurso.ELETRICISTA)
                .Criar();
        }
        private ProcessoMotivo ProcessoMotivoModalidade()
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(10)
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarAcaoProcessoAutoInfracao(EAcaoProcessoAutoInfracao.Alterar_Modalidade)
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Revel)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.GERADO)
                .Criar();
        }
    }
}