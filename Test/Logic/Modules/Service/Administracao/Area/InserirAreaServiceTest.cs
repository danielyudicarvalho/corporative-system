namespace Test.Logic.Modules.Service.Administracao.Area
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InserirAreaServiceTest : BaseAreaServiceTest
    {
        [Test]
        public void Dada_Área_Que_Não_Tenha_Informado_A_Sigla_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            areaTela.Sigla = null;
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Não_Tenha_Informado_A_Descrição_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            areaTela.Descricao = null;
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Um_Email_Inválido_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            areaTela.Email = "Email";
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Uma_Área_Principal_Que_Não_Exista_a_Base_De_Dados_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            areaTela.AreaPaiID = 10;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Uma_Área_Principal_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            areaTela.AreaPaiID = 10;
            var areaPrincipal = AreaBuilder
                .CriarUmaNovaArea()
                .ComSituacao(ESituacaoArea.CANCELADA)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(areaPrincipal);
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Um_Município_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Um_Município_Que_Não_Pertença_Ao_Estado_Do_MS_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            var municipio = MunicipioMS();
            municipio.UnidadeFederativaID = (int)EUF.PR;
            municipio.UnidadeFederativa.UnidadeFederativaID = (int)EUF.PR;
            municipio.UnidadeFederativa.UF = EUF.PR.Descricao();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(municipio);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Ramal_Duplicado_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            var ramal1 = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1458)
                .Criar();
            var ramal2 = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1458)
                .Criar();
            areaTela.Ramais.Add(ramal1);
            areaTela.Ramais.Add(ramal2);
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Ramal_Já_Utilizado_Em_Colaborador_Não_Deve_Permitir_Inserir()
        {
            var areaTela = AreaTela();
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1458)
                .Criar();
            areaTela.Ramais.Add(ramal);
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(true);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Realizado_As_Informações_De_Cadastro_Devem_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var areaTela = AreaTela();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoArea.ATIVA, area.SituacaoValorID);
            Assert.AreEqual(areaTela.Sigla, area.Sigla);
            Assert.AreEqual(areaTela.Descricao, area.Descricao);
            Assert.AreEqual(areaTela.Email, area.Email);
            Assert.AreEqual(areaTela.AreaPaiID, area.AreaPaiID);
            Assert.AreEqual(areaTela.MunicipioID, area.MunicipioID);
            Assert.AreEqual(areaTela.PermiteTarefaExterna, area.PermiteTarefaExterna);
            Assert.AreEqual(Today, area.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, area.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Inserir_Realizado_Em_Que_Tenha_Informado_Ramal_A_Área_Deve_Possuir_Ramal_Ativo_E_Valido()
        {
            var areaTela = AreaTela();
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1458)
                .Criar();
            areaTela.Ramais.Add(ramal);
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Inserir(areaTela, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.True(area.RamaisAtivos.Any(r => r.Ramal == ramal.Ramal));
        }

        private Area AreaTela()
        {
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área")
                .ComSigla("ARE")
                .ComMunicipioID(1100)
                .Criar();
        }
        private Municipio MunicipioMS()
        {
            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            return MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1110)
                .ComNome("Município")
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
        }
    }
}