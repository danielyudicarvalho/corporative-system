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
        const int _reuniaoItemRemoverID = 10;

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.RemoverItemOuSubitem(Guid.NewGuid(), _reuniaoItemRemoverID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Em_Que_A_Reunião_Não_Esteja_Com_A_Situação_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverItemOuSubitem();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverItemOuSubitem(reuniao.Codigo, _reuniaoItemRemoverID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Em_Que_O_Mesmo_Não_Exista_Na_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverItemOuSubitem();
            reuniao.Itens.Clear();
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverItemOuSubitem(reuniao.Codigo, _reuniaoItemRemoverID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Em_Que_A_Reunião_Possua_Item_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverItemOuSubitem();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemRemoverID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverItemOuSubitem(reuniao.Codigo, _reuniaoItemRemoverID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Em_Que_A_Reunião_Possua_Item_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverItemOuSubitem();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemRemoverID).SituacaoValorID = ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverItemOuSubitem(reuniao.Codigo, _reuniaoItemRemoverID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Em_Que_O_Mesmo_Não_Esteja_Com_A_Situação_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverItemOuSubitem();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverItemOuSubitem(reuniao.Codigo, _reuniaoItemRemoverID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Em_Que_O_Mesmo_Possua_Filhos_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaRemoverItemOuSubitem();
            var itemFilho = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComReuniaoItemID(100)
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .Criar();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).Filhos.Add(itemFilho);
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.RemoverItemOuSubitem(reuniao.Codigo, _reuniaoItemRemoverID, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaRemoverItemOuSubitem());

            var reuniao = _service.RemoverItemOuSubitem(Guid.NewGuid(), _reuniaoItemRemoverID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Realizado_A_Situação_Do_Item_Deve_Ser_Excluído()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaRemoverItemOuSubitem());

            var reuniao = _service.RemoverItemOuSubitem(Guid.NewGuid(), _reuniaoItemRemoverID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoItem.EXCLUÍDO, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).SituacaoValorID);
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).Historicos.Any(h => h.SituacaoValorID == ESituacaoReuniaoItem.EXCLUÍDO));
        }

        [Test]
        public void Dado_Remover_Item_Ou_Subitem_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaRemoverItemOuSubitem());

            var reuniao = _service.RemoverItemOuSubitem(Guid.NewGuid(), _reuniaoItemRemoverID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).DataAtualizacao.HasValue);
            Assert.True(reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemRemoverID).UsuarioAtualizacaoID);
        }

        private Reuniao ReuniaoValidaParaRemoverItemOuSubitem()
        {
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .ComResumo("Resumo")
                .ComReuniaoItemID(_reuniaoItemRemoverID)
                .Criar();
            var item2 = ReuniaoItemBuilder
               .CriarUmNovoItem()
               .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
               .ComResumo("Resumo")
               .ComReuniaoItemID(147852)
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