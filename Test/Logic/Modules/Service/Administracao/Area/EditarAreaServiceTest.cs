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
    public class EditarAreaServiceTest : BaseAreaServiceTest
    {
        [Test]
        public void Dada_Área_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Editar()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            var area = _service.Editar(AreaTela(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            area.SituacaoValorID = ESituacaoArea.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(AreaTela(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Não_Tenha_Informado_A_Sigla_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            areaTela.Sigla = null;
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Não_Tenha_Informado_A_Descrição_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            areaTela.Descricao = null;
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Um_Email_Inválido_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            areaTela.Email = "Email";
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Uma_Área_Principal_Que_Não_Exista_a_Base_De_Dados_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            areaTela.AreaPaiID = 10;
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Uma_Área_Principal_Que_Seja_A_Mesma_Área_De_Edição_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            areaTela.AreaPaiID = area.AreaID;
            var areaPrincipal = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(area.AreaID)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area).Returns(areaPrincipal);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Uma_Área_Principal_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            areaTela.AreaPaiID = 20;
            var areaPrincipal = AreaBuilder
                .CriarUmaNovaArea()
                .ComSituacao(ESituacaoArea.CANCELADA)
                .Criar();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area).Returns(areaPrincipal);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Um_Município_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(AreaTela(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Um_Município_Que_Não_Pertença_Ao_Estado_Do_MS_Não_Deve_Permitir_Editar()
        {
            var area = AreaValida();
            var municipio = MunicipioMS();
            municipio.UnidadeFederativaID = (int)EUF.PR;
            municipio.UnidadeFederativa.UnidadeFederativaID = (int)EUF.PR;
            municipio.UnidadeFederativa.UF = EUF.PR.Descricao();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(municipio);
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(AreaTela(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Área_Que_Tenha_Informado_Ramal_Já_Utilizado_Em_Colaborador_Não_Deve_Permitir_Editar()
        {
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(true);

            var area = _service.Inserir(AreaTela(), _usuarioLogado);

            Assert.False(area.EhValido, area.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Editar_Realizado_As_Informações_Alterdas_Devem_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.True(area.DataAtualizacao.HasValue);
            Assert.True(area.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(ESituacaoArea.ATIVA, area.SituacaoValorID);
            Assert.AreEqual(areaTela.Sigla, area.Sigla);
            Assert.AreEqual(areaTela.Descricao, area.Descricao);
            Assert.AreEqual(areaTela.Email, area.Email);
            Assert.AreEqual(areaTela.AreaPaiID, area.AreaPaiID);
            Assert.AreEqual(areaTela.MunicipioID, area.MunicipioID);
            Assert.AreEqual(areaTela.PermiteTarefaExterna, area.PermiteTarefaExterna);
            Assert.AreEqual(Today, area.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, area.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Editar_Realizado_Em_Que_Tenha_Excluído_Ramal_A_Área_Não_Deve_Possuir_Ramal_Ativo()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            areaTela.Ramais.Clear();
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.True(area.Ramais.Any(r => r.SituacaoValorID == ESituacaoAreaRamal.CANCELADO && r.DataAtualizacao.HasValue && r.DataAtualizacao.Value.Date == Today && r.UsuarioAtualizacaoID == _usuarioLogado.UsuarioID));
            Assert.False(area.RamaisAtivos.Any());
        }

        [Test]
        public void Dado_Editar_Realizado_Em_Que_Tenha_Adicionado_Um_Novo_Ramal_A_Área_Deve_Possuir_Ramal_Ativo_Com_O_Total_De_Ramais_Ativos_Anteriores_Mais_Um()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(147852)
                .Criar();
            areaTela.Ramais.Add(ramal);
            var totalFinal = area.RamaisAtivos.Count() + 1;
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.AreEqual(totalFinal, area.RamaisAtivos.Count());
        }

        [Test]
        public void Dado_Editar_Realizado_A_Área_Não_Deve_Possuir_RamaisAtivos_Duplicados()
        {
            var area = AreaValida();
            var areaTela = AreaTela();
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(area.Ramais.First().Ramal)
                .Criar();
            areaTela.Ramais.Add(ramal);
            _municipioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MunicipioMS());
            _repository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            _colaboradorRepository.Setup(_ => _.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(It.IsAny<int>())).Returns(false);

            area = _service.Editar(areaTela, _usuarioLogado);

            Assert.True(area.EhValido, area.ObterMensagensPorExtenso());
            Assert.False(area.PossuiRamalAtivoDuplicado());
        }

        private Area AreaTela()
        {
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Editada")
                .ComSigla("ARE EDIT")
                .ComEmail("email_editado@gmail.com")
                .ComMunicipioID(MunicipioMS().MunicipioID + 1)
                .AdicionarRamal(AreaValida().RamaisAtivos.First())
                .Criar();
        }
        private Area AreaValida()
        {
            var areaPai = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(159)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1458)
                .ComSituacao(ESituacaoAreaRamal.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área")
                .ComAreaID(10)
                .ComEmail("email@gmail.com")
                .ComSigla("ARE")
                .ComMunicipio(MunicipioMS())
                .ComAreaPai(areaPai)
                .ComSituacao(ESituacaoArea.ATIVA)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .AdicionarRamal(ramal)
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