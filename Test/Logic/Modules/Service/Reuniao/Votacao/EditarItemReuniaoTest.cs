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
        const int _reuniaoItemEdicaoID = 1;

        [Test]
        public void Ao_Editar_Um_Item_E_Nao_Encontrar_Reuniao_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>()));

            var reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "656", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_A_Situacao_Da_Reuniao_Nao_For_EM_ANDAMENTO_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.SituacaoValorID = ESituacaoReuniao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "656", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_Nao_Encontar_O_Item_Informado_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEditarItem);

            var reuniao = _service.EditarItem(codigo, 258, "656", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Ou_Subitem_Em_Que_A_Reunião_Possua_Item_Ou_Subitem_Em_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemEdicaoID).SituacaoValorID = ESituacaoReuniaoItem.EM_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "656", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Item_Ou_Subitem_Em_Que_A_Reunião_Possua_Item_Ou_Subitem_Aguardando_Votação_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.Itens.First(i => i.ReuniaoItemID != _reuniaoItemEdicaoID).SituacaoValorID = ESituacaoReuniaoItem.AGUARDANDO_VOTAÇÃO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "656", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_A_Situacao_Do_Mesmo_Nao_For_Ativo_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).SituacaoValorID = ESituacaoReuniaoItem.EXCLUÍDO;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "656", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_Nao_Informar_O_Resumo_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEditarItem);

            var reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, null, EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_Nao_Informar_A_Ação_E_O_Item_Ou_Subitem_For_De_Documento_Processo_Adm_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).ProcessoAdmDocumentoID = 10;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "Teste", null, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_Nao_Informar_A_Ação_E_O_Item_Ou_Subitem_For_De_Processo_Atendimento_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).ProcessoAtendimentoID = 10;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "Teste", null, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_Nao_Informar_A_Ação_E_O_Item_Ou_Subitem_For_De_Processo_Adm_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).ProcessoAdministrativoID = 10;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "Teste", null, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_E_Nao_Informar_A_Ação_E_O_Item_Ou_Subitem_For_De_Processo_Auto_Infração_Deve_Retornar_Quebra_De_Regra()
        {
            var reuniao = ReuniaoValidaParaEditarItem();
            reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).ProcessoAIJulgamentoID = 10;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(reuniao);

            reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "Teste", null, _usuarioLogado);

            Assert.False(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEditarItem);

            var reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "6565", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Um_Item_O_Resumo_Deve_Ser_Igual_Ao_Informado()
        {
            var resumo = "6565656565";
            var acaoValorID = EAcaoReuniaoPautaItem.Providência;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEditarItem);

            var reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, resumo, acaoValorID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(resumo, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).Resumo);
            Assert.AreEqual(acaoValorID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).AcaoValorID);
        }

        [Test]
        public void Ao_Editar_Um_Item_A_Ação_Deve_Ser_Igual_Ao_Informado()
        {
            var acaoValorID = EAcaoReuniaoPautaItem.Providência;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEditarItem);

            var reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "6565656565", acaoValorID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(acaoValorID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).AcaoValorID);
        }

        [Test]
        public void Ao_Editar_Um_Item_O_Campo_Data_Atualizacao_E_Usuario_Atualizacao_Deve_Estar_Preenchidos()
        {
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEditarItem);

            var reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, "656", EAcaoReuniaoPautaItem.Providência, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.DataAtualizacao?.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).UsuarioAtualizacaoID);
            Assert.AreEqual(Today, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).DataAtualizacao?.Date);
        }

        [Test]
        public void Ao_Editar_Um_Item_O_Mesmo_Deve_Possuir_O_Historico_Da_Edicao()
        {
            var resumo = "6565656565";
            var acaoValorID = EAcaoReuniaoPautaItem.Providência;
            _repository.Setup(x => x.ObterPorCodigo(It.IsAny<Guid>())).Returns(ReuniaoValidaParaEditarItem);

            var reuniao = _service.EditarItem(codigo, _reuniaoItemEdicaoID, resumo, acaoValorID, _usuarioLogado);

            Assert.True(reuniao.EhValido, reuniao.ObterMensagensPorExtenso());
            Assert.AreEqual(resumo, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).Historicos.Last().Resumo);
            Assert.AreEqual(acaoValorID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).Historicos.Last().AcaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).Historicos.Last().UsuarioCadastroID);
            Assert.AreEqual(Today, reuniao.Itens.First(i => i.ReuniaoItemID == _reuniaoItemEdicaoID).Historicos.Last().DataCadastro.Date);
        }

        private Reuniao ReuniaoValidaParaEditarItem()
        {
            return ReuniaoBuilder
                .CriarUmaNovaReuniao()
                .ComSituacao(ESituacaoReuniao.EM_ANDAMENTO)
                .ComCodigo(codigo)
                .AdicionarItem(ReuniaoItemBuilder
                    .CriarUmNovoItem()
                    .ComReuniaoItemID(_reuniaoItemEdicaoID)
                    .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                    .ComUsuarioCadastroID(1)
                    .ComDataCadastro()
                    .ComResumo("teste")
                    .ComOrdem(1)
                    .ComNivel(1)
                    .ComHistorico()
                    .Criar())
                    .AdicionarItem(ReuniaoItemBuilder
                    .CriarUmNovoItem()
                    .ComReuniaoItemID(10)
                    .ComSituacaoValorID(ESituacaoReuniaoItem.ATIVO)
                    .ComUsuarioCadastroID(1)
                    .ComDataCadastro()
                    .ComResumo("teste")
                    .ComOrdem(2)
                    .ComNivel(1)
                    .ComHistorico()
                    .Criar())
                .AdicionarParticipante(ReuniaoParticipanteBuilder
                    .CriarUmNovoParticipanteReuniao()
                    .ComAcao(EAcaoParticipanteReuniao.Vota)
                    .ComCodigo(Guid.NewGuid())
                    .ComUsuarioID(_usuarioLogado.UsuarioID)
                    .ComSituacao(ESituacaoReuniaoParticipante.ATIVO)
                    .SendoEfetivo()
                    .Criar())
                .Criar();
        }
    }
}