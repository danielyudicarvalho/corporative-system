namespace Test.Logic.Modules.Service.Cadastro.Pessoa.PF
{    
    using Moq;
    using NUnit.Framework;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Services.Cadastro.PessoaFisica;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;    
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Cadastro.Endereco;
    using System.Linq;
    using static System.DateTime;
    
    [TestFixture]
    public class EditarPessoaFisicaTest
    {
        private readonly Mock<IPessoaFisicaRepository> repository;
        private readonly Mock<ICalendarioRepository> calendarioRepository;
        private readonly Mock<IPessoaService> pessoaService;
        private readonly Mock<IUsuarioService> usuarioService;
        private readonly IPessoaFisicaService service;

        private UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 1, PerfilID = EPerfil.LEIGO.ToInt16() };

        public EditarPessoaFisicaTest()
        {
            repository = new Mock<IPessoaFisicaRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<PessoaFisica>())).Returns(true);
            calendarioRepository = new Mock<ICalendarioRepository>();
            pessoaService = new Mock<IPessoaService>();
            usuarioService = new Mock<IUsuarioService>();
            service = new PessoaFisicaService(repository.Object, calendarioRepository.Object, pessoaService.Object, usuarioService.Object);
        }

        [Test]
        public void Ao_Editar_E_Nao_Encontrar_A_Pessoa_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = service.Editar(PessoaFisicaBuilder.CriarUmaNovaPessoaFisica().Criar(), usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Usuario_Logado_E_O_Perfil_Nao_For_Do_CREA_E_A_Pessoa_For_Profissional_Do_Sistema_Retornar_Mensagem_Informativa()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ProfissionalSistemaBuilder.CriarUmNovoProfissional().ComPessoaID(5).Criar());

            var pessoaView =
                PessoaFisicaBuilder.
                    CriarUmaNovaPessoaFisica()
                    .ComPessoa(
                        PessoaBuilder
                            .CriarUmaNovaPessoa()
                            .ComCpfCnpj("01343252148")
                            .ComPessoaID(5)
                            .ComEmail("teste@crea.com.br")
                            .AdicionarTelefone(TelefoneBuilder
                                .CriarUmNovoTelefone()
                                .ComDDD("67")
                                .ComNumero("99995555")
                                .ComTipoTelefone(ETipoTelefone.CELULAR)
                                .Criar())
                            .Criar())
                    .Criar();


            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.ContemMensagensDoTipo(ETipoMensagem.INFORMATIVO),pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Nome_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.Nome = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Informar_Email_Invalido_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.Email = "teste@tt";

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Nome_Da_Mae_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.NomeMae = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Nome_Do_Pai_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.NomePai = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Numero_Do_RG_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.RG = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_UF_Do_RG_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.UFRG = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Data_Emissao_Do_RG_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.DataEmissaoRG = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_O_Orgao_Emissor_Do_RG_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.OrgaoEmissorID = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Data_Nascimento_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.DataNascimento = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_O_Estado_Civil_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.TipoEstadoCivilID = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_O_Municipio_De_Naturalidade_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.MunicipioNaturalidadeID = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_O_Numero_Do_Titulo_Eleitoral_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.NumeroTituloEleitoral = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_A_Zona_Do_Titulo_Eleitoral_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.ZonaEleitoral = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_A_Secao_Eleitoral_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.SecaoEleitoral = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_O_Municipio_Eleitoral_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.MunicipioEleitoralID = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_O_Pais_De_Nacionalidade_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.PaisNacionalidadeID = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_O_Pais_De_Naturalidade_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.MunicipioNaturalidadeID = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Se_Tem_Necessidade_Especial_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.TipoNecessidadeEspecialValorID = null;

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Um_Telefone_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.Telefones.Clear();

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Um_Endereco_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.Enderecos.Clear();

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_E_Nao_Informar_Um_Endereco_De_Correspondencia_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();
            pessoaView.Enderecos.ToList().ForEach(e=>e.TipoEnderecoValorID = ETipoEndereco.RESIDENCIAL);

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_As_Informacoes_Devem_Corresponder_As_Informadas()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaView.Nome,pessoaFisica.Nome);
            Assert.AreEqual(pessoaView.NomeMae, pessoaFisica.NomeMae);
            Assert.AreEqual(pessoaView.NomePai, pessoaFisica.NomePai);
            Assert.AreEqual(pessoaView.RG, pessoaFisica.RG);
            Assert.AreEqual(pessoaView.DataEmissaoRG, pessoaFisica.DataEmissaoRG);
            Assert.AreEqual(pessoaView.OrgaoEmissorID, pessoaFisica.OrgaoEmissorID);
            Assert.AreEqual(pessoaView.UFRG, pessoaFisica.UFRG);
            Assert.AreEqual(pessoaView.PaisNacionalidadeID, pessoaFisica.PaisNacionalidadeID);
            Assert.AreEqual(pessoaView.PaisNaturalidadeID, pessoaFisica.PaisNaturalidadeID);
            Assert.AreEqual(pessoaView.MunicipioNaturalidadeID, pessoaFisica.MunicipioNaturalidadeID);
            Assert.AreEqual(pessoaView.Naturalidade, pessoaFisica.Naturalidade);
            Assert.AreEqual(pessoaView.DataNascimento, pessoaFisica.DataNascimento);
            Assert.AreEqual(pessoaView.TipoSexoID, pessoaFisica.TipoSexoID);
            Assert.AreEqual(pessoaView.TipoEstadoCivilID, pessoaFisica.TipoEstadoCivilID);
            Assert.AreEqual(pessoaView.TipoSanguineoValorID, pessoaFisica.TipoSanguineoValorID);
            Assert.AreEqual(pessoaView.FatorRHValorID, pessoaFisica.FatorRHValorID);
            Assert.AreEqual(pessoaView.TipoNecessidadeEspecialValorID, pessoaFisica.TipoNecessidadeEspecialValorID);
        }

        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_O_Telefone_Devem_Corresponder_Ao_Informado()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPessoaFisica());
            var pessoaView = PessoaView();

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaView.Telefones.First().DDD, pessoaFisica.Telefones.First().DDD);
            Assert.AreEqual(pessoaView.Telefones.First().Numero, pessoaFisica.Telefones.First().Numero);
            Assert.AreEqual(pessoaView.Telefones.First().TipoTelefoneValorID, pessoaFisica.Telefones.First().TipoTelefoneValorID);
           
        }


        [Test]
        public void Ao_Editar_Uma_Pessoa_Fisica_A_Situacao_Da_Mesma_Deve_Ser_Ativa()
        {
            var pessoaBD = ObterPessoaFisica();
            pessoaBD.SituacaoValorID = ESituacaoPessoa.PRÉ_CADASTRO;
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoaBD);
            var pessoaView = PessoaView();

            var pessoaFisica = service.Editar(pessoaView, usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPessoa.ATIVO, pessoaFisica.SituacaoValorID);
            

        }


        private PessoaFisica ObterPessoaFisica()
        {
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(PessoaBuilder
                    .CriarUmaNovaPessoa()
                    .ComCpfCnpj("01343252148")
                    .ComPessoaID(5)
                    .ComEmail("teste@crea.com.br")
                    .Criar())
                .Criar();
        }

        private PessoaFisica PessoaView()
        {
            return PessoaFisicaBuilder
                 .CriarUmaNovaPessoaFisica()
                 .ComDataEmissaoRG(Today.AddYears(-50))
                 .ComDataNascimento(Today.AddYears(-60))
                 .ComEstadoCivil(ETipoEstadoCivil.SOLTEIRO)
                 .ComFatorRH(EFatorRH.POSITIVO)
                 .ComMunicipioEleitoralID(1)
                 .ComMunicipioNaturalidadeID(1)
                 .ComNaturalidade("Naturalidade")
                 .ComNomeMae("Nome mãe")
                 .ComNomePai("Nome pai")
                 .ComNumeroTituloEleitoral("663311781902")
                 .ComOrgaoEmissorID(1)
                 .ComPaisNacionalidade(EPais.Brasil)
                 .ComPaisNaturalidade(EPais.Brasil)
                 .ComRg("139118871")
                 .ComSecaoEleitoral(048)
                 .ComSexo(ETipoSexo.MASCULINO)
                 .ComTipoNecessidadeEspecial(ETipoNecessidadeEspecial.NENHUMA)
                 .ComTipoSanguineo(ETipoSanguineo.O)
                 .ComUfRG(EUF.MS)
                 .ComZonaEleitoral(123)
                 .ComPessoa(PessoaBuilder
                     .CriarUmaNovaPessoa()
                     .ComPessoaID(10)
                     .ComCpfCnpj("94235276808")
                     .ComEmail("email@gmail.com")
                     .ComNome("Nome")
                     .ComSituacao(ESituacaoPessoa.ATIVO)
                     .AdicionarTelefone(TelefoneBuilder.CriarUmNovoTelefone()
                         .ComSituacao(ESituacaoTelefone.ATIVO)
                         .ComTipoTelefone(ETipoTelefone.CELULAR)
                         .ComDDD("67")
                         .ComNumero("99998877")
                         .Criar())
                     .AdicionarEndereco(EnderecoBuilder
                         .CriarUmNovoEndereco()
                         .ComBairro("Bairro")
                         .ComCaixaPostal("123")
                         .ComCep("12345789")                                                  
                         .ComLogradouro("Logradouro")
                         .ComMunicipio(MunicipioBuilder
                             .CriarUmNovoMunicipio()
                             .ComNome("Municipio")
                             .ComMunicipioID(1)
                             .ComUnidadeFederativa(UnidadeFederativaBuilder
                                 .CriarUmaNovaUnidadeFederativa()
                                 .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                                 .ComUf(EUF.MS.Descricao())
                                 .ComUnidadeFederativaID((int)EUF.MS)
                                 .Criar())
                             .Criar())
                         .ComNumero("123")
                         .ComPaisID(1)
                         .ComSituacao(ESituacaoEndereco.ATIVO)
                         .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                         .Criar())
                     .Criar())
                 .Criar();

        }

    }
}
