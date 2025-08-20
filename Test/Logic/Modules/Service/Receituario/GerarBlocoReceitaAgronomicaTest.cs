namespace Test.Logic.Modules.Service.Receituario
{
    using Builders.Art;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Receituario;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Receituario;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using global::Domain.Logic.Interfaces.Service.Modules.Receiturario;
    using global::Domain.Logic.Services.Receiturario.Bloco;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarBlocoReceitaAgronomicaTest : BaseServiceTest
    {
        private readonly IBlocoReceitaAgronomicaService _service;
        private readonly Mock<IArtRepository> _artRepository;
        private readonly Mock<IProfissionalSistemaRepository> _profissionalSistemaRepository;
        private readonly Mock<INumeroBlocoReceitaAgronomicaRepository> _numeroBlocoReceitaAgronomicaRepository;

        public GerarBlocoReceitaAgronomicaTest()
        {
            var repository = new Mock<IBlocoReceitaAgronomicaRepository>();
            _artRepository = new Mock<IArtRepository>();
            _profissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            _numeroBlocoReceitaAgronomicaRepository = new Mock<INumeroBlocoReceitaAgronomicaRepository>();

            repository.Setup(_ => _.Inserir(It.IsAny<BlocoReceitaAgronomica>())).Returns(true);

            _service = new BlocoReceitaAgronomicaService(repository.Object, _artRepository.Object, _profissionalSistemaRepository.Object, _numeroBlocoReceitaAgronomicaRepository.Object);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_O_Usuário_Logado_Seja_Funcionário_Do_CREA_E_O_Profissional_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var blocoTela = BlocoReceitaAgronomicaTela();
            blocoTela.ProfissionalID = 0;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(blocoTela, _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_O_Usuário_Logado_Seja_Funcionário_Do_CREA_E_O_Profissional_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_O_Profissional_Informado_Não_Possua_Título_Válido_Para_Emitir_RA_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarBlocoReceita();
            profissionalSistema.Titulos.Clear();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_O_Profissional_Informado_Não_Possua_Título_Válido_Para_Emitir_RA_Mas_Possua_Restrição_Ativa_Para_Emitir_RA_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ProfissionalSistemaValidoParaGerarBlocoReceita();
            profissionalSistema.Titulos.Clear();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA)
                .Criar();
            profissionalSistema.Restricoes.Add(restricao);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissionalSistema);
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_O_Número_Da_ART_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var blocoTela = BlocoReceitaAgronomicaTela();
            blocoTela.NumeroArt = null;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(blocoTela, _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_A_ART_Informada_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var blocoTela = BlocoReceitaAgronomicaTela();
            blocoTela.NumeroArt = null;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>()));

            var bloco = _service.Gerar(blocoTela, _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_A_ART_Não_Pertença_Ao_Profissional_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            art.ProfissionalID += 10;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_A_ART_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            art.SituacaoValorID = ESituacaoART.CANCELADA;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_A_ART_Não_Possua_Saldo_Gerado_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            art.QtdMaximaRA = null;
            art.SaldoRA = null;
            art.DataValidadeSaldoRA = null;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_A_ART_Já_Possua_Bloco_De_Receita_Emitido_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            var blocoAtivo = BlocoReceitaAgronomicaBuilder
                .CriarUmNovoBlocoReceitaAgronomica()
                .ComSituacao(ESituacaoBlocoReceitaAgronomica.ATIVO)
                .Criar();
            art.BlocosReceitaAgronomica.Add(blocoAtivo);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_A_ART_Já_Tenha_Utilizado_Parte_Do_Saldo_Para_Emissão_De_RA_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            art.QtdMaximaRA = 50;
            art.SaldoRA = art.QtdMaximaRA - 10;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Em_Que_O_Saldo_De_RA_Da_ART_Tenha_Vencido_Deve_Retornar_Quebra_De_Regra()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            art.DataValidadeSaldoRA = Today.AddDays(-1);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.False(bloco.EhValido, bloco.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_O_Campo_NumeroArt_E_ProfissionalID_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var blocoTela = BlocoReceitaAgronomicaTela();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(blocoTela, _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(blocoTela.ProfissionalID, bloco.ProfissionalID);
            Assert.AreEqual(blocoTela.NumeroArt, bloco.NumeroArt);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_Os_Dados_Do_Profissional_Salvos_Na_Receita_Devem_Corresponder_Aos_Do_Cadastro_Do_Profissional()
        {
            var profissional = ProfissionalSistemaValidoParaGerarBlocoReceita();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(profissional.Cpf, bloco.CpfProfissional);
            Assert.AreEqual(profissional.Nome, bloco.NomeProfissional);
            Assert.AreEqual(profissional.NumeroRegistro ?? profissional.NumeroVisto, bloco.NumeroRegistroVisto);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_Os_Dados_Da_ART_Salvos_Na_Receita_Devem_Corresponder_Aos_Do_Cadastro_Da_ART()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(art.ArtID, bloco.ArtID);
            Assert.AreEqual(art.Numero, bloco.NumeroArt);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_O_Bloco_Deve_Possuir_Números()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.True(bloco.Numeros.Any());
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_O_Bloco_Deve_Possuir_A_Quantidade_De_Números_De_Acordo_Com_O_Saldo_De_RA_Da_ART()
        {
            var art = ArtValidaParaGerarBlocoReceita();
            var saldo = art.SaldoRA;
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(art);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(saldo, bloco.Numeros.Count);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_O_Bloco_Não_Deve_Possuir_Números_Duplicados()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.False(bloco.Numeros.GroupBy(numero => numero.NumeroReceita).Any(numero => numero.Count() > 1));
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_Em_Que_O_Profissional_Já_Possua_Números_Gerados_O_Bloco_Deve_Possuir_Números_Iniciando_Apartir_Da_Maior_Numeração_Anterior()
        {
            var profissional = ProfissionalSistemaValidoParaGerarBlocoReceita();
            const int maiorNumeracao = 153;
            var numeroGerado = $"{maiorNumeracao:0000}{Today.Year}{profissional.PessoaID:000000}";
            var primeiroNumero = $"{maiorNumeracao + 1:0000}{Today.Year}{profissional.PessoaID:000000}";
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(profissional);
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());
            _numeroBlocoReceitaAgronomicaRepository.Setup(_ => _.ObterMaiorNumeroGeradoNoExercicioPorProfissional(It.IsAny<int>())).Returns(numeroGerado);

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(primeiroNumero, bloco.Numeros.First().NumeroReceita);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_A_ART_Deve_Ser_Baixada()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoART.BAIXADA, bloco.Art.SituacaoValorID);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_A_ART_Deve_Ter_Seu_Saldo_Zerado()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(0, bloco.Art.SaldoRA);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_O_Campo_Período_De_Emissão_Deve_Estar_Preenchido_E_Deve_Ser_Valido()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, bloco.PeriodoEmissao.Date);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_A_Situação_Do_Bloco_Deve_Ser_Ativo()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBlocoReceitaAgronomica.ATIVO, bloco.SituacaoValorID);
        }

        [Test]
        public void Dado_Gerar_Bloco_De_Receita_Agronômica_Realizado_Os_Campos_De_Cadastro_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            _profissionalSistemaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaValidoParaGerarBlocoReceita());
            _artRepository.Setup(_ => _.ObterPorNumero(It.IsAny<string>())).Returns(ArtValidaParaGerarBlocoReceita());

            var bloco = _service.Gerar(BlocoReceitaAgronomicaTela(), _usuarioLogado);

            Assert.True(bloco.EhValido, bloco.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, bloco.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, bloco.UsuarioCadastroID);
        }

        private BlocoReceitaAgronomica BlocoReceitaAgronomicaTela()
        {
            return BlocoReceitaAgronomicaBuilder
                .CriarUmNovoBlocoReceitaAgronomica()
                .ComNumeroArt(ArtValidaParaGerarBlocoReceita().Numero)
                .ComProfissionalID(_usuarioLogado.PessoaID)
                .Criar();
        }
        private ProfissionalSistema ProfissionalSistemaValidoParaGerarBlocoReceita()
        {
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional Sistema")
                .ComCpf(_usuarioLogado.CPF)
                .ComNumeroDeRegistro("123456")
                .ComTituloQueEmiteRA()
                .Criar();
        }
        private Art ArtValidaParaGerarBlocoReceita()
        {
            var profissional = ProfissionalSistemaValidoParaGerarBlocoReceita();
            var movimentoRA = ProfissionalSistemaMovimentoRABuilder
                .CriarUmNovoMovimentoRA()
                .ComQuantidade(100)
                .ComQuantidadeAtual(100)
                .Criar();
            profissional.MovimentosReceitasAgronomicas.Add(movimentoRA);

            return ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(10)
                .ComNumero($"{Today.Year}6546456465465")
                .ComProfissional(profissional)
                .ComDataConclusao(Today)
                .ComQtdMaximaRA(movimentoRA.Quantidade)
                .ComSaldoRA(movimentoRA.Quantidade)
                .ComDataValidadeSaldoRA(Today)
                .ComSituacao(ESituacaoART.ATIVA)
                .Criar();
        }
    }
}