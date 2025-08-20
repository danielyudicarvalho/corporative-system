namespace Test.Logic.Modules.Service.Art.Tos
{
    using Builders.Art;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art.Tos;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarDeParaTipoObraServicoArtTest : BaseDeParaTipoObraServicoArtTest
    {
        [Test]
        public void Dada_TOS_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar_DexPara()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var tos = service.CancelarDePara(1, usuarioLogado);

            Assert.False(tos.EhValido, tos.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_TOS_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Cancelar_DexPara()
        {
            var tos = TOSValida();
            tos.SituacaoValorID = ESituacaoTipoObraServicoArt.CANCELADO;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tos);

            tos = service.CancelarDePara(tos.TipoObraServicoArtID, usuarioLogado);

            Assert.False(tos.EhValido, tos.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_TOS_Que_Não_Possua_DexPara_Não_Deve_Permitir_Cancelar_DexPara()
        {
            var tos = TOSValida();
            tos.NovoTipoObraServicoArtID = null;
            tos.NovoTipoObraServicoArt = null;
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tos);

            tos = service.CancelarDePara(tos.TipoObraServicoArtID, usuarioLogado);

            Assert.False(tos.EhValido, tos.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Cancelar_DexPara_Realizado_O_Campo_NovoTipoObraServicoArtID_Da_TOS_Não_Deve_Estar_Preenchido()
        {
            var tos = TOSValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tos);

            tos = service.CancelarDePara(tos.TipoObraServicoArtID, usuarioLogado);

            Assert.True(tos.EhValido, tos.ObterMensagensPorExtenso());
            Assert.False(tos.NovoTipoObraServicoArtID.HasValue);
        }

        [Test]
        public void Dada_Cancelar_DexPara_Realizado_O_Último_Histórico_Da_TOS_Não_Deve_Corresponder_Ao_Cancelamento_Do_DexPara()
        {
            var tos = TOSValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tos);

            tos = service.CancelarDePara(tos.TipoObraServicoArtID, usuarioLogado);

            Assert.True(tos.EhValido, tos.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoTOS.Cancelamento_De_x_Para, tos.Historicos.Last().AcaoValorID);
            Assert.AreEqual(usuarioLogado.UsuarioID, tos.Historicos.Last().UsuarioCadastroID);
            Assert.AreEqual(Today, tos.Historicos.Last().DataCadastro.Date);
            Assert.False(tos.Historicos.Last().NovoTipoObraServicoArtID.HasValue);
            Assert.False(tos.Historicos.Last().SituacaoValorID.HasValue);
            Assert.False(tos.Historicos.Last().SituacaoValorID.HasValue);
        }

        [Test]
        public void Dada_Cancelar_DexPara_Realizado_A_TOS_Deve_Possuir_Informações_De_Atualização_Preenchidas()
        {
            var tos = TOSValida();
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(tos);

            tos = service.CancelarDePara(tos.TipoObraServicoArtID, usuarioLogado);

            Assert.True(tos.EhValido, tos.ObterMensagensPorExtenso());
            Assert.True(tos.UsuarioAtualizacaoID.HasValue);
            Assert.True(tos.DataAtualizacao.HasValue);
            Assert.AreEqual(usuarioLogado.UsuarioID, tos.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, tos.DataAtualizacao.Value.Date);
        }

        private TipoObraServicoArt TOSValida()
        {
            var novoTipoObraServicoArt = TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(10)
                .Criar();
            return TipoObraServicoArtBuilder
                .CriarUmNovoTipoObraServicoArt()
                .ComTipoObraServicoArtID(1)
                .ComSituacao(ESituacaoTipoObraServicoArt.ATIVO)
                .ComNovoTipoObraServicoArt(novoTipoObraServicoArt)
                .Criar();
        }
    }
}