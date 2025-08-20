namespace Test.Logic.Modules.Service.Cadastro
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro;
    using Infra.Architecture;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class PessoaServiceTest : BaseServiceTest
    {
        private readonly IPessoaService _service;
        private readonly Mock<IPessoaRepository> _repository;
        private readonly Mock<IPessoaFisicaRepository> _repositoryPessoaFisica;
        private readonly Mock<IPessoaLogEmailRepository> _repositoryPessoaLogEmail;
        private const string NovoEmail = "emailnovo@gmail.com";

        public PessoaServiceTest()
        {
            _repository = new Mock<IPessoaRepository>();
            _repositoryPessoaLogEmail = new Mock<IPessoaLogEmailRepository>();
            var bancoRepository = new Mock<IBancoRepository>();
            _repositoryPessoaFisica = new Mock<IPessoaFisicaRepository>();
            var configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            var mensagemPadraoService = new Mock<IMensagemPadraoService>();

            ConfigurarMock(configuracaoSistemaService, mensagemPadraoService);

            var enviarEmail = new EnviarEmail(configuracaoSistemaService.Object, mensagemPadraoService.Object);
            _service = new PessoaService(_repository.Object, enviarEmail, _repositoryPessoaLogEmail.Object, bancoRepository.Object, _repositoryPessoaFisica.Object);
        }

        [Test]
        public void Dado_Uma_Pessoa_Sem_PessoaID_Ao_Chamar_O_Método_GerarLogEmail_Não_Deve_Gerar_Log()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComEmail("teste@gmail.com")
                .ComPessoaID(0)
                .Criar();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            _service.GerarLogEmail(pessoa, NovoEmail, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Email_Inválido_Ao_Chamar_O_Método_GerarLogEmail_Não_Deve_Gerar_Log()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComEmail("teste@gmail.com")
                .ComPessoaID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            _service.GerarLogEmail(pessoa, string.Empty, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Email_Válido_Já_Utilizado_Por_Outra_Pessoa_Ao_Chamar_O_Método_GerarLogEmail_Não_Deve_Gerar_Log()
        {
            var pessoaFisicaPorEmail = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComEmail("teste@gmail.com")
                .ComPessoaID(1)
                .Criar();
            _repositoryPessoaFisica.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>())).Returns(pessoaFisicaPorEmail);

            _service.GerarLogEmail(pessoa, NovoEmail, _usuarioLogado);

            Assert.False(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Pessoa_Que_Ja_Possua_Log_Com_A_Situação_PENDENTE_Ao_Chamar_O_Método_GerarLogEmail_Deve_Gerar_Log_E_Cancelar_O_PENDENTE()
        {
            var logEmailPendente = PessoaLogEmailBuilder
                .CriaUmNovoLog()
                .ComSituacaoEmail(ESituacaoEmail.PENDENTE)
                .ComPessoaID(1)
                .Criar();
            var pessoa = PessoaBuilder.CriarUmaNovaPessoa()
                .ComEmail("teste@gmail.com")
                .ComPessoaID(1)
                .Criar();
            pessoa.LogEmails.Add(logEmailPendente);
            _repositoryPessoaFisica.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            _service.GerarLogEmail(pessoa, NovoEmail, _usuarioLogado);
            var ultimoLog = pessoa.LogEmails.Last();

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.True(pessoa.LogEmails.Any(l => l.Chave != ultimoLog.Chave) && pessoa.LogEmails.Where(l => l.Chave != ultimoLog.Chave).All(l => l.SituacaoEmailValorID == ESituacaoEmail.SUBSTITUÍDO));
        }

        [Test]
        public void Dado_Log_Gerado_A_Situação_Inicial_Deve_Ser_PENDENTE()
        {
            var pessoa = PessoaBuilder.CriarUmaNovaPessoa()
                .ComEmail("teste@gmail.com")
                .ComPessoaID(1)
                .Criar();
            _repositoryPessoaFisica.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            _service.GerarLogEmail(pessoa, NovoEmail, _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoa.LogEmails.Last().SituacaoEmailValorID, ESituacaoEmail.PENDENTE, pessoa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Log_Gerado_O_Novo_Email_Deve_Corresponder_Ao_Email_Informado()
        {
            var pessoa = PessoaBuilder.CriarUmaNovaPessoa()
                .ComEmail("teste@gmail.com")
                .ComPessoaID(1)
                .Criar();
            _repositoryPessoaFisica.Setup(_ => _.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));
            _service.GerarLogEmail(pessoa, NovoEmail, _usuarioLogado);

            Assert.True(pessoa.EhValido, pessoa.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoa.LogEmails.Last().EmailNovo, NovoEmail, pessoa.ObterMensagensPorExtenso());
        }

        //Ativação
        [Test]
        public void Dado_Um_Link_Cujo_O_Log_Não_Esteja_Com_A_Situação_PENDENTE_Não_Deve_Trocar_O_Email()
        {
            var pessoaLogEmail = PessoaLogEmailBuilder
                .CriaUmNovoLog()
                .ComSituacaoEmail(ESituacaoEmail.SUBSTITUÍDO)
                .ComPessoaID(1)
                .ComChave(new Guid("A74D2CED-D386-4F13-AF2E-5F1DD76810B1"))
                .ComDataCadastro(Today)
                .ComEmailAntigo("emailantigo@gmail.com")
                .ComEmailNovo("emailnovo@gmail.com")
                .Criar();
            _repositoryPessoaLogEmail.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(pessoaLogEmail);

            var retorno = _service.ConfirmarTrocaEmail(pessoaLogEmail.Chave.ToString());

            Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Link_Cujo_O_Log_Esteja_Com_A_Situação_PENDENTE_Deve_Trocar_O_Email()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1)
                .ComEmail("teste@gmail.com")
                .Criar();
            var pessoaLogEmail = PessoaLogEmailBuilder
                .CriaUmNovoLog()
                .ComSituacaoEmail(ESituacaoEmail.PENDENTE)
                .ComPessoaID(1)
                .ComChave(new Guid("A74D2CED-D386-4F13-AF2E-5F1DD76810B1"))
                .ComDataCadastro(Today)
                .ComEmailAntigo("emailantigo@gmail.com")
                .ComEmailNovo("emailnovo@gmail.com")
                .Criar();
            pessoaLogEmail.Pessoa = pessoa;
            _repositoryPessoaLogEmail.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(pessoaLogEmail);

            var retorno = _service.ConfirmarTrocaEmail(pessoaLogEmail.Chave.ToString());

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaLogEmail.Pessoa.Email, pessoaLogEmail.EmailNovo);
        }

        [Test]
        public void Dado_Um_Link_Realizando_A_Troca_Do_Email_A_Situação_Do_Log_Deve_Ser_ATIVO()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1)
                .ComEmail("teste@gmail.com")
                .Criar();
            var pessoaLogEmail = PessoaLogEmailBuilder
                .CriaUmNovoLog()
                .ComSituacaoEmail(ESituacaoEmail.PENDENTE)
                .ComPessoaID(1)
                .ComChave(new Guid("A74D2CED-D386-4F13-AF2E-5F1DD76810B1"))
                .ComDataCadastro(Today)
                .ComEmailAntigo("emailantigo@gmail.com")
                .ComEmailNovo("emailnovo@gmail.com")
                .Criar();
            pessoaLogEmail.Pessoa = pessoa;
            _repositoryPessoaLogEmail.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(pessoaLogEmail);

            var retorno = _service.ConfirmarTrocaEmail(pessoaLogEmail.Chave.ToString());

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaLogEmail.SituacaoEmailValorID, ESituacaoEmail.ATIVO);
        }

        [Test]
        public void Dado_Um_Link_Realizando_A_Troca_Do_Email_A_Data_De_Confirmação_Do_Log_Deve_Ter_Valor()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1)
                .ComEmail("teste@gmail.com")
                .Criar();
            var pessoaLogEmail = PessoaLogEmailBuilder
                .CriaUmNovoLog()
                .ComSituacaoEmail(ESituacaoEmail.PENDENTE)
                .ComPessoaID(1)
                .ComChave(new Guid("A74D2CED-D386-4F13-AF2E-5F1DD76810B1"))
                .ComDataCadastro(Today)
                .ComEmailAntigo("emailantigo@gmail.com")
                .ComEmailNovo("emailnovo@gmail.com")
                .Criar();
            pessoaLogEmail.Pessoa = pessoa;
            _repositoryPessoaLogEmail.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(pessoaLogEmail);

            var retorno = _service.ConfirmarTrocaEmail(pessoaLogEmail.Chave.ToString());

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.True(pessoaLogEmail.DataConfirmacao.HasValue);
        }

        private void ConfigurarMock(Mock<IConfiguracaoSistemaService> configuracaoSistemaService, Mock<IMensagemPadraoService> mensagemPadraoService)
        {
            var configuracaoSistema = ConfiguracaoSistemaBuilder
                .CriarUmaNovaConfiguracao()
                .ComTipoPublicacao(ETipoPublicacao.HOMOLOGAÇÃO)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComTipoMensagemPadrao(ETipoMensagemPadrao.Troca_De_E___mail)
                .ComMensagem("mensagem")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            _repository.Setup(_ => _.Atualizar(It.IsAny<global::Domain.Logic.Entities.Cadastro.Pessoa>())).Returns(true);
            _repositoryPessoaLogEmail.Setup(_ => _.Atualizar(It.IsAny<PessoaLogEmail>())).Returns(true);
            configuracaoSistemaService.Setup(_ => _.ObterConfiguracaoAtiva()).Returns(configuracaoSistema);
            mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);
        }
    }
}