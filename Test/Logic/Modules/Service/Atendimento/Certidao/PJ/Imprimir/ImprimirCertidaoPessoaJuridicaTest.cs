namespace Test.Logic.Modules.Service.Atendimento.Certidao.PJ.Imprimir
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ImprimirCertidaoPessoaJuridicaTest : BaseCertidaoPessoaJuridicaTest
    {
        private readonly Guid _numeroCertidao = Guid.NewGuid();
        private readonly int _pessoaID = 10;

        [Test]
        public void Dada_Certidão_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Imprimir()
        {
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>()));

            var certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.False(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Certidão_Que_Não_Esteja_Ativa_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.RazaoSocial += empresaAlterada.RazaoSocial;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            certidaoPessoaJuridica.SituacaoValorID = ESituacaoCertidaoPessoaJuridica.CANCELADA;
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.False(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Certidão_Que_Ao_Obter_A_Empresa_A_Mesma_Retorne_Invalida_Desatualizar_A_Certidao_E_Gravar_A_Mensagem()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.AdicionarQuebraDeRegra("Anuidade com débito de anuidade!");
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
            Assert.True(!string.IsNullOrEmpty(certidaoPessoaJuridica.MotivoDesatualizacao));
        }

        [Test]
        public void Dada_Certidão_Que_Esteja_Vencida_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.RazaoSocial += empresaAlterada.RazaoSocial;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            certidaoPessoaJuridica.DataValidade = Today.AddDays(-1);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.False(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_EmpresaPessoaID_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.PessoaID += empresaAlterada.PessoaID;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_RazaoSocial_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.RazaoSocial += empresaAlterada.RazaoSocial;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_ObjetoSocial_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ObjetoSocial += empresaAlterada.ObjetoSocial;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_Endereco_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Enderecos.ToList().ForEach(endereco => endereco.Bairro += endereco.Bairro);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_Cep_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Enderecos.ToList().ForEach(endereco => endereco.Cep = "12345687");
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_CapitalSocial_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.CapitalSocial += empresaAlterada.CapitalSocial;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_NaturezaJuridica_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.NaturezaJuridica.Nome += empresaAlterada.NaturezaJuridica.Nome;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_Restrição_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Restricao += empresaAlterada.Restricao;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_DataRegistro_Seja_Diferente_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.DataRegistro = (empresaAlterada.DataRegistro ?? MinValue).AddDays(10);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(ObterEmpresaValida(_pessoaID)).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_O_Campo_DataValidade_Seja_Maior_Que_O_Da_Contraprova_Não_Deve_Imprimir()
        {
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.DataRegistro = (empresaAlterada.DataRegistro ?? MinValue).AddDays(10);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(ObterEmpresaValida(_pessoaID)).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Seja_Fiferente_Da_Contraprova_A_Situação_Da_Certidão_Deve_Ser_Destatuaalizada()
        {
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.DataRegistro = (empresaAlterada.DataRegistro ?? MinValue).AddDays(10);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(ObterEmpresaValida(_pessoaID)).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Seja_Fiferente_Da_Contraprova_Os_Campos_DataAtualizacao_E_UsuarioAtualizacaoID_Da_Certidão_Devem_Estar_Preenchidos_E_Devem_Ser_Válidos()
        {
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.DataRegistro = (empresaAlterada.DataRegistro ?? MinValue).AddDays(10);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(ObterEmpresaValida(_pessoaID)).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaJuridica.UsuarioAtualizacaoID.HasValue);
            Assert.True(certidaoPessoaJuridica.DataAtualizacao.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, certidaoPessoaJuridica.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, certidaoPessoaJuridica.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dada_Certidão_Que_Seja_Fiferente_Da_Contraprova_A_Certidão_Deve_Possuir_Contraprova_Válida()
        {
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.DataRegistro = (empresaAlterada.DataRegistro ?? MinValue).AddDays(10);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(ObterEmpresaValida(_pessoaID)).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, certidaoPessoaJuridica.Contraprova);
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.CONTRAPROVA, certidaoPessoaJuridica.Contraprova.SituacaoValorID);
        }
    }
}