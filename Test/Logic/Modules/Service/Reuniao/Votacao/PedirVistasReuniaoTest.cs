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
        const int _reuniaoItemPedirVistasID = 10;
        readonly Guid _codigoParticipantePedirVistas = Guid.NewGuid();

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.PedirVistas(Guid.NewGuid(), _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_O_Item_Ou_Subitem_Não_Exista_Na_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.Itens.Clear();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_A_Reunião_Possua_Item_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemPedirVistasID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_A_Reunião_Possua_Item_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemPedirVistasID).SituacaoValorID = ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_O_Item_Ou_Subitem_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_O_Item_Ou_Subitem_Possua_Filhos_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            var itemFilho = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(100)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).Filhos.Add(itemFilho);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_O_Participante_Não_Exista_Na_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.Participantes.Clear();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_O_Participante_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.Participantes.First(i => i.Codigo == _codigoParticipantePedirVistas).SituacaoValorID = ESituacaoReuniaoParticipante.CANCELADO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Em_Que_O_Participante_Não_Participe_Da_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaPedirVistas();
            reuniao.Participantes.First(i => i.Codigo == _codigoParticipantePedirVistas).AcaoValorID = EAcaoParticipanteReuniao.Não_Vota;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.PedirVistas(reuniao.Codigo, _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaPedirVistas());

            var reuniao = _service.PedirVistas(Guid.NewGuid(), _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Pedir_Vistas_Realizado_A_Situação_Do_Item_Ou_Subitem_Deve_Ser_Pedido_De_Vistas()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaPedirVistas());

            var reuniao = _service.PedirVistas(Guid.NewGuid(), _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoItem.PEDIDO_VISTAS, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).SituacaoValorID);
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).Historicos.Any(h => h.SituacaoValorID == ESituacaoReuniaoItem.PEDIDO_VISTAS && h.ParticipantePedidoVistas == reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipantePedirVistas)));
        }

        [Test]
        public void Dado_Pedir_Vistas_Realizado_O_Participante_De_Vistas_Do_Item_Deve_Estar_Preenchido_E_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaPedirVistas());

            var reuniao = _service.PedirVistas(Guid.NewGuid(), _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(reuniao.ParticipantesAtivos.First(p => p.Codigo == _codigoParticipantePedirVistas), reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).ParticipantePedidoVistas);
        }

        [Test]
        public void Dado_Pedir_Vistas_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaPedirVistas());

            var reuniao = _service.PedirVistas(Guid.NewGuid(), _reuniaoItemPedirVistasID, _codigoParticipantePedirVistas, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).DataAtualizacao.HasValue);
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemPedirVistasID).UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaPedirVistas()
        {
            var participante1 = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(10)
                .ComAcao(EAcaoParticipanteReuniao.Vota)
                .ComCodigo(_codigoParticipantePedirVistas)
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
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .ComResumo("Resumo")
                .ComReuniaoItemID(_reuniaoItemPedirVistasID)
                .Criar();
            var item2 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .ComResumo("Resumo")
                .ComReuniaoItemID(155151515)
                .Criar();
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .AdicionarParticipante(participante1)
                .AdicionarParticipante(participanteSuplente1)
                .AdicionarParticipante(participante2)
                .AdicionarParticipante(participanteSuplente2)
                .AdicionarParticipante(participante3)
                .AdicionarParticipante(participantePresidente)
                .AdicionarItem(item)
                .AdicionarItem(item2)
                .Criar();
        }
    }
}