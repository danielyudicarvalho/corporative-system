namespace Test.Logic.Modules.Service.Administracao.Area
{
    using Builders.Administracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Administracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarAreaServiceTest : BaseAreaServiceTest
    {
        [Test]
        public void Dada_Area_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var area = _service.Cancelar(1, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Area_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Cancelar()
        {
            var area = AreaValida();
            area.SituacaoValorID = ESituacaoArea.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);

            area = _service.Cancelar(area.AreaID, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Area_Que_Seja_Pai_E_Possua_Ao_Menos_Uma_Filha_Ativa_Não_Deve_Permitir_Cancelar()
        {
            var area = AreaValida();
            var areaFilha = AreaBuilder
                .CriarUmaNovaArea()
                .ComSituacao(ESituacaoArea.ATIVA)
                .ComDescricao("Área filha")
                .ComAreaID(1015)
                .ComEmail("email_filha@gmail.com")
                .ComSigla("AREFIL")
                .ComAreaPai(area)
                .Criar();
            area.AreasFilhas.Add(areaFilha);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);

            area = _service.Cancelar(area.AreaID, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Cancelar_Realizado_O_Campo_SituaçãoValorID_Deve_Ser_Cancelado()
        {
            var area = AreaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);

            area = _service.Cancelar(area.AreaID, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoArea.CANCELADA, area.SituacaoValorID);
        }

        [Test]
        public void Dada_Cancelar_Realizado_As_Informações_De_Atualização_Devem_Estar_Preenchidas_E_Devem_Ser_Validas()
        {
            var area = AreaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);

            area = _service.Cancelar(area.AreaID, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.True(area.DataAtualizacao.HasValue);
            Assert.True(area.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, area.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, area.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dada_Cancelar_Realizado_A_Área_Não_Deve_Possuir_Ramais_Ativos()
        {
            var area = AreaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);

            area = _service.Cancelar(area.AreaID, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.False(area.RamaisAtivos.Any());
        }

        private Area AreaValida()
        {
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1458)
                .ComSituacao(ESituacaoAreaRamal.ATIVO)
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComSituacao(ESituacaoArea.ATIVA)
                .ComDescricao("Área")
                .ComAreaID(10)
                .ComEmail("email@gmail.com")
                .ComSigla("ARE")
                .AdicionarRamal(ramal)
                .Criar();
        }
    }
}