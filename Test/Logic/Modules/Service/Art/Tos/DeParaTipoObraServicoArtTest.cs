namespace Test.Logic.Modules.Service.Art.Tos
{
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art.Tos;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using Test.Logic.Builders.Art;

    [TestFixture]
    public class DeParaTipoObraServicoArtTest : BaseDeParaTipoObraServicoArtTest
    {
        [Test]
        public void Ao_Informar_De_Para_E_Não_For_Possível_Obter_O_Item_Na_Dase_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_De_Para_E_Não_For_Possível_Obter_O_Item_Alvo_Na_Dase_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterObraServicoArt()).Returns(new TipoObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_De_Para_Um_Item_Do_CONFEA_Retornar_Quebra_De_Regra()
        {
            var item = ObterObraServicoArt();
            item.CONFEAID = 15;
            item.CodigoCONFEA = "15.15.15";

            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(item).Returns(ObterNovaObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_De_Para_Para_Um_Item_Ja_Possua_De_X_Para_Retornar_Quebra_De_Regra()
        {
            var item = ObterObraServicoArt();
            item.NovoTipoObraServicoArtID = 55;


            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(item).Returns(ObterNovaObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_De_Para_Para_Um_Item_Que_Possua_Complemento_Retornar_Quebra_De_Regra()
        {
            var item = ObterObraServicoArt();
            item.TipoObraServicoArtFilhos.Add(ObterObraServicoArt());

            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(item).Returns(ObterNovaObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_De_Para_Para_Para_O_Alvo_Que_Não_Seja_Do_Confea_Retornar_Quebra_De_Regra()
        {

            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterObraServicoArt()).Returns(ObterObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_De_Para_Para_Para_O_Alvo_Que_Possua_Complemento_Retornar_Quebra_De_Regra()
        {
            var alvo = ObterNovaObraServicoArt();
            alvo.TipoObraServicoArtFilhos.Add(ObterNovaObraServicoArt());

            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterObraServicoArt()).Returns(alvo);

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_De_Para_Que_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterObraServicoArt()).Returns(ObterNovaObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(DateTime.Today, retorno.DataAtualizacao.Value.Date);
            Assert.AreEqual(usuarioLogado.UsuarioID, retorno.UsuarioAtualizacaoID);
        }


        [Test]
        public void Ao_Informar_De_Para_O_Mesmo_Deve_Ter_NovoTipoObraServicoID_Correspondente_Ao_Alvo()
        {
            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterObraServicoArt()).Returns(ObterNovaObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ObterNovaObraServicoArt().TipoObraServicoArtID, retorno.NovoTipoObraServicoArtID);
        }

        [Test]
        public void Ao_Informar_De_Para_O_Mesmo_Deve_Possuir_Um_Histórico_Com_A_Acao_Novo_De_x_Para()
        {
            repository.SetupSequence(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterObraServicoArt()).Returns(ObterNovaObraServicoArt());

            var retorno = service.Informar(1, 2, usuarioLogado);

            var historico = retorno.Historicos.Last();

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoTOS.Novo_De_x_Para, historico.AcaoValorID);
            Assert.AreEqual(DateTime.Today, historico.DataCadastro.Date);
            Assert.AreEqual(usuarioLogado.UsuarioID, historico.UsuarioCadastroID);
        }


        public TipoObraServicoArt ObterObraServicoArt()
        {
            return TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComDescricao("Teste")
                .ComTipoObraServicoArtID(15)
                .Criar();
        }

        public TipoObraServicoArt ObterNovaObraServicoArt()
        {
            return TipoObraServicoArtBuilder.CriarUmNovoTipoObraServicoArt()
                .ComDescricao("Novo")
                .ComTipoObraServicoArtID(10)
                .ComCONFEAID(1)
                .ComCodigoCONFEA("1.1.1")
                .Criar();
        }
    }
}
