namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo4
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.Processo.Administrativo;
    using Builders.RecuperacaoCredito;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using global::Domain.Logic.Services.RecuperacaoCredito;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class RecuperacaoCreditoServicePasso4Test
    {
        private readonly IRecuperacaoCreditoService _service;
        private readonly Mock<IRecuperacaoCreditoRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { PessoaID = 3, UsuarioID = 6 };

        public RecuperacaoCreditoServicePasso4Test()
        {
            _repository = new Mock<IRecuperacaoCreditoRepository>();
            var calendarioRepository = new Mock<IRecuperacaoCreditoCalendarioRepository>();
            var pessoaRepository = new Mock<IPessoaRepository>();
            _repository.Setup(x => x.Atualizar(It.IsAny<RecuperacaoCredito>())).Returns(true);
            var processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            var documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            var documentoService = new Mock<IDocumentoService>();

            processoAdmService.Setup(x => x.Novo(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().ComProcessoAdministrativoID(5).Criar());

            _service = new RecuperacaoCreditoService(_repository.Object, calendarioRepository.Object, pessoaRepository.Object, processoAdmService.Object, documentoProcessoAdmService.Object, documentoService.Object, null);
        }

        [Test]
        public void Ao_Salvar_Passo_4_E_Não_Encontrar_A_Recuperação_De_Crédito_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var recuperacaoCredito = _service.SalvarPasso4(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo_4_E_A_Situação_Não_For_Pendente_Retornar_Quebra_De_Regra()
        {
            var recuperacao = RecuperacaoCreditoPJValida();
            recuperacao.SituacaoValorID = ESituacaoRecuperacaoCredito.ATIVA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo_4_E_Passo_Não_For_Assinatura_Retornar_Quebra_De_Regra()
        {
            var recuperacao = RecuperacaoCreditoPJValida();
            recuperacao.PassoValorID = EPassoRecuperacaoCredito.Passo_3________Parcelamento;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo_4_Deve_Retornar_Sucesso()
        {
            var recuperacao = RecuperacaoCreditoPJValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo_4_O_Proximo_Passo_Deve_Ser_Passo_5________Finalizar()
        {
            var recuperacao = RecuperacaoCreditoPJValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(RecuperacaoCreditoTela(), _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoRecuperacaoCredito.Passo_5________Finalizar, recuperacaoCredito.PassoValorID);
        }

        [Test]
        public void Ao_Salvar_Passo_4_O_Usuario_Representante_Legal_Deve_Ser_O_Mesmo_Do_Informado()
        {
            var recuperacao = RecuperacaoCreditoPJValida();
            var recuperacaoCreditoTela = RecuperacaoCreditoTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(recuperacaoCreditoTela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCreditoTela.UsuarioRepresentanteLegalID, recuperacaoCredito.UsuarioRepresentanteLegalID);
        }

        [Test]
        public void Ao_Salvar_Passo_4_A_Identificação_Do_Representante_Legal_Deve_Ser_A_Mesmo_Do_Informada()
        {
            var recuperacao = RecuperacaoCreditoPJValida();
            var recuperacaoCreditoTela = RecuperacaoCreditoTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(recuperacaoCreditoTela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCreditoTela.IdentificacaoRepresentanteLegal, recuperacaoCredito.IdentificacaoRepresentanteLegal);
        }

        [Test]
        public void Ao_Salvar_Passo_4_O_Usuario_Devedor_Deve_Ser_O_Mesmo_Do_Informado()
        {
            var recuperacao = RecuperacaoCreditoPJValida();
            var recuperacaoCreditoTela = RecuperacaoCreditoTela();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(recuperacaoCreditoTela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCreditoTela.UsuarioDevedorID, recuperacaoCredito.UsuarioDevedorID);
        }

        [Test]
        public void Ao_Salvar_Passo_4_O_Usuario_Colaborador_Deve_Ser_O_Mesmo_Do_Informado()
        {
            var recuperacaoCreditoTela = RecuperacaoCreditoTela();
            var recuperacao = RecuperacaoCreditoPJValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(recuperacaoCreditoTela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCreditoTela.UsuarioColaboradorCREAID, recuperacaoCredito.UsuarioColaboradorCREAID);
        }

        [Test]
        public void Ao_Salvar_Passo_4_O_Usuario_Primeira_Testemunha_Deve_Ser_O_Mesmo_Do_Informado()
        {
            var recuperacaoCreditoTela = RecuperacaoCreditoTela();
            var recuperacao = RecuperacaoCreditoPJValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(recuperacaoCreditoTela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCreditoTela.UsuarioPrimeiraTestemunhaID, recuperacaoCredito.UsuarioPrimeiraTestemunhaID);
        }

        [Test]
        public void Ao_Salvar_Passo_4_O_Usuario_Segunda_Testemunha_Deve_Ser_O_Mesmo_Do_Informado()
        {
            var recuperacaoCreditoTela = RecuperacaoCreditoTela();
            var recuperacao = RecuperacaoCreditoPJValida();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(recuperacao);

            var recuperacaoCredito = _service.SalvarPasso4(recuperacaoCreditoTela, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(recuperacaoCreditoTela.UsuarioSegundaTestemunhaID, recuperacaoCredito.UsuarioSegundaTestemunhaID);
        }

        private RecuperacaoCredito RecuperacaoCreditoTela()
        {
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComUsuarioRepresentanteLegalID(1)
                .ComIdentificacaoRepresentanteLegal("OAB12346")
                .ComUsuarioColaboradorCREAID(2)
                .ComUsuarioPrimeiraTestemunhaID(3)
                .ComUsuarioSegundaTestemunhaID(4)
                .Criar();
        }
        private RecuperacaoCredito RecuperacaoCreditoPJValida()
        {
            var calendario = RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComRecuperacaoCreditoCalendarioID(4)
                .ComExercicio(Today.Year)
                .ComDataInicio(Today.AddMonths(-1))
                .ComDataFim(Today.AddMonths(5))
                .ComDataLimiteDebito(new DateTime(Today.AddYears(-1).Year, 12, 31))
                .ComQuantidadeMaximaParcelas(12)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoRecuperacaoCreditoCalendario.ATIVO)
                .ComDataCadastro(Today)
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComCnpj("78232667000107")
                .ComNome("Devedor Teste")
                .ComRazaoSocial("Razao Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondencia()
                .ComAnuidadeDoExercicioEmAberto(500, calendario.DataLimiteDebito.Year)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(RecuperacaoCreditoTela().UsuarioRepresentanteLegalID ?? 0)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSenha("sdfsfafsdfdsfadsfs")
                .ComPessoaID(empresa.PessoaID)
                .ComUsuarioGrupoAcessoPerfilEmpresa()
                .ComEmail("teste@teste.com")
                .Criar();
            empresa.GrupoAcessos.Add(usuario.UsuarioGrupoAcessoPerfils.First().GrupoAcessoPerfil.GrupoAcesso);
            return RecuperacaoCreditoBuilder
                .CriarUmaNovaRecuperacaoCredito()
                .ComPessoa(empresa)
                .ComRazaoSocial(empresa.RazaoSocial)
                .ComRecuperacaoCreditoCalendario(calendario)
                .ComSituacao(ESituacaoRecuperacaoCredito.PENDENTE)
                .ComPasso(EPassoRecuperacaoCredito.Passo_4________Assinatura)
                .ComTipoDividaRecuperacaoCredito(ETipoDividaRecuperacaoCredito.Dívida_Ativa)
                .ComRecuperacaoCreditoID(1)
                .ComUsuarioCadastroID(12)
                .ComDataCadastro(Now)
                .Criar();
        }
    }
}