namespace Test.Logic.Modules.Service.Reuniao.Votacao
{
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoServiceTest
    {
        private const int _reuniaoItemMoverParaBaixoID = 2;
        private const int _reuniaoSubitemMoverParaBaixoID = 20;

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Reunião_Não_Esteja_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.SituacaoValorID = ESituacaoReuniao.INICIADA;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Reunião_Não_Possua_O_Item_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Clear();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Reunião_Possua_Item_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Last(x => x.ReuniaoItemID != _reuniaoItemMoverParaBaixoID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Reunião_Possua_Item_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Last(x => x.ReuniaoItemID != _reuniaoItemMoverParaBaixoID).SituacaoValorID = ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Em_Que_O_Item_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Em_Que_O_Item_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, reuniao.Itens.Max(x => x.ReuniaoItemID), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Em_Que_O_Item_Posterior_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoItemMoverParaBaixoID).SituacaoValorID = ESituacaoReuniaoItem.EXCLUÍDO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Do_Item_Movido_Deve_Ser_A_Ordem_Do_Item_Posterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoItemMoverParaBaixoID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Item_Movido_Deve_Ser_A_Ordem_Completa_Do_Item_Posterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoItemMoverParaBaixoID).Ordem;
            var ordemCompletaItemPosterior = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoItemMoverParaBaixoID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).Ordem);
            Assert.AreEqual(ordemCompletaItemPosterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Item_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Do_Item_Posterior_Deve_Ser_A_Ordem_Do_Item_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemPosteriorID = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoItemMoverParaBaixoID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Item_Posterior_Deve_Ser_A_Ordem_Completa_Do_Item_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemPosteriorID = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoItemMoverParaBaixoID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).Ordem;
            var ordemCompletaItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoItemMoverParaBaixoID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Item_Posterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemPosteriorID = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoItemMoverParaBaixoID).ReuniaoItemID;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Em_Que_A_Reunião_Não_Possua_O_Subitem_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.Clear();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Em_Que_O_Subitem_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Em_Que_O_Subitem_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, reuniao.Itens.Where(x => x.ReuniaoItemPaiID == _reuniaoItemPaiID).Max(x => x.ReuniaoItemID), _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Do_Subitem_Movido_Deve_Ser_A_Ordem_Do_Subitem_Posterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoSubitemMoverParaBaixoID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Movido_Deve_Ser_A_Ordem_Completa_Do_Subitem_Posterior()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoSubitemMoverParaBaixoID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).Ordem;
            var ordemCompletaItemPosterior = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoSubitemMoverParaBaixoID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).Ordem);
            Assert.AreEqual(ordemCompletaItemPosterior, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Subitem_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Do_Subitem_Posterior_Deve_Ser_A_Ordem_Do_Subitem_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemPosteriorID = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoSubitemMoverParaBaixoID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).Ordem;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Posterior_Deve_Ser_A_Ordem_Completa_Do_Subitem_Movido()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemPosteriorID = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoSubitemMoverParaBaixoID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).ReuniaoItemID;
            var ordemItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).Ordem;
            var ordemCompletaItemMovido = reuniao.Itens.First(x => x.ReuniaoItemID == _reuniaoSubitemMoverParaBaixoID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Subitem_Posterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var reuniao = ReuniaoValidaParaMoverItemOuSubItem();
            var reuniaoItemPosteriorID = reuniao.Itens.First(x => x.ReuniaoItemID > _reuniaoSubitemMoverParaBaixoID && x.ReuniaoItemPaiID == _reuniaoItemPaiID).ReuniaoItemID;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.MoverItemOuSubitemParaBaixo(_codigoReuniaoMoverItemOuSubItem, _reuniaoSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(x => x.ReuniaoItemID == reuniaoItemPosteriorID).DataAtualizacao.Value.Date);
        }
    }
}