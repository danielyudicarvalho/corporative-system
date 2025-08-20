namespace Test.Logic.Modules.Service.Reuniao.Pauta
{
    using Builders.Reuniao.Agenda;
    using Builders.Reuniao.Pauta;
    using Builders.Reuniao.Votacao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Reuniao;
    using global::Domain.Logic.Entities.Reuniao.Pauta;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public partial class ReuniaoPautaServiceTest
    {
        [Test]
        public void Ao_Cancelar_Item_Para_Pauta_E_Nao_Localizar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var pauta = _service.CancelarItem(1, 1, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Item_Para_Pauta_E_Nao_Localizar_O_Item_Na_Pauta_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(PautaValidaCancelamento());

            var pauta = _service.CancelarItem(1, 99, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Item_Para_Pauta_E_Mesma_Possua_Reunião_Valida_Diferente_De_Cancelada_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.INICIADA)
                .ComReuniaoID(10)
                .Criar();
            var pautaBD = PautaValidaCancelamento();
            pautaBD.ReuniaoValida = reuniao;
            pautaBD.ReuniaoValidaID = reuniao.ReuniaoID;
            pautaBD.Reunioes.Add(reuniao);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.CancelarItem(1, pautaBD.Itens.First(i => i.Ordem == 1).ReuniaoPautaItemID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Item_Para_Pauta_E_O_Item_Ja_Estiver_Cancelado_Retornar_Quebra_De_Regra()
        {
            var pautaBD = PautaValidaCancelamento();
            var itemCancelar = pautaBD.Itens.First(i => i.Ordem == 1);
            itemCancelar.SituacaoValorID = ESituacaoReuniaoPautaItem.CANCELADO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.CancelarItem(1, itemCancelar.ReuniaoPautaItemID, _usuarioLogado);

            Assert.False(pauta.EhValido, pauta.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cancelar_Item_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var pautaBD = PautaValidaCancelamento();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.CancelarItem(1, pautaBD.Itens.First(i => i.Ordem == 1).ReuniaoPautaItemID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, pauta.UsuarioAtualizacaoID);
            Assert.AreEqual(Today.Date, pauta.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Cancelar_Item_A_Sua_Situacao_Deve_Ser_Cancelada()
        {
            var pautaBD = PautaValidaCancelamento();
            var itemCancelar = pautaBD.Itens.First(i => i.Ordem == 2);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.CancelarItem(1, itemCancelar.ReuniaoPautaItemID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoPautaItem.CANCELADO, itemCancelar.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, itemCancelar.UsuarioAtualizacaoID);
            Assert.AreEqual(Today.Date, itemCancelar.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Ao_Cancelar_Item_Que_Possua_Filhos_A_Situacao_Dos_Mesmos_Deve_Ser_Cancelada()
        {
            var pautaBD = PautaValidaCancelamento();
            var itemCancelar = pautaBD.Itens.First(i => i.Ordem == 3);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.CancelarItem(1, itemCancelar.ReuniaoPautaItemID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoReuniaoPautaItem.CANCELADO, itemCancelar.SituacaoValorID);
            Assert.AreEqual(ESituacaoReuniaoPautaItem.CANCELADO, itemCancelar.ItensFilhos.First().SituacaoValorID);
        }

        [Test]
        public void Ao_Cancelar_Item_Os_Itens_Ativos_Devem_Ser_Reordenados()
        {
            var pautaBD = PautaValidaCancelamento();
            var itemCancelar = pautaBD.Itens.First(i => i.Ordem == 2);
            var proximoItem = pautaBD.Itens.First(i => i.Ordem == 3);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pautaBD);

            var pauta = _service.CancelarItem(1, itemCancelar.ReuniaoPautaItemID, _usuarioLogado);

            Assert.True(pauta.EhValido, pauta.ObterMensagensPorExtenso());
            Assert.AreEqual(itemCancelar.Ordem, proximoItem.Ordem);
            Assert.AreEqual(itemCancelar.OrdemCompleta, proximoItem.OrdemCompleta);
            Assert.True(proximoItem.ItensFilhos.All(item => item.OrdemCompleta == $"{item.ItemPai.Ordem}.{item.Ordem}"));
        }

        private ReuniaoPauta PautaValidaCancelamento()
        {
            var item1 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(1)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(1)
                .ComResumo("Resumo 1")
                .ComOrdemCompleta("1")
                .ComNivel(1)
                .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var item2 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(2)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(2)
                .ComResumo("Resumo 2")
                .ComOrdemCompleta("2")
                .ComNivel(1)
                .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem1 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(10)
                .ComReuniaoPautaItemPaiID(3)
                .ComOrdem(1)
                .ComResumo("Resumo 3.1")
                .ComOrdemCompleta("3.1")
                .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem2 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(20)
                .ComReuniaoPautaItemPaiID(3)
                .ComOrdem(2)
                .ComNivel(2)
                .ComResumo("Resumo 3.2")
                .ComOrdemCompleta("3.2")
                .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var subItem3 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(30)
                .ComReuniaoPautaItemPaiID(3)
                .ComOrdem(3)
                .ComNivel(2)
                .ComResumo("Resumo 3.3")
                .ComOrdemCompleta("3.3")
                .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
                .ComSituacao(ESituacaoReuniaoPautaItem.ATIVO)
                .Criar();
            var item3 = ReuniaoPautaItemBuilder
                .CriarUmNovoItemDePauta()
                .ComReuniaoPautaItemID(3)
                .ComReuniaoConfiguradorPautaID(1)
                .ComOrdem(3)
                .ComNivel(1)
                .ComResumo("Resumo 3")
                .ComAcao(EAcaoReuniaoPautaItem.Conhecimento)
                .ComTipoProcessoValorID(ETipoProcessoReuniaoConfiguradorPauta.Processo_do_Atendimento)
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
            var agenda = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .ComAgendaReuniaoID(5)
                .ComFinalidadeValorID(EFinalidadeReuniao.Câmara_especializada)
                .ComAreaID(EArea.CÂMARA_ESPECIALIZADA_DE_AGRONOMIA.ToInt32())
                .ComTipoReuniaoValorID(ETipoReuniao.Ordinária)
                .ComDataHoraInicio(Today.AddDays(1))
                .ComDataHoraPrevisaoFim(Today.AddDays(2))
                .Criar();
            return ReuniaoPautaBuilder
                .CriarUmaNovaPauta()
                .ComReuniaoPautaID(_reuniaoPautaMoverItemOuSubItemID)
                .ComSituacao(ESituacaoReuniaoPauta.ATIVA)
                .ComAgendaReuniao(agenda)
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