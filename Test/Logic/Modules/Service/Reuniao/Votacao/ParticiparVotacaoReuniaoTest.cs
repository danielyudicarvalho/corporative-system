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

    public partial class ReuniaoServiceTest
    {
        private readonly Guid _codigoParticipanteParticipaVotacaoReuniao = Guid.NewGuid();

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Iniciada_Ou_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_A_Reunião_Esteja_Com_A_Situação_Iniciada_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.SituacaoValorID = ESituacaoReuniao.INICIADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_A_Reunião_Esteja_Com_A_Situação_Em_Votação_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_A_Reunião_Possua_Item_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.Itens.First().SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_O_Participante_Não_Exista_Na_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaParticiparVotacaoReuniao());

            var reuniao = _service.ParticiparVotacao(Guid.NewGuid(), Guid.NewGuid(), true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_O_Participante_Informado_Seja_Efetivo_E_Possua_Suplente_Que_Participa_Da_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.ParticipantesAtivos.First(p => p.Efetivo != null).AcaoValorID = EAcaoParticipanteReuniao.Vota;
            reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao).AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_O_Participante_Informado_Seja_Suplente_E_Possua_Efetivo_Que_Participa_Da_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.ParticipantesAtivos.First(p => p.Efetivo != null).AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao).AcaoValorID = EAcaoParticipanteReuniao.Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), reuniao.ParticipantesAtivos.First(p => p.Efetivo != null).Codigo, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_O_Participante_Informado_Seja_Suplente_Sem_Efetivo_E_A_Reunião_Possua_Qtd_De_Suplentes_Que_Votão_Identica_A_Qtd_De_Efetivos_Que_Não_Votam_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).Efetivo = null;
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).ReuniaoParticipanteEfetivoID = null;
            reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao).AcaoValorID = EAcaoParticipanteReuniao.Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).Codigo, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_O_Participante_Informado_Seja_Efetivo_E_A_Reunião_Possua_Qtd_De_Suplentes_Que_Votão_Maior_Que_A_Qtd_De_Efetivos_Que_Não_Votam_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).AcaoValorID = EAcaoParticipanteReuniao.Vota;
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).Efetivo = null;
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).ReuniaoParticipanteEfetivoID = null;
            reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao).AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_O_Participante_Informado_Seja_Suplente_Sem_Efetivo_E_A_Reunião_Possua_Qtd_De_Suplentes_Que_Votão_Menor_A_Qtd_De_Efetivos_Que_Não_Votam_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).Efetivo = null;
            reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).ReuniaoParticipanteEfetivoID = null;
            reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao).AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), reuniao.ParticipantesAtivos.First(p => !p.EhEfetivo).Codigo, true, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Em_Que_O_Participante_Informado_Esteja_Presidindo_A_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaParticiparVotacaoReuniao();
            reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao).AcaoValorID = EAcaoParticipanteReuniao.Preside;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaParticiparVotacaoReuniao());

            var reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Realizada_O_Participante_Marcado_Para_Participar_Da_Votação_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaParticiparVotacaoReuniao());

            var reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, true, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Any(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao && p.AcaoValorID == EAcaoParticipanteReuniao.Vota));
        }

        [Test]
        public void Dado_Participar_Da_Votação_Reunião_Realizada_O_Participante_Desmarcado_De_Participar_Da_Votação_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaParticiparVotacaoReuniao());

            var reuniao = _service.ParticiparVotacao(Guid.NewGuid(), _codigoParticipanteParticipaVotacaoReuniao, false, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Any(p => p.Codigo == _codigoParticipanteParticipaVotacaoReuniao && p.AcaoValorID == EAcaoParticipanteReuniao.Não_Vota));
        }

        private Reuniao ReuniaoValidaParaParticiparVotacaoReuniao()
        {
            var participanteEfetivo = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(200)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComCodigo(_codigoParticipanteParticipaVotacaoReuniao)
                .ComAcao(EAcaoParticipanteReuniao.Não_Vota)
                .SendoEfetivo()
                .Criar();
            var participanteSuplente = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(100)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComCodigo(Guid.NewGuid())
                .ComEfetivo(participanteEfetivo)
                .ComAcao(EAcaoParticipanteReuniao.Não_Vota)
                .Criar();
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(10)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();

            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .AdicionarParticipante(participanteEfetivo)
                .AdicionarParticipante(participanteSuplente)
                .AdicionarItem(item)
                .Criar();
        }
    }
}