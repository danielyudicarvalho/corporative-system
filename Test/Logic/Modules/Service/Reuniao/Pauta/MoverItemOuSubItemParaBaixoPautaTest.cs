namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoPautaServiceTest
    {
        private const int _reuniaoPautaItemMoverParaBaixoID = 2;
        private const int _reuniaoPautaSubitemMoverParaBaixoID = 20;

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Pauta_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Pauta_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Baixo_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.ReuniaoValida = reuniao;
            pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            pauta.Reunioes.Add(reuniao);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Em_Que_A_Pauta_Não_Possua_O_Item_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.Itens.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Em_Que_O_Item_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).SituacaoValorID = ESituacaoReuniaoPautaItem.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Em_Que_O_Item_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, pauta.Itens.Max(x => x.ReuniaoPautaItemID), _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Do_Item_Movido_Deve_Ser_A_Ordem_Do_Item_Posterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaItemMoverParaBaixoID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Item_Movido_Deve_Ser_A_Ordem_Completa_Do_Item_Posterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaItemMoverParaBaixoID).Ordem;
            var ordemCompletaItemPosterior = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaItemMoverParaBaixoID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).Ordem);
            Assert.AreEqual(ordemCompletaItemPosterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Item_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Do_Item_Posterior_Deve_Ser_A_Ordem_Do_Item_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemPosteriorID = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaItemMoverParaBaixoID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Item_Posterior_Deve_Ser_A_Ordem_Completa_Do_Item_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemPosteriorID = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaItemMoverParaBaixoID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).Ordem;
            var ordemCompletaItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaBaixoID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Item_Posterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemPosteriorID = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaItemMoverParaBaixoID).ReuniaoPautaItemID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Em_Que_A_Pauta_Não_Possua_O_Subitem_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.Itens.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Em_Que_O_Subitem_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).SituacaoValorID = ESituacaoReuniaoPautaItem.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Em_Que_O_Subitem_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, pauta.ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).Max(x => x.ReuniaoPautaItemID), _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Do_Subitem_Movido_Deve_Ser_A_Ordem_Do_Subitem_Posterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaSubitemMoverParaBaixoID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Movido_Deve_Ser_A_Ordem_Completa_Do_Subitem_Posterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemPosterior = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaSubitemMoverParaBaixoID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).Ordem;
            var ordemCompletaItemPosterior = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaSubitemMoverParaBaixoID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemPosterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).Ordem);
            Assert.AreEqual(ordemCompletaItemPosterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Subitem_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Do_Subitem_Posterior_Deve_Ser_A_Ordem_Do_Item_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemPosteriorID = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaSubitemMoverParaBaixoID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Posterior_Deve_Ser_A_Ordem_Completa_Do_Subitem_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemPosteriorID = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaSubitemMoverParaBaixoID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).Ordem;
            var ordemCompletaItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaBaixoID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Baixo_Realizado_Os_Campos_De_Atualização_Do_Subitem_Posterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemPosteriorID = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID > _reuniaoPautaSubitemMoverParaBaixoID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).ReuniaoPautaItemID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaBaixo(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaBaixoID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemPosteriorID).DataAtualizacao.Value.Date);
        }
    }
}