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
        private readonly Guid _codigoParticipantePresidirReuniao = Guid.NewGuid();

        [Test]
        public void Dado_Presidir_Reunião_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Iniciada_Ou_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaInformarPresidenteReuniao();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Em_Que_A_Reunião_Esteja_Com_A_Situação_Iniciada_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaInformarPresidenteReuniao();
            reuniao.SituacaoValorID = ESituacaoReuniao.INICIADA;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Em_Que_A_Reunião_Esteja_Com_A_Situação_Em_Andamento_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaInformarPresidenteReuniao();
            reuniao.SituacaoValorID = ESituacaoReuniao.EM_ANDAMENTO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Em_Que_A_Reunião_Possua_Item_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaInformarPresidenteReuniao();
            reuniao.Itens.First().SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Em_Que_O_Participante_Não_Exista_Na_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInformarPresidenteReuniao());

            var reuniao = _service.PresidirReuniao(Guid.NewGuid(), Guid.NewGuid(), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Em_Que_O_Participante_Esteja_Participando_Da_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaInformarPresidenteReuniao();
            reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipantePresidirReuniao).AcaoValorID = EAcaoParticipanteReuniao.Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInformarPresidenteReuniao());

            var reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Presidir_Reunião_Realizada_O_Participante_Marcado_Para_Presidir_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInformarPresidenteReuniao());

            var reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Any(p => p.Codigo == _codigoParticipantePresidirReuniao && p.AcaoValorID == EAcaoParticipanteReuniao.Preside));
        }

        [Test]
        public void Dado_Presidir_Reunião_Realizada_Os_Participante_Diferente_Do_Informado_Pelo_Usuário_Devem_Estar_Marcados_Para_Não_Presidir()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInformarPresidenteReuniao());

            var reuniao = _service.PresidirReuniao(Guid.NewGuid(), _codigoParticipantePresidirReuniao, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.ParticipantesAtivos.Where(p => p.Codigo != _codigoParticipantePresidirReuniao).All(p => p.AcaoValorID != EAcaoParticipanteReuniao.Preside));
        }

        private Reuniao ReuniaoValidaParaInformarPresidenteReuniao()
        {
            var participante = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(100)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComCodigo(_codigoParticipantePresidirReuniao)
                .ComAcao(EAcaoParticipanteReuniao.Não_Vota)
                .SendoEfetivo()
                .Criar();
            var participante2 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(200)
                .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                .ComCodigo(Guid.NewGuid())
                .ComAcao(EAcaoParticipanteReuniao.Preside)
                .SendoEfetivo()
                .Criar();
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(10)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();

            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .AdicionarParticipante(participante)
                .AdicionarParticipante(participante2)
                .AdicionarItem(item)
                .Criar();
        }
    }
}