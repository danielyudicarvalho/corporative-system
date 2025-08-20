namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoPautaServiceTest
    {
        private const int _reuniaoPautaMoverItemOuSubItemID = 1;
        private const int _reuniaoPautaItemMoverParaCimaID = 2;
        private const int _reuniaoPautaItemPaiID = 3;
        private const int _reuniaoPautaSubitemMoverParaCimaID = 20;

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Pauta_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Pauta_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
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

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Ou_Subitem_Para_Cima_Em_Que_A_Pauta_Não_Possua_O_Item_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.Itens.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Em_Que_O_Item_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).SituacaoValorID = ESituacaoReuniaoPautaItem.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Em_Que_O_Item_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, pauta.Itens.Min(x => x.ReuniaoPautaItemID), _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Do_Item_Movido_Deve_Ser_A_Ordem_Do_Item_Anterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = pauta.ItensAtivos.Last(x => x.ReuniaoConfiguradorPautaID.HasValue && x.ReuniaoPautaItemID < _reuniaoPautaItemMoverParaCimaID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Item_Movido_Deve_Ser_A_Ordem_Completa_Do_Item_Anterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = pauta.ItensAtivos.Last(x => x.ReuniaoConfiguradorPautaID.HasValue && x.ReuniaoPautaItemID < _reuniaoPautaItemMoverParaCimaID).Ordem;
            var ordemCompletaItemAnterior = pauta.ItensAtivos.Last(x => x.ReuniaoConfiguradorPautaID.HasValue && x.ReuniaoPautaItemID < _reuniaoPautaItemMoverParaCimaID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).Ordem);
            Assert.AreEqual(ordemCompletaItemAnterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Item_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Do_Item_Anterior_Deve_Ser_A_Ordem_Do_Item_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemAnteriorID = pauta.ItensAtivos.Last(x => x.ReuniaoConfiguradorPautaID.HasValue && x.ReuniaoPautaItemID < _reuniaoPautaItemMoverParaCimaID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Item_Anterior_Deve_Ser_A_Ordem_Completa_Do_Item_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemAnteriorID = pauta.ItensAtivos.Last(x => x.ReuniaoConfiguradorPautaID.HasValue && x.ReuniaoPautaItemID < _reuniaoPautaItemMoverParaCimaID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).Ordem;
            var ordemCompletaItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaItemMoverParaCimaID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Item_Anterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemAnteriorID = pauta.ItensAtivos.Last(x => x.ReuniaoConfiguradorPautaID.HasValue && x.ReuniaoPautaItemID < _reuniaoPautaItemMoverParaCimaID).ReuniaoPautaItemID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Item_Para_Cima_Em_Que_A_Pauta_Não_Possua_O_Item_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.Itens.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaItemMoverParaCimaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Em_Que_O_Subitem_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).SituacaoValorID = ESituacaoReuniaoPautaItem.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaCimaID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Em_Que_O_Subitem_Informado_Já_Seja_A_Menor_Ordem_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, pauta.ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).Min(x => x.ReuniaoPautaItemID), _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Do_Subitem_Movido_Deve_Ser_A_Ordem_Do_Item_Anterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = pauta.ItensAtivos.Last(x => x.ReuniaoPautaItemID < _reuniaoPautaSubitemMoverParaCimaID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Movido_Deve_Ser_A_Ordem_Completa_Do_Subitem_Anterior()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var ordemItemAnterior = pauta.ItensAtivos.Last(x => x.ReuniaoPautaItemID < _reuniaoPautaSubitemMoverParaCimaID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).Ordem;
            var ordemCompletaItemAnterior = pauta.ItensAtivos.Last(x => x.ReuniaoPautaItemID < _reuniaoPautaSubitemMoverParaCimaID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemAnterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).Ordem);
            Assert.AreEqual(ordemCompletaItemAnterior, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Subitem_Movido_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Do_Subitem_Anterior_Deve_Ser_A_Ordem_Do_Item_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemAnteriorID = pauta.ItensAtivos.Last(x => x.ReuniaoPautaItemID < _reuniaoPautaSubitemMoverParaCimaID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).Ordem;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).Ordem);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_A_Nova_Ordem_Completa_Do_Subitem_Anterior_Deve_Ser_A_Ordem_Completa_Do_Subitem_Movido()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemAnteriorID = pauta.ItensAtivos.Last(x => x.ReuniaoPautaItemID < _reuniaoPautaSubitemMoverParaCimaID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).ReuniaoPautaItemID;
            var ordemItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).Ordem;
            var ordemCompletaItemMovido = pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == _reuniaoPautaSubitemMoverParaCimaID).OrdemCompleta;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ordemItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).Ordem);
            Assert.AreEqual(ordemCompletaItemMovido, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).OrdemCompleta);
        }

        [Test]
        public void Dado_Mover_Subitem_Para_Cima_Realizado_Os_Campos_De_Atualização_Do_Subitem_Anterior_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var pauta = PautaValidaParaMoverItemOuSubItem();
            var reuniaoPautaItemAnteriorID = pauta.ItensAtivos.Last(x => x.ReuniaoPautaItemID < _reuniaoPautaSubitemMoverParaCimaID && x.ReuniaoPautaItemPaiID == _reuniaoPautaItemPaiID).ReuniaoPautaItemID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pauta);

            pauta = _service.MoverItemOuSubItemParaCima(_reuniaoPautaMoverItemOuSubItemID, _reuniaoPautaSubitemMoverParaCimaID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).UsuarioAtualizacaoID.HasValue);
            Assert.True(pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == reuniaoPautaItemAnteriorID).DataAtualizacao.Value.Date);
        }

        private ReuniaoPauta PautaValidaParaMoverItemOuSubItem()
        {
            var item1 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(1)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(1)
                .ComOrdemCompleta("1")
                .ComNivel(1)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var item2 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(_reuniaoPautaItemMoverParaCimaID)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(2)
                .ComOrdemCompleta("2")
                .ComNivel(1)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem1 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(10)
                .ComReuniaoPautaItemPaiID(_reuniaoPautaItemPaiID)
                .ComOrdem(1)
                .ComOrdemCompleta("3.1")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem2 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(_reuniaoPautaSubitemMoverParaCimaID)
                .ComReuniaoPautaItemPaiID(_reuniaoPautaItemPaiID)
                .ComOrdem(2)
                .ComNivel(2)
                .ComOrdemCompleta("3.2")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem3 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(30)
                .ComReuniaoPautaItemPaiID(_reuniaoPautaItemPaiID)
                .ComOrdem(3)
                .ComNivel(2)
                .ComOrdemCompleta("3.3")
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var item3 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(_reuniaoPautaItemPaiID)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(3)
                .ComNivel(1)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .AdicionarItemFilho(subItem1)
                .AdicionarItemFilho(subItem2)
                .AdicionarItemFilho(subItem3)
                .Criar();
            subItem1.ItemPai = item3;
            subItem1.ReuniaoPautaItemPaiID = item3.ReuniaoPautaItemID;
            subItem2.ItemPai = item3;
            subItem2.ReuniaoPautaItemPaiID = item3.ReuniaoPautaItemID;
            subItem3.ItemPai = item3;
            subItem3.ReuniaoPautaItemPaiID = item3.ReuniaoPautaItemID;
            return ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComReuniaoPautaID(_reuniaoPautaMoverItemOuSubItemID)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .AdicionarItem(item1)
                .AdicionarItem(item2)
                .AdicionarItem(item3)
                .AdicionarItem(subItem1)
                .AdicionarItem(subItem2)
                .AdicionarItem(subItem3)
                .Criar();
        }
    }
}