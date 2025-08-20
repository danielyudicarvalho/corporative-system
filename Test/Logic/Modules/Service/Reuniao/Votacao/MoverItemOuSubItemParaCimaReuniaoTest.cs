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

    [TestFixture]
    public partial class ReuniaoServiceTest
    {
        private readonly Guid _codigoReuniaoMoverItemOuSubItem = Guid.NewGuid();
        private const int _reuniaoItemMoverParaCimaID = 2;
        private const int _reuniaoItemPaiID = 3;
        private const int _reuniaoSubitemMoverParaCimaID = 20;

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Reunião_Não_Esteja_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Reunião_Não_Possua_O_Item_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Clear();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Reunião_Possua_Item_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Last(x => x.ReuniaoItemID != _reuniaoItemMoverParaCimaID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Reunião_Possua_Item_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Last(x => x.ReuniaoItemID != _reuniaoItemMoverParaCimaID).SituacaoValorID = ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Em_Que_O_Item_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Em_Que_O_Item_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, reuniao.Itens.Min(x => x.ReuniaoItemID), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Em_Que_O_Item_Anterior_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoItemMoverParaCimaID).SituacaoValorID = ESituacaoReuniaoItem.EXCLUÍDO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Do_Item_Movido_Deve_Ser_A_Ordem_Do_Item_Anterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoItemMoverParaCimaID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Item_Movido_Deve_Ser_A_Ordem_Completa_Do_Item_Anterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoItemMoverParaCimaID).Ordem;
            var ordemCompletaItemAnterior = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoItemMoverParaCimaID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).Ordem);
            Assert.AreEqual(ordemCompletaItemAnterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Item_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Do_Item_Anterior_Deve_Ser_A_Ordem_Do_Item_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemAnteriorID = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoItemMoverParaCimaID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Item_Anterior_Deve_Ser_A_Ordem_Completa_Do_Item_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemAnteriorID = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoItemMoverParaCimaID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).Ordem;
            var ordemCompletaItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaCimaID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Item_Anterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemAnteriorID = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoItemMoverParaCimaID).ReuniaoItemID;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Em_Que_A_Reunião_Não_Possua_O_Subitem_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Clear();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Em_Que_O_Subitem_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).SituacaoValorID = ESituacaoReuniaoItem.PEDIDO_VISTAS;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Em_Que_O_Subitem_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, reuniao.Itens.Where(x => x.ReuniaoItemPaiID == _reuniaoItemPaiID).Min(x => x.ReuniaoItemID), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Do_Subitem_Movido_Deve_Ser_A_Ordem_Do_Subitem_Anterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoSubitemMoverParaCimaID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Movido_Deve_Ser_A_Ordem_Completa_Do_Subitem_Anterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoSubitemMoverParaCimaID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).Ordem;
            var ordemCompletaItemAnterior = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoSubitemMoverParaCimaID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).Ordem);
            Assert.AreEqual(ordemCompletaItemAnterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Subitem_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Do_Subitem_Anterior_Deve_Ser_A_Ordem_Do_Subitem_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemAnteriorID = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoSubitemMoverParaCimaID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Anterior_Deve_Ser_A_Ordem_Completa_Do_Subitem_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemAnteriorID = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoSubitemMoverParaCimaID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).Ordem;
            var ordemCompletaItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaCimaID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Subitem_Anterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemAnteriorID = reuniao.Itens.Last(x => x.ReuniaoItemID < _reuniaoSubitemMoverParaCimaID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).ReuniaoItemID;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaCima(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemAnteriorID).DataAtualizacao.Value.Date);
        }

        private Reuniao ReuniaoValidaParaMoverItemOuSubItem()
        {
            var item1 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(1)
                .ComOrdem(1)
                .ComOrdemCompleta("1")
                .ComNivel(1)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            var item2 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(_reuniaoItemMoverParaCimaID)
                .ComOrdem(2)
                .ComOrdemCompleta("2")
                .ComNivel(1)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            var subitem1 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(10)
                .ComReuniaoItemPaiID(_reuniaoItemPaiID)
                .ComOrdem(1)
                .ComOrdemCompleta("3.1")
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            var subitem2 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(_reuniaoSubitemMoverParaCimaID)
                .ComReuniaoItemPaiID(_reuniaoItemPaiID)
                .ComOrdem(2)
                .ComOrdemCompleta("3.2")
                .ComNivel(2)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            var subitem3 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(30)
                .ComReuniaoItemPaiID(_reuniaoItemPaiID)
                .ComOrdem(3)
                .ComOrdemCompleta("3.3")
                .ComNivel(2)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            var item3 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(_reuniaoItemPaiID)
                .ComOrdem(3)
                .ComOrdemCompleta("3")
                .ComNivel(1)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .AdicionarItemFilho(subitem1)
                .AdicionarItemFilho(subitem2)
                .AdicionarItemFilho(subitem3)
                .Criar();
            subitem1.ItemPai = item3;
            subitem1.ReuniaoItemPaiID = item3.ReuniaoItemID;
            subitem2.ItemPai = item3;
            subitem2.ReuniaoItemPaiID = item3.ReuniaoItemID;
            subitem3.ItemPai = item3;
            subitem3.ReuniaoItemPaiID = item3.ReuniaoItemID;
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComCodigo(_codigoReuniaoMoverItemOuSubItem)
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .AdicionarItem(item1)
                .AdicionarItem(item2)
                .AdicionarItem(item3)
                .AdicionarItem(subitem1)
                .AdicionarItem(subitem2)
                .AdicionarItem(subitem3)
                .Criar();
        }
    }
}