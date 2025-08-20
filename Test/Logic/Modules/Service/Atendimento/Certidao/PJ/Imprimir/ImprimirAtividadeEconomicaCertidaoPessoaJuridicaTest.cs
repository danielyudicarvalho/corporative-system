namespace Test.Logic.Modules.Service.Atendimento.Certidao.PJ.Imprimir
{
    using Builders.Cadastro.PessoaJuridica;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class ImprimirCertidaoPessoaJuridicaTest
    {
        [Test]
        public void Dada_Certidão_Que_As_Ativades_Econômicas_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_CnaeID_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.AtividadesEconomicas.First().CnaeID += empresaAlterada.AtividadesEconomicas.First().CnaeID;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_As_Ativades_Econômicas_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_AtividadePrimaria_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.AtividadesEconomicas.First().AtividadePrimaria = !empresaAlterada.AtividadesEconomicas.First().AtividadePrimaria;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_As_Ativades_Econômicas_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Exclusão_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.AtividadesEconomicas.Remove(empresaAlterada.AtividadesEconomicas.First());
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_As_Ativades_Econômicas_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Inclusão_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            var atividaeEconomica = AtividadeEconomicaPessoaJuridicaBuilder
                .CriarUmaNovaAtividadeEconomicaPessoaJuridica()
                .ComCnaeID(1)
                .ComSituacao(ESituacaoAtividadeEconomicaPessoaJuridica.ATIVA)
                .SendoAtividadePrimaria()
                .Criar();
            empresaAlterada.AtividadesEconomicas.Add(atividaeEconomica);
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