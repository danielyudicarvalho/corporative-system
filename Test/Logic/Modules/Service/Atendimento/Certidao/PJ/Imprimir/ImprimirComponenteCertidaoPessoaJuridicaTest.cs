namespace Test.Logic.Modules.Service.Atendimento.Certidao.PJ.Imprimir
{
    using Builders.Cadastro.PessoaJuridica;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class ImprimirCertidaoPessoaJuridicaTest
    {
        [Test]
        public void Dada_Certidão_Que_Os_Componentes_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_QualificacaoPJID_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Componentes.First().QualificacaoPJID = EQualificacaoPJ.Tutor;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Componentes_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_QuantidadeCotas_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Componentes.First().QuantidadeCotas += 10;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Componentes_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_Formacao_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Componentes.First().Formacao += empresaAlterada.Componentes.First().Formacao;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Componentes_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_CpfCnpj_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Componentes.First().CpfCnpj += empresaAlterada.Componentes.First().CpfCnpj;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Componentes_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_Nome_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Componentes.First().Nome += empresaAlterada.Componentes.First().Nome;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Componentes_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Exclusão_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.Componentes.Remove(empresaAlterada.Componentes.First());
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Componentes_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Inclusão_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            var componente = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComCpfCnpj("15975325874")
                .ComNome("Componente 15975325874")
                .ComFormacao("Formacao 15975325874")
                .ComQuantidadeCotas(100)
                .ComQualificacaoPJID(EQualificacaoPJ.Fundador)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            empresaAlterada.Componentes.Add(componente);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }
    }
}