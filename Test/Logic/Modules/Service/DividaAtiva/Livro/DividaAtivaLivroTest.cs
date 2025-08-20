namespace Test.Logic.Modules.Service.DividaAtiva.Livro
{
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro.PessoaJuridica;
    using Test.Logic.Builders.Processo.Administrativo;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaLivroTest
    {
        private Mock<IDividaAtivaLivroRepository> repository;
        private Mock<IPessoaJuridicaRepository> pessoaJuridicaRepository;
        private Mock<INovoProcessoAdministrativoService> processoAdmService;
        private readonly IDividaAtivaLivroService service;

        private UsuarioLogado usuarioLogado = new UsuarioLogado {UsuarioID =  66, Nome = "Fulano", PerfilID =  EPerfil.DAT.ToInt16()};

        public DividaAtivaLivroTest()
        {
            repository = new Mock<IDividaAtivaLivroRepository>();
            repository.Setup(x => x.Inserir(It.IsAny<DividaAtivaLivro>())).Returns(true);
            repository.Setup(x => x.Atualizar(It.IsAny<DividaAtivaLivro>())).Returns(true);
            pessoaJuridicaRepository = new Mock<IPessoaJuridicaRepository>();
            pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterPJCREA());
            processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().ComProcessoAdministrativoID(1).Criar());
            service = new DividaAtivaLivroService(repository.Object,processoAdmService.Object,pessoaJuridicaRepository.Object);
            
        }

        [Test]
        public void Ao_Gerar_Um_Novo_Livro_E_Ja_Possuir_Um_Livro_Ativo_Cadastrado_Para_O_Exercicio_Informado_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoParaExercicio(It.IsAny<int>())).Returns(true);
            var livro = service.Novo(Today.Year, usuarioLogado);

            Assert.False(livro.EhValido,livro.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Um_Novo_Livro_E_Informar_Um_Exercicio_Menor_Que_O_Atual_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ExisteAtivoParaExercicio(It.IsAny<int>())).Returns(false);
            var livro = service.Novo(Today.AddYears(-1).Year, usuarioLogado);

            Assert.False(livro.EhValido, livro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Novo_Livro_O_Mesmo_Deve_Ficar_Com_A_Situacao_Ativo()
        {
            repository.Setup(x => x.ExisteAtivoParaExercicio(It.IsAny<int>())).Returns(false);
            var livro = service.Novo(Today.Year, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaLivro.ATIVO,livro.SituacaoValorID);
        }


        [Test]
        public void Ao_Gerar_Um_Novo_Livro_O_Mesmo_Deve_Possuir_O_Campo_Processo_ADM_Preenchido()
        {
            repository.Setup(x => x.ExisteAtivoParaExercicio(It.IsAny<int>())).Returns(false);
            var livro = service.Novo(Today.Year, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.True(livro.ProcessoAdministrativoID > 0);
        }

        [Test]
        public void Ao_Gerar_Um_Novo_Livro_O_Exercico_Deve_Ser_O_Igual_Ao_Informadao()
        {
            repository.Setup(x => x.ExisteAtivoParaExercicio(It.IsAny<int>())).Returns(false);

            var exercico = Today.Year;
            var livro = service.Novo(exercico, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.AreEqual(exercico, livro.Exercicio);
        }

        [Test]
        public void Ao_Gerar_Um_Novo_Livro_O_Usuario_De_Cadastro_Deve_Ser_O_Igual_Ao_Logado()
        {
            repository.Setup(x => x.ExisteAtivoParaExercicio(It.IsAny<int>())).Returns(false);

            var exercico = Today.Year;
            var livro = service.Novo(exercico, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, livro.UsuarioCadastroID);
        }

        [Test]
        public void Ao_Gerar_Um_Novo_Livro_A_Data_Do_Cadastro_Deve_Ser_O_Igual_A_Atual()
        {
            repository.Setup(x => x.ExisteAtivoParaExercicio(It.IsAny<int>())).Returns(false);

            var exercico = Today.Year;
            var livro = service.Novo(exercico, usuarioLogado);

            Assert.True(livro.EhValido, livro.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, livro.DataCadastro.Date);
        }



        private PessoaJuridica ObterPJCREA()
        {
            return PessoaJuridicaBuilder
                .CriarUmaNovaPessoaJuridica()
                .ComNome(EPessoaRestritaECREA.CREA.Descricao())
                .ComPessoaID(EPessoaRestritaECREA.CREA.ToInt32())
                .ComCnpj("35553013000172")
                .Criar();
        }
    }
}
