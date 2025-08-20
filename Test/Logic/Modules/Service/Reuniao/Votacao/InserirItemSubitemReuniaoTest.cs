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
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_A_Reunião_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_A_Reunião_Não_Esteja_Em_Andamento_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            reuniao.SituacaoValorID = ESituacaoReuniao.INICIADA;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(reuniao.Codigo, itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_A_Reunião_Possua_Item_Ou_Subitem_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            reuniao.Itens.First().SituacaoValorID = ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(reuniao.Codigo, itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_A_Reunião_Possua_Item_Ou_Subitem_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            reuniao.Itens.First().SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(reuniao.Codigo, itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_O_Resumo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            reuniao.Itens.First().SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(reuniao.Codigo, itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, null, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_O_Resumo_Informado_Já_Exista_Para_O_Mesmo_Nível_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(reuniao.Codigo, itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, reuniao.Itens.First().Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_A_Ação_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            reuniao.Itens.First().SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(reuniao.Codigo, itemSubitemTela.ReuniaoItemPaiID, 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Subitem_Em_Que_O_Pai_Não_Exista_Na_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            itemSubitemTela.ReuniaoItemPaiID = 1025;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInserirItemSubitem());

            var reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Subitem_Em_Que_Seja_Informado_O_Pai_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            reuniao.Itens.First().SituacaoValorID = ESituacaoReuniaoItem.ENCERRADO;
            itemSubitemTela.ReuniaoItemPaiID = reuniao.Itens.First().ReuniaoItemID;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(reuniao.Codigo, itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var itemSubitemTela = ItemSubitemTela();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInserirItemSubitem());

            var reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Realizado_OS_Campos_Devem_Corresponder_Ao_Último_Item_Ou_Subitem_Informado()
        {
            var itemSubitemTela = ItemSubitemTela();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInserirItemSubitem());

            var reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var ultimoItem = reuniao.Itens.Last();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(itemSubitemTela.ReuniaoItemPaiID, ultimoItem.ReuniaoItemPaiID);
            Assert.AreEqual(itemSubitemTela.AcaoValorID, ultimoItem.AcaoValorID);
            Assert.AreEqual(itemSubitemTela.Resumo, ultimoItem.Resumo);
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Realizado_O_Último_Item_Ou_Subitem_Deve_Possuir_Histórico_Válido()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            var ordem = reuniao.Itens.Select(i => i.Ordem).Max() + 1;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var historicoUltimoItem = reuniao.Itens.Last().Historicos.First();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(itemSubitemTela.AcaoValorID, historicoUltimoItem.AcaoValorID);
            Assert.AreEqual(itemSubitemTela.Resumo, historicoUltimoItem.Resumo);
            Assert.AreEqual(ordem, historicoUltimoItem.Ordem);
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Realizado_OS_Campos_Data_De_Cadastro_E_Usuário_De_Cadastro_Do_Último_Item_Ou_Subitem_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var itemSubitemTela = ItemSubitemTela();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInserirItemSubitem());

            var reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var ultimoItem = reuniao.Itens.Last();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, ultimoItem.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, ultimoItem.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Realizado_O_Tipo_Do_Processo_Do_Último_Item_Ou_Subitem_Deve_Ser_Não_Se_Aplica()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            var ordem = reuniao.Itens.Select(i => i.Ordem).Max() + 1;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var ultimoItem = reuniao.Itens.Last();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica, ultimoItem.TipoProcessoValorID);
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Realizado_A_Situação_Do_Último_Item_Ou_Subitem_Deve_Ser_Não_Se_Aplica()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            var ordem = reuniao.Itens.Select(i => i.Ordem).Max() + 1;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var ultimoItem = reuniao.Itens.Last();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoItem.ATIVO, ultimoItem.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Realizado_A_Ordem_Do_Item_Inserido_Deve_Ser_A_Última_Ordem_Existente_Acrescentando_Mais_Um()
        {
            var itemSubitemTela = ItemSubitemTela();
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            var ordem = reuniao.Itens.Select(i => i.Ordem).Max() + 1;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var ultimoItem = reuniao.Itens.Last();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(ordem, ultimoItem.Ordem);
        }

        [Test]
        public void Dado_Inserir_Item_Realizado_O_Nível_Do_Último_Item_Inserido_Deve_Ser_Um()
        {
            var itemSubitemTela = ItemSubitemTela();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInserirItemSubitem());

            var reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var ultimoItem = reuniao.Itens.Last();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(1, ultimoItem.Nivel);
        }

        [Test]
        public void Dado_Inserir_Suitem_Realizado_O_Nível_Do_Último_Subitem_Deve_Ser_O_Nível_Do_Pai_Acrescentando_Mais_Um()
        {
            var reuniao = ReuniaoValidaParaInserirItemSubitem();
            var itemSubitemTela = ItemSubitemTela();
            itemSubitemTela.ReuniaoItemPaiID = reuniao.Itens.First().ReuniaoItemID;
            var nivel = reuniao.Itens.First().Nivel + 1;
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            var ultimoItem = reuniao.Itens.Last();
            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(nivel, ultimoItem.Nivel);
        }

        [Test]
        public void Dado_Inserir_Item_Ou_Subitem_Realizado_OS_Campos_Data_De_Atualização_E_Usuário_De_Atualização_Da_Reunião_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var itemSubitemTela = ItemSubitemTela();
            _repository.Setup(_ => _.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaInserirItemSubitem());

            var reuniao = _service.InserirItemSubitem(Guid.NewGuid(), itemSubitemTela.ReuniaoItemPaiID, itemSubitemTela.AcaoValorID ?? 0, itemSubitemTela.Resumo, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, reuniao.DataAtualizacao?.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.UsuarioAtualizacaoID);
        }

        private ReuniaoItem ItemSubitemTela()
        {
            return ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComAcao(EAcaoReuniaoPautaItem.Providência)
                .ComResumo("Resumo resumo resumo")
                .Criar();
        }
        private Reuniao ReuniaoValidaParaInserirItemSubitem()
        {
            var item = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .ComResumo("Resumo 1")
                .ComReuniaoItemID(10)
                .ComNivel(1)
                .ComOrdem(1)
                .Criar();
            var item2 = ReuniaoItemBuilder
                .CriarUmNovoItem()
                .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                .ComResumo("Resumo 2")
                .ComReuniaoItemID(20)
                .ComNivel(1)
                .ComOrdem(2)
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