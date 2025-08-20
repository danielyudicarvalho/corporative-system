namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoServiceTest
    {
        const int _reuniaoItemRemoverPedidoVistasID = 10;

        [Test]
        public void Dado_Remover_Pedido_Vistas_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.RemoverPedidoVistas(Guid.NewGuid(), _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverPedidoVistas();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverPedidoVistas(reuniao.Codigo, _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Em_Que_O_Item_Ou_Subitem_Não_Exista_Na_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverPedidoVistas();
            reuniao.Itens.Clear();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverPedidoVistas(reuniao.Codigo, _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Em_Que_A_Reunião_Possua_Item_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverPedidoVistas();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemRemoverPedidoVistasID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverPedidoVistas(reuniao.Codigo, _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Em_Que_A_Reunião_Possua_Item_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverPedidoVistas();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemRemoverPedidoVistasID).SituacaoValorID = ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverPedidoVistas(reuniao.Codigo, _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Em_Que_O_Item_Ou_Subitem_Não_Esteja_Com_A_Situação_Pedido_Vistas_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverPedidoVistas();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverPedidoVistas(reuniao.Codigo, _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaRemoverPedidoVistas());

            var reuniao = _service.RemoverPedidoVistas(Guid.NewGuid(), _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Realizado_A_Situação_Do_Item_Ou_Subitem_Deve_Ser_Ativo()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaRemoverPedidoVistas());

            var reuniao = _service.RemoverPedidoVistas(Guid.NewGuid(), _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoItem.ATIVO, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).SituacaoValorID);
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).Historicos.Any(h => h.SituacaoValorID == ESituacaoReuniaoItem.ATIVO && h.ParticipantePedidoVistas == null));
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Realizado_O_Participante_De_Vistas_Do_Item_Não_Deve_Estar_Preenchido()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaRemoverPedidoVistas());

            var reuniao = _service.RemoverPedidoVistas(Guid.NewGuid(), _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(null, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).ParticipantePedidoVistas);
        }

        [Test]
        public void Dado_Remover_Pedido_Vistas_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaRemoverPedidoVistas());

            var reuniao = _service.RemoverPedidoVistas(Guid.NewGuid(), _reuniaoItemRemoverPedidoVistasID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).DataAtualizacao.HasValue);
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverPedidoVistasID).UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaRemoverPedidoVistas()
        {
            var participante = ReuniaoParticipanteBuilder
                .CriarUmNovoParticipanteReuniao()
                .ComReuniaoParticipanteID(10)
                .SendoEfetivo()
                .Criar();
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComSituacaoValorID(ESituacaoReuniaoItem.PEDIDO_VISTAS)
                .ComResumo("Resumo")
                .ComReuniaoItemID(_reuniaoItemRemoverPedidoVistasID)
                .ComParticipantePedidoVistas(participante)
                .Criar();
            var item2 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .ComResumo("Resumo")
                .ComReuniaoItemID(1587452)
                .Criar();
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .AdicionarItem(item)
                .AdicionarItem(item2)
                .Criar();
        }
    }
}