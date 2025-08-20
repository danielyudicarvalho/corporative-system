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
        public void Dado_Iniciar_Verificação_De_Quórum_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Verificação_De_Quórum_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Iniciada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVerificacaoQuorum();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Verificação_De_Quórum_Em_Que_Não_Possua_Quantidade_De_Quórum_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVerificacaoQuorum();
            reuniao.ParticipantesAtivos.ToList().ForEach(participante => participante.AcaoValorID = EAcaoParticipanteReuniao.Não_Vota);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Verificação_De_Quórum_Em_Que_Não_Possua_Presidente_Da_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVerificacaoQuorum();
            reuniao.ParticipantesAtivos.Where(p => p.AcaoValorID == EAcaoParticipanteReuniao.Preside).ToList().ForEach(participante => participante.AcaoValorID = EAcaoParticipanteReuniao.Vota);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Verificação_De_Quórum_Em_Que_Possua_Suplente_E_Seu_Efetivo_Marcados_Para_Participar_Da_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaIniciarVerificacaoQuorum();
            reuniao.ParticipantesAtivos.First().Efetivo = reuniao.ParticipantesAtivos.Last();
            reuniao.ParticipantesAtivos.First().ReuniaoParticipanteEfetivoID = reuniao.ParticipantesAtivos.First().Efetivo.ReuniaoParticipanteID;
            reuniao.ParticipantesAtivos.ToList().ForEach(participante => participante.AcaoValorID = EAcaoParticipanteReuniao.Vota);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Verificação_De_Quórum_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVerificacaoQuorum());

            var reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Iniciar_Verificação_De_Quórum_Realizada_A_Situação_Da_Reunião_Deve_Ser_Aguardando_Verificação_De_Quórum()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVerificacaoQuorum());

            var reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM, reuniao.SituacaoValorID);
            Assert.True(reuniao.Situacoes.Any(s => s.SituacaoValorID == ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM));
        }

        [Test]
        public void Dado_Iniciar_Verificação_De_Quórum_Realizada_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaIniciarVerificacaoQuorum());

            var reuniao = _service.IniciarVerificacaoQuorum(Guid.NewGuid(), _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.DataAtualizacao.HasValue);
            Assert.True(reuniao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaIniciarVerificacaoQuorum()
        {
            var participante1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(10)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participanteSuplente1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(11)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComEfetivo(participante1)
                .ComAcao(EAcaoParticipanteReuniao.Não_Vota)
                .Criar();
            var participante2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(20)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participanteSuplente2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(21)
                .ComCodigo(Guid.NewGuid())
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComEfetivo(participante2)
                .ComAcao(EAcaoParticipanteReuniao.Não_Vota)
                .Criar();
            var participante3 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(30)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            var participantePresidente = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(40)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .SendoEfetivo()
                .Criar();
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComQuantidadeQuorum(2)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participanteSuplente1)
                .AdicionarParticipante(participante2)
                .AdicionarParticipante(participanteSuplente2)
                .AdicionarParticipante(participante3)
                .AdicionarParticipante(participantePresidente)
                .Criar();
        }
    }
}