namespace Test.Logic.Modules.Service.Diaria.DeslocamentoTerrestre
{
    using Builders.Cadastro;
    using Builders.Diaria;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    public partial class DiariaDeslocamentoTerrestreServiceTest
    {
        [Test]
        public void Dado_Inserir_Deslocamento_Terrestre_Em_Que_O_Deslocamento_Terrestre_Já_Tenha_Sido_Cadastrado_E_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComNome("Município")
                .Criar();
            _repository.Setup(_ => _.ExisteDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(municipio);

            var deslocamentoTerrestre = _service.Inserir(DeslocamentoTerrestreInserirTela(), false, _usuarioLogado);

            Assert.False(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Deslocamento_Terrestre_Realizado_A_Situação_Deve_Ser_Ativo()
        {
            _repository.Setup(_ => _.ExisteDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var deslocamentoTerrestre = _service.Inserir(DeslocamentoTerrestreInserirTela(), false, _usuarioLogado);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDeslocamentoTerrestre.ATIVO, deslocamentoTerrestre.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Deslocamento_Terrestre_Realizada_Os_Campos_De_Cadastro_Devem_Estar_Válidos()
        {
            _repository.Setup(_ => _.ExisteDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var deslocamentoTerrestre = _service.Inserir(DeslocamentoTerrestreInserirTela(), false, _usuarioLogado);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, deslocamentoTerrestre.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, deslocamentoTerrestre.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Inserir_Deslocamento_Terrestre_Realizada_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var deslocamentoTerrestreTela = DeslocamentoTerrestreInserirTela();
            _repository.Setup(_ => _.ExisteDeslocamentoTerrestreAtivo(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            var deslocamentoTerrestre = _service.Inserir(deslocamentoTerrestreTela, false, _usuarioLogado);

            Assert.True(deslocamentoTerrestre.EhValido, deslocamentoTerrestre.ObterMensagensPorExtenso());
            Assert.AreEqual(deslocamentoTerrestreTela.MunicipioOrigemID, deslocamentoTerrestre.MunicipioOrigemID);
            Assert.AreEqual(deslocamentoTerrestreTela.MunicipioDestinoID, deslocamentoTerrestre.MunicipioDestinoID);
            Assert.AreEqual(deslocamentoTerrestreTela.Quilometro, deslocamentoTerrestre.Quilometro);
        }

        private DiariaDeslocamentoTerrestre DeslocamentoTerrestreInserirTela()
        {
            return DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioDestinoID(2)
                .ComMunicipioOrigemID(1)
                .ComQuilometro(100)
                .Criar();
        }
    }
}