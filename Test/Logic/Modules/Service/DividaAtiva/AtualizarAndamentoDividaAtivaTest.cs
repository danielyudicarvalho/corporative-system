namespace Test.Logic.Modules.Service.DividaAtiva
{
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class AtualizarAndamentoDividaAtivaTest
    {
        private readonly Mock<IDividaAtivaRepository> repository;
        private readonly IAtualizarAndamentoDividaAtivaAdmService service;
        private readonly UsuarioLogado usuarioLogado;

        public AtualizarAndamentoDividaAtivaTest()
        {
            repository = new Mock<IDividaAtivaRepository>();
            repository.Setup(i => i.Atualizar(It.IsAny<global::Domain.Logic.Entities.DividaAtiva.DividaAtiva>())).Returns(true);
            usuarioLogado = new UsuarioLogado { UsuarioID = 6 };
            service = new AtualizarAndamentoDividaAtivaAdmService(repository.Object);
        }

        [Test]
        public void Ao_Atualizar_O_Andamento_E_Não_Encontrar_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var texto = string.Empty;

            var divida = service.AtualizarAndamento(0, texto, usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Andamento_E_Não_Informar_O_Texto_Retornar_Quebra_De_Regra()
        {
            var dividaBd = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(5)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(dividaBd);

            var texto = string.Empty;

            var divida = service.AtualizarAndamento(5, texto, usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Andamento_Quando_Satisfaca_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var dividaBd = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(5)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(dividaBd);

            var texto = "Agora vai!";

            var divida = service.AtualizarAndamento(5, texto, usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Andamento_Verificar_Se_O_Histórico_Foi_Criado()
        {
            var dividaBd = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(5)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(dividaBd);

            var texto = "Agora vai!";

            var divida = service.AtualizarAndamento(5, texto, usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Atualizar_o_Andamento, divida.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Ao_Atualizar_O_Andamento_Verificar_Se_O_Texto_Informado_E_O_Mesmo_Que_Foi_Gravado()
        {
            var dividaBd = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(5)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();

            repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(dividaBd);

            var texto = "Agora vai!";

            var divida = service.AtualizarAndamento(5, texto, usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(texto, divida.Historicos.Last().Descricao);
        }
    }
}