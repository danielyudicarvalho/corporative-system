namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        [Test]
        public void Dado_Encerrar_Verificação_De_Quórum_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.EncerrarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Verificação_De_Quórum_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Aguardando_Verificação_De_Quórum_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEncerrarVerificacaoQuorum();
            reuniao.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Verificação_De_Quórum_Em_Que_Não_Tenha_Atingido_A_Quantidade_Mínima_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEncerrarVerificacaoQuorum();
            reuniao.ParticipantesAtivos.ToList().ForEach(participante => participante.SituacaoQuorumValorID = null);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Verificação_De_Quórum_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVerificacaoQuorum());

            var reuniao = _service.EncerrarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Encerrar_Verificação_De_Quórum_Realizada_A_Situação_Da_Reunião_Deve_Ser_EM_ANDAMENTO()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVerificacaoQuorum());

            var reuniao = _service.EncerrarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniao.EM_ANDAMENTO, reuniao.SituacaoValorID);
            Assert.True(reuniao.Situacoes.Any(s => s.SituacaoValorID == ESituacaoReuniao.EM_ANDAMENTO));
        }

        [Test]
        public void Dado_Encerrar_Verificação_De_Quórum_Realizada_Em_Que_O_Participante_Esteja_Marcado_Para_Votar_E_Não_Tenha_Confirmado_Presença_No_Quórum_A_Situação_Do_Quórum_Do_Participante_Deve_Ser_Não_Participou()
        {
            var reuniao = ReuniaoValidaParaEncerrarVerificacaoQuorum();
            var codigoParticipante = reuniao.ParticipantesAtivos.FirstOrDefault(p => p.AcaoValorID == EAcaoParticipanteReuniao.Vota && !p.SituacaoQuorumValorID.HasValue)?.Codigo;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EncerrarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoQuorumParticipante.NÃO_PARTICIPOU, reuniao.ParticipantesAtivos.FirstOrDefault(p => p.Codigo == codigoParticipante)?.SituacaoQuorumValorID);
        }

        [Test]
        public void Dado_Encerrar_Verificação_De_Quórum_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEncerrarVerificacaoQuorum());

            var reuniao = _service.EncerrarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.DataAtualizacao.HasValue);
            Assert.True(reuniao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaEncerrarVerificacaoQuorum()
        {
            var participante1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(10)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComSituacaoQuorum(ESituacaoQuorumParticipante.PRESENTE)
                .SendoEfetivo()
                .Criar();
            var participanteSuplente1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(11)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComEfetivo(participante1)
                .Criar();
            var participante2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(20)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComSituacaoQuorum(ESituacaoQuorumParticipante.PRESENTE)
                .SendoEfetivo()
                .Criar();
            var participanteSuplente2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(21)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComEfetivo(participante2)
                .Criar();
            var participante3 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(30)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComSituacaoQuorum(ESituacaoQuorumParticipante.PRESENTE)
                .SendoEfetivo()
                .Criar();
            var participante4 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(40)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participantePresidente = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(50)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM)
                .ComQuantidadeQuorum(3)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participanteSuplente1)
                .AdicionarParticipante(participante2)
                .AdicionarParticipante(participanteSuplente2)
                .AdicionarParticipante(participante3)
                .AdicionarParticipante(participante4)
                .AdicionarParticipante(participantePresidente)
                .Criar();
        }
    }
}