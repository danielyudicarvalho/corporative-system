using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.Receituario;
using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
using Domain.Logic.Interfaces.Service.Modules.Receiturario;
using Domain.Logic.Services.Receiturario;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Art;
using Test.Logic.Builders.Cadastro;
using Test.Logic.Builders.Cadastro.Endereco;
using Test.Logic.Builders.Cadastro.PessoaFisica;
using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
using Test.Logic.Builders.Receituario.ReceitaAgronomica;

namespace Test.Logic.Modules.Service.Receituario.Emissao
{
    using static System.DateTime;

    [TestFixture]
    public partial class EmissaoDeReceitaAgronomicaTest
    {
        private IReceitaAgronomicaService service;
        private readonly Mock<IReceitaAgronomicaRepository> repository;
        private readonly Mock<IProfissionalSistemaRepository> profissionalSistemaRepository;

        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado {UsuarioID = 5, PessoaID = 5, PerfilID = EPerfil.PROFISSIONAL_DO_SISTEMA.ToInt16()};

        public EmissaoDeReceitaAgronomicaTest()
        {
            repository = new Mock<IReceitaAgronomicaRepository>();
            repository.Setup(x => x.AtualizarComExclusao(It.IsAny<global::Domain.Logic.Entities.Receituario.ReceitaAgronomica>())).Returns(true);
            repository.Setup(x => x.Inserir(It.IsAny<global::Domain.Logic.Entities.Receituario.ReceitaAgronomica>())).Returns(true);
            repository.Setup(x => x.Atualizar(It.IsAny<global::Domain.Logic.Entities.Receituario.ReceitaAgronomica>())).Returns(true);

            profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();

            service = new ReceitaAgronomicaService(repository.Object,profissionalSistemaRepository.Object);
        }
        
        private ReceitaAgronomicaProdutor ProdutorValidoEmissao()
        {
            return ReceitaAgronomicaProdutorBuilder.CriarUmaNovaReceitaAgronomicaProdutorBuilder()
                .ComCpfCnpj("85825705384")
                .ComInscricaoEstadual("286226014")
                .ComLocalizacao("Localização")
                .ComMunicipioID(158)
                .ComNome("Nome teste")
                .ComPropriedade("Propriedade")
                .Criar();
        }

        private ProfissionalSistema ProfissionalValidoParaEmissao()
        {
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarART(ArtBuilder.CriarUmaNovaArt()
                    .ComArtID(150)
                    .ComSituacao(ESituacaoART.ATIVA)
                    .ComSaldoRA(20)
                    .ComQtdMaximaRA(51)
                    .ComDataValidadeSaldoRA(Today.AddDays(1))
                    .Criar())
                .AdicionarMovimentoRA(ProfissionalSistemaMovimentoRABuilder.CriarUmNovoMovimentoRA()
                    .ComArtID(150)
                    .ComQuantidade(51)
                    .ComQuantidadeAtual(51)
                    .Criar())
                .AdicionarMovimentoRA(ProfissionalSistemaMovimentoRABuilder.CriarUmNovoMovimentoRA()
                    .ComArtID(150)
                    .ComQuantidade(-31)
                    .ComQuantidadeAtual(20)
                    .Criar()
                )
                .ComPessoaID(5)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComTipoProfissional(ETipoProfissional.Registro)
                .ComNumeroDeRegistro("123456")
                .ComPontuacao(10)
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("123456")
                .ComTituloSuperiorDefinitivoValido()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloQueEmiteRA()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 600,
                    ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(PessoaFisicaBuilder
                    .CriarUmaNovaPessoaFisica()
                    .ComUsuario()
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
                        .ComPessoaID(5)
                        .ComCpfCnpj("94235276808")
                        .ComEmail("email@gmail.com")
                        .ComNome("Nome")
                        .ComSituacao(ESituacaoPessoa.ATIVO)
                        .AdicionarTelefone(TelefoneBuilder
                            .CriarUmNovoTelefone()
                            .ComNumero("12345621")
                            .ComSituacao(ESituacaoTelefone.ATIVO)
                            .ComDDD("67")
                            .ComTipoTelefone(ETipoTelefone.CELULAR)
                            .Criar())
                        .AdicionarEndereco(EnderecoBuilder
                            .CriarUmNovoEndereco()
                            .ComBairro("Bairro")
                            .ComCaixaPostal("123")
                            .ComCep("12345789")
                            .ComEnderecoID(1)
                            .ComLogradouro("Logradouro")
                            .ComMunicipio(MunicipioBuilder
                                .CriarUmNovoMunicipio()
                                .ComNome("Municipio")
                                .ComMunicipioID(1)
                                .ComUnidadeFederativa(UnidadeFederativaBuilder
                                    .CriarUmaNovaUnidadeFederativa()
                                    .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                                    .ComUf(EUF.MS.Descricao())
                                    .ComUnidadeFederativaID((int) EUF.MS)
                                    .Criar())
                                .Criar())
                            .ComNumero("123")
                            .ComPaisID(1)
                            .ComSituacao(ESituacaoEndereco.ATIVO)
                            .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();
        }
    }
}
