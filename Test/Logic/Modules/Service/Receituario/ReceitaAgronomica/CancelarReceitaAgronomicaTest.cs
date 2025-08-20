namespace Test.Logic.Modules.Service.Receituario.ReceitaAgronomica
{
    using System.Linq;
    using Commons.Util;
    using global:: Domain.Logic.ConstantTypes;
    using global:: Domain.Logic.ConstantTypes.Cadastro;
    using global:: Domain.Logic.ConstantTypes.Financeiro;
    using global:: Domain.Logic.Entities.Autenticacao;
    using global:: Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global:: Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global:: Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using global:: Domain.Logic.Interfaces.Service.Modules.Receiturario;
    using global:: Domain.Logic.Services.Receiturario;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Art;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.Endereco;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Receituario.ReceitaAgronomica;
    using static System.DateTime;

    [TestFixture]
    public class CancelarReceitaAgronomicaTest
    {
        private readonly IReceitaAgronomicaService _service;
        private readonly Mock<IReceitaAgronomicaRepository> _repositorio;
        private readonly Mock<IProfissionalSistemaRepository> profissionlaRepository;
        private readonly UsuarioLogado _usuarioLogado;

        public CancelarReceitaAgronomicaTest()
        {
            _repositorio = new Mock<IReceitaAgronomicaRepository>();
            profissionlaRepository = new Mock<IProfissionalSistemaRepository>();
            ConfigurarMock();
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "31061756211",
                Email = "teste@teste.com.br",
                GrupoAcessoID = 1,
                UsuarioID = 33,
                PessoaID = 36
            };

            _service = new ReceitaAgronomicaService(_repositorio.Object,profissionlaRepository.Object);
        }

        [Test]
        public void Dada_Uma_Receita_Agronômica_Com_A_Situação_Diferente_De_Ativa_Não_Deve_Realizar_O_Cancelamento()
        {
            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.CANCELADO)
                .ComMotivoCancelamento("Teste")
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgronomica);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.False(receitaAgronomica.EhValido, receitaAgronomica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Receita_Agronômica_Sem_Motivo_De_Cancelamento_Não_Deve_Realizar_O_Cancelamento()
        {
            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgronomica);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.False(receitaAgronomica.EhValido, receitaAgronomica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Receita_Agronômica_Deve_Estar_Com_A_Situação_De_Cancelada()
        {
            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgronomica);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.AreEqual(receitaAgronomica.SituacaoValorID, ESituacaoReceituario.CANCELADO);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Receita_Agronômica_Deve_Conter_Motivo_Do_Cancelamento()
        {
            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgronomica);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(!string.IsNullOrWhiteSpace(receitaAgronomica.MotivoCancelamento));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Receita_Agronômica_Deve_Conter_A_Data_Do_Cancelamento()
        {
            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgronomica);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(receitaAgronomica.DataCancelamento.HasValue);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Receita_Agronômica_Deve_Conter_A_Data_Do_Cancelamento_Válida()
        {
            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgronomica);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(receitaAgronomica.DataCancelamento.HasValue);
            Assert.AreEqual(receitaAgronomica.DataCancelamento.Value.Date, Today);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Receita_Agronômica_Deve_Conter_O_Usuario_Do_Cancelamento()
        {
            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(receitaAgronomica);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(receitaAgronomica.UsuarioCancelamentoID.HasValue);
        }

        [Test]
        public void Ao_Cancelar_Uma_Receita_Que_Esta_Vinculada_A_Uma_Art_Que_Nao_Esta_Mais_Ativa_Nao_Deve_Ocorrer_Estorno_De_Saldo_RA()
        {

            var raBD = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComArt(ArtBuilder.CriarUmaNovaArt()
                    .ComArtID(150)
                    .ComSituacao(ESituacaoART.BAIXADA)
                    .ComSaldoRA(0)
                    .ComQtdMaximaRA(51)
                    .ComDataValidadeSaldoRA(Today.AddDays(1))
                    .Criar())
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();

            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComMotivoCancelamento("Teste")
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(raBD);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(receitaAgronomica.UsuarioCancelamentoID.HasValue);
            Assert.AreEqual(0,receitaAgronomica.Art.SaldoRA);
        }

        [Test]
        public void Ao_Cancelar_Uma_Receita_Que_Esta_Vinculada_A_Uma_Art_Ativa_Que_Data_Validade_Do_Saldo_Eh_Menor_Que_Hoje_Nao_Deve_Ocorrer_Estorno_De_Saldo_RA()
        {

            var raBD = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComArt(ArtBuilder.CriarUmaNovaArt()
                    .ComArtID(150)
                    .ComSituacao(ESituacaoART.ATIVA)
                    .ComSaldoRA(20)
                    .ComQtdMaximaRA(51)
                    .ComDataValidadeSaldoRA(Today.AddDays(-1))
                    .Criar())
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();

            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComMotivoCancelamento("Teste")
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(raBD);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(receitaAgronomica.UsuarioCancelamentoID.HasValue);
            Assert.AreEqual(20, receitaAgronomica.Art.SaldoRA);
        }

        [Test]
        public void Ao_Cancelar_Uma_Receita_Que_Esta_Vinculada_A_Uma_Art_Ativa_Que_A_Data_Validade_Do_Saldo_Maior_Ou_Igual_A_Hoje_Deve_Ocorrer_Estorno_De_Saldo_RA()
        {

            var raBD = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComArt(ArtBuilder.CriarUmaNovaArt()
                    .ComArtID(150)
                    .ComSituacao(ESituacaoART.ATIVA)
                    .ComSaldoRA(20)
                    .ComQtdMaximaRA(51)
                    .ComDataValidadeSaldoRA(Today.AddDays(1))
                    .Criar())
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();

            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComMotivoCancelamento("Teste")
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(raBD);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(receitaAgronomica.UsuarioCancelamentoID.HasValue);
            Assert.AreEqual(21, receitaAgronomica.ProfissionalSistema.Arts.First(x=>x.ArtID == receitaAgronomica.ArtID).SaldoRA);
        }

        [Test]
        public void Ao_Cancelar_Uma_Receita_Que_Esta_Vinculada_A_Uma_Art_Ativa_Que_A_Data_Validade_Do_Saldo_Maior_Ou_Igual_A_Hoje_Deve_Ocorrer_O_Movimento_De_Estorno_De_Saldo_RA()
        {

            var raBD = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComSituacao(ESituacaoReceituario.ATIVO)
                .ComMotivoCancelamento("Teste")
                .ComArt(ArtBuilder.CriarUmaNovaArt()
                    .ComArtID(150)
                    .ComSituacao(ESituacaoART.ATIVA)
                    .ComSaldoRA(20)
                    .ComQtdMaximaRA(51)
                    .ComDataValidadeSaldoRA(Today.AddDays(1))
                    .Criar())
                .ComProfissionalSistema(ProfissionalValidoParaEmissao())
                .Criar();

            var receitaAgronomica = ReceitaAgronomicaBuilder
                .CriarUmaNovaReceitaAgronomica()
                .ComMotivoCancelamento("Teste")
                .Criar();
            _repositorio.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(raBD);

            receitaAgronomica = _service.Cancelar(receitaAgronomica, _usuarioLogado);

            Assert.True(receitaAgronomica.UsuarioCancelamentoID.HasValue);
            Assert.AreEqual(21, receitaAgronomica.ProfissionalSistema.Arts.First(x => x.ArtID == receitaAgronomica.ArtID).SaldoRA);
            Assert.True(receitaAgronomica.ProfissionalSistema.MovimentosReceitasAgronomicas.Last().Descricao.Contains("Cancelamento RA "));
            Assert.AreEqual(1,receitaAgronomica.ProfissionalSistema.MovimentosReceitasAgronomicas.Last().Quantidade);

        }


        private void ConfigurarMock()
        {
            _repositorio.Setup(_ => _.Atualizar(It.IsAny<global::Domain.Logic.Entities.Receituario.ReceitaAgronomica>())).Returns(true);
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
                                    .ComUnidadeFederativaID((int)EUF.MS)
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