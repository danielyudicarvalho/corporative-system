namespace Test.Logic.Modules.Service.RecuperacaoCredito.Passo1
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.RecuperacaoCredito;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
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
    public class RecuperacaoCreditoServicePasso1Test
    {
        private readonly IRecuperacaoCreditoService _service;
        private readonly Mock<IPessoaRepository> _pessoaRepository;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { PessoaID = 3, UsuarioID = 6 };

        public RecuperacaoCreditoServicePasso1Test()
        {
            var repository = new Mock<IRecuperacaoCreditoRepository>();
            var calendarioRepository = new Mock<IRecuperacaoCreditoCalendarioRepository>();
            calendarioRepository.Setup(x => x.ObterCalendarioVigente()).Returns(ObterCalendarioValido());
            _pessoaRepository = new Mock<IPessoaRepository>();
            repository.Setup(x => x.Inserir(It.IsAny<RecuperacaoCredito>())).Returns(true);
            var processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            var documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            var documentoService = new Mock<IDocumentoService>();

            _service = new RecuperacaoCreditoService(repository.Object, calendarioRepository.Object, _pessoaRepository.Object, processoAdmService.Object, documentoProcessoAdmService.Object, documentoService.Object, null);
        }

        [Test]
        public void Ao_Salvar_Passo1_E_Não_Encontrar_O_Devedor_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var pessoaID = 0;

            var tipo = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_O_CpfCnpj_Deve_Estar_Preenchido()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;

            var pessoa = ObterProfissionalValido();

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoa.CpfCnpj, recuperacaoCredito.CpfCnpj, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_O_Nome_Deve_Estar_Preenchido()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;

            var pessoa = ObterProfissionalValido();

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoa.Nome, recuperacaoCredito.Nome, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_O_TipoDividaRecuperacaoCreditoValorID_Deve_Estar_Preenchido()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;

            var pessoa = ObterProfissionalValido();

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(tipo, recuperacaoCredito.TipoDividaRecuperacaoCreditoValorID, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_A_Situação_Deve_Ser_Pendente()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterProfissionalValido());

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoRecuperacaoCredito.PENDENTE, recuperacaoCredito.SituacaoValorID, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_O_Passo_2___Dívida_Deve_Ser_Pendente()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Processo_de_Auto_de_Infração;

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterProfissionalValido());

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoRecuperacaoCredito.Passo_2________Dívida, recuperacaoCredito.PassoValorID, recuperacaoCredito.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Salvar_Passo1_Do_Tipo_Anuidade_PF_E_Não_Selecionar_Uma_Anuidade_Retornar_Quebra_De_Regra()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Anuidade;

            var pessoa = ObterProfissionalValido();

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_1_De_Uma_Recuperação_De_Crédito_De_Anuidade_PF_Em_Que_A_Anuidade_Selecionada_Não_Seja_Do_Tipo_Integral_Deve_Retornar_Quebra_De_Regra()
        {
            var profissionalSistema = ObterProfissionalValido();
            profissionalSistema.AnuidadesProfissional.ToList().ForEach(anuidade => anuidade.TipoAnuidadeValorID = ETipoAnuidade.Complementar);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissionalSistema);

            var recuperacaoCredito = _service.SalvarPasso1(profissionalSistema.PessoaID, ETipoDividaRecuperacaoCredito.Anuidade, profissionalSistema.AnuidadesProfissional.First().AnuidadeProfissionalID, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_Do_Tipo_Anuidade_PF_Deve_Possuir_Anuidade_Ativa_Na_Colecao()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Anuidade;

            var pessoa = ObterProfissionalValido();

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, pessoa.AnuidadesProfissional.First().AnuidadeProfissionalID, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.Any(), recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_Do_Tipo_Anuidade_PJ_E_Não_Selecionar_Uma_Anuidade_Retornar_Quebra_De_Regra()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Anuidade;

            var pessoa = ObterEmpresaValida();

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, null, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Passo_1_De_Uma_Recuperação_De_Crédito_De_Anuidade_PJ_Em_Que_A_Anuidade_Selecionada_Não_Seja_Do_Tipo_Integral_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = ObterEmpresaValida();
            empresaSistema.AnuidadesEmpresa.ToList().ForEach(anuidade => anuidade.TipoAnuidadeValorID = ETipoAnuidade.Complementar);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(empresaSistema);

            var recuperacaoCredito = _service.SalvarPasso1(empresaSistema.PessoaID, ETipoDividaRecuperacaoCredito.Anuidade, empresaSistema.AnuidadesEmpresa.First().AnuidadeEmpresaID, _usuarioLogado);

            Assert.False(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Salvar_Passo1_Do_Tipo_Anuidade_PJ_Deve_Possuir_Anuidade_Ativa_Na_Colecao()
        {
            var pessoaID = 1;

            var tipo = ETipoDividaRecuperacaoCredito.Anuidade;

            var pessoa = ObterEmpresaValida();

            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);

            var recuperacaoCredito = _service.SalvarPasso1(pessoaID, tipo, pessoa.AnuidadesEmpresa.First().AnuidadeEmpresaID, _usuarioLogado);

            Assert.True(recuperacaoCredito.EhValido, recuperacaoCredito.ObterMensagensPorExtenso());
            Assert.True(recuperacaoCredito.AnuidadesAtivas.Any(), recuperacaoCredito.ObterMensagensPorExtenso());
        }

        private RecuperacaoCreditoCalendario ObterCalendarioValido()
        {
            return RecuperacaoCreditoCalendarioBuilder
                .CriarUmaNovaRecuperacaoCreditoCalendarioBuilder()
                .ComRecuperacaoCreditoCalendarioID(4)
                .ComExercicio(Today.Year)
                .ComDataInicio(Today.AddMonths(-1))
                .ComDataFim(Today.AddMonths(5))
                .ComDataLimiteDebito(new DateTime(Today.AddYears(-1).Year, (int)EMes.DEZEMBRO, 1).LastDayOfMonth())
                .ComQuantidadeMaximaParcelas(12)
                .ComUsuarioCadastroID(5)
                .ComSituacaoValorID(ESituacaoRecuperacaoCreditoCalendario.ATIVO)
                .ComDataCadastro(Today)
                .Criar();
        }
        private ProfissionalSistema ObterProfissionalValido()
        {
            var calendario = ObterCalendarioValido();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("37794615879")
                .ComNome("Devedor Teste")
                .ComPessoaID(66)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioEmAberto(500, calendario.DataLimiteDebito.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
        }
        private EmpresaSistema ObterEmpresaValida()
        {
            var calendario = ObterCalendarioValido();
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
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComSenha("sdfsfafsdfdsfadsfs")
                .ComPessoaID(empresa.PessoaID)
                .ComUsuarioGrupoAcessoPerfilEmpresa()
                .ComEmail("teste@teste.com")
                .Criar();
            empresa.GrupoAcessos.Add(usuario.UsuarioGrupoAcessoPerfils.First().GrupoAcessoPerfil.GrupoAcesso);
            return empresa;
        }
    }
}