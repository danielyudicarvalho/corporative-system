namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoPautaServiceTest
    {
        [Test]
        public void Ao_Editar_Item_Para_Pauta_E_Nao_Localizar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(1)
                .ComReuniaoPautaID(10)
                .ComResumo("Teste")
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Em_Que_A_Pauta_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaCancelamento();
            pauta.SituacaoValorID = ESituacaoReuniaoPauta.CANCELADA;
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(pauta.ReuniaoPautaID)
                .ComReuniaoPautaItemID(1)
                .ComResumo("Teste")
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Em_Que_A_Pauta_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pauta = PautaValidaCancelamento();
            pauta.ReuniaoValida = reuniao;
            pauta.ReuniaoValidaID = reuniao.ReuniaoID;
            pauta.Reunioes.Add(reuniao);
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(pauta.ReuniaoPautaID)
                .ComReuniaoPautaItemID(1)
                .ComResumo("Teste")
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Item_Para_Pauta_E_Nao_Localizar_O_Item_Na_Pauta_Retornar_Quebra_De_Regra()
        {
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemID(81)
                .ComResumo("Teste")
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaCancelamento());

            var pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Em_Que_O_Mesmo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaCancelamento();
            pauta.Itens.First().SituacaoValorID = ESituacaoReuniaoPautaItem.CANCELADO;
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemID(pauta.Itens.First().ReuniaoPautaItemID)
                .ComResumo("Teste")
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Em_Que_O_Resumo_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemID(1)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaCancelamento());

            var pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Em_Que_O_Resumo_Informado_Já_Exista_Na_Pauta_Deve_Retornar_Quebra_De_Regra()
        {
            var pauta = PautaValidaCancelamento();
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemID(1)
                .ComResumo(pauta.Itens.Last().Resumo)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pauta);

            pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Item_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemID(1)
                .ComResumo("Teste")
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Não_Se_Aplica)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaCancelamento());

            var pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Realizado_Os_Campos_Alterados_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var itemView = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaID(1)
                .ComReuniaoPautaItemID(1)
                .ComResumo("Teste")
                .ComAcao(EAcaoReuniaoPautaItem.Providência)
                .ComProcessoAdmDocumentoID(10)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Documento_do_Processo_ADM)
                .Criar();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaCancelamento());

            var pauta = _service.EditarItem(itemView, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(itemView.Resumo, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == itemView.ReuniaoPautaItemID).Resumo);
            Assert.AreEqual(itemView.AcaoValorID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == itemView.ReuniaoPautaItemID).AcaoValorID);
            Assert.AreEqual(itemView.ProcessoAdmDocumentoID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == itemView.ReuniaoPautaItemID).ProcessoAdmDocumentoID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == itemView.ReuniaoPautaItemID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today.Date, pauta.ItensAtivos.First(x => x.ReuniaoPautaItemID == itemView.ReuniaoPautaItemID).DataAtualizacao.Value.Date);
        }
    }
}