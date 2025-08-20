namespace Test.Logic.Modules.Service.Atendimento.Certidao.PJ.Imprimir
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ImprimirCertidaoPessoaJuridicaTest
    {
        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_Nome_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Nome += empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Nome;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_NumeroRegistro_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.NumeroRegistro += empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.NumeroRegistro;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_NumeroVisto_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.UFRegistroID = EUF.AC;
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.NumeroVisto = "122212121";
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_RNP_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.RegistroNacionalProfissional += empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.RegistroNacionalProfissional;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_DataRegistro_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.DataRegistro = (empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.DataRegistro ?? MinValue).AddDays(1);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Exclusão_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.Remove(empresaAlterada.ProfissionaisQuadroTecnico.First());
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Inclusão_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitada(Today.Year, 539, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComPessoaID(145236)
                .ComNome("ProfissionalSistema")
                .ComNumeroDeRegistro("1478526")
                .ComUfRegistro(EUF.MS)
                .ComRegistroNacionalProfissional("159753")
                .ComTituloSuperiorDefinitivoValido()
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComQuadroTecnicoID(14752)
                .ComEmpresaPessoaID(empresa.PessoaID)
                .ComSituacao(ESituacao.ATIVO)
                .ComDataInicio(Today.AddMonths(-4))
                .ComNumeroART($"13{Today.Year}123456")
                .ComProfissionalSistema(profissional)
                .Criar();
            empresaAlterada.ProfissionaisQuadroTecnico.Add(quadroTecnico);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        //[Test]
        //public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_RazaoSocial_De_TecnicoEmOutrasEmpresa_Não_Deve_Imprimir()
        //{
        //    var empresa = ObterEmpresaValida(_pessoaID);
        //    var empresaAlterada = ObterEmpresaValida(_pessoaID);
        //    empresaAlterada.ProfissionaisQuadroTecnico.First(p => p.ProfissionalSistema.Empresas.Any(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID)).ProfissionalSistema.Empresas.First(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID).EmpresaSistema.RazaoSocial += empresaAlterada.ProfissionaisQuadroTecnico.First(p => p.ProfissionalSistema.Empresas.Any(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID)).ProfissionalSistema.Empresas.First(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID).EmpresaSistema.RazaoSocial;
        //    _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
        //    _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
        //    var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
        //    _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

        //    certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

        //    Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        //}

        //[Test]
        //public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_CpfCnpj_De_TecnicoEmOutrasEmpresa_Não_Deve_Imprimir()
        //{
        //    var empresa = ObterEmpresaValida(_pessoaID);
        //    var empresaAlterada = ObterEmpresaValida(_pessoaID);
        //    empresaAlterada.ProfissionaisQuadroTecnico.First(p => p.ProfissionalSistema.Empresas.Any(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID)).ProfissionalSistema.Empresas.First(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID).EmpresaSistema.CpfCnpj += empresaAlterada.ProfissionaisQuadroTecnico.First(p => p.ProfissionalSistema.Empresas.Any(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID)).ProfissionalSistema.Empresas.First(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID).EmpresaSistema.CpfCnpj;
        //    _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
        //    _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
        //    var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
        //    _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

        //    certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

        //    Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        //}

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Exclusão_De_TecnicoEmOutrasEmpresa_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.Remove(empresaAlterada.ProfissionaisQuadroTecnico.First(p => p.ProfissionalSistema.Empresas.Any(emp => emp.EmpresaPessoaID != empresaAlterada.PessoaID)));
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        //[Test]
        //public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Inclusão_De_TecnicoEmOutrasEmpresa_Não_Deve_Imprimir()
        //{
        //    var empresa = ObterEmpresaValida(_pessoaID);
        //    var empresaAlterada = ObterEmpresaValida(_pessoaID);
        //    var empresaQuadroTecnico = EmpresaSistemaBuilder
        //        .CriarUmaNovaEmpresa()
        //        .ComPessoaID(1572554685)
        //        .ComRazaoSocial("Razão social")
        //        .ComCnpj("95236587412358")
        //        .Criar();
        //    var quadroTecnico = QuadroTecnicoBuilder
        //        .CriarUmNovoQuadroTecnico()
        //        .ComQuadroTecnicoID(415544)
        //        .ComEmpresaSistema(empresaQuadroTecnico)
        //        .ComSituacao(ESituacao.ATIVO)
        //        .ComDataInicio(Today.AddMonths(-6))
        //        .ComNumeroART("1300000007455")
        //        .ComProfissionalSistema(empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema)
        //        .Criar();
        //    empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Empresas.Add(quadroTecnico);
        //    _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
        //    _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
        //    var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
        //    _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

        //    certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

        //    Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        //}

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_PessoaID_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().PessoaID += new Random().Next(10000);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_TituloProfissionalID_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().TituloProfissionalID += new Random().Next(10000);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_DataColacaoConclusaoCurso_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().DataColacaoConclusaoCurso = empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().DataColacaoConclusaoCurso.AddDays(15);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_DataFim_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().DataFim = (empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().DataFim ?? Today.AddDays(15));
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_InstituicaoCursoID_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().InstituicaoCursoID += new Random().Next(10000);
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_Atribuicao_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().Atribuicao += empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().Atribuicao;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_Restrição_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().Restricao += empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().Restricao;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Alteração_Do_Campo_PossuiGeorreferenciamento_Do_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().PossuiGeorreferenciamento = !empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First().PossuiGeorreferenciamento;
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos_Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Exclusão_De_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.Remove(empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.First());
            _empresaSerice.SetupSequence(_ => _.ObterEmpresaValidandoParaEmissaoDeCertidao(It.IsAny<int>())).Returns(empresa).Returns(empresaAlterada);
            _certidaoPFService.Setup(_ => _.ObterDataDeValidadeCertidao(It.IsAny<ProfissionalSistema>())).Returns(_dataValidadeLimiteProfissional);
            var certidaoPessoaJuridica = _service.Nova(_pessoaID, ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica, _usuarioLogado);
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimir(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA, certidaoPessoaJuridica.SituacaoValorID);
        }

        [Test]
        public void Dada_Certidão_Que_Os_Quadros_Técnicos__Sejam_Diferente_Da_Contraprova_Por_Motivo_De_Inclusão_Título_Do_Responsável_Técnico_Não_Deve_Imprimir()
        {
            var empresa = ObterEmpresaValida(_pessoaID);
            var empresaAlterada = ObterEmpresaValida(_pessoaID);
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComProfissionalTituloID(1452)
                .ComTituloProfissionalID((int)ETituloProfissionalEmiteRA.Técnico_em_Agricultura)
                .ComDataColacaoConclusaoCurso(Today.AddYears(-10))
                .ComTituloProfissional(new TituloProfissional { NivelFormacaoID = ENivelFormacao.TÉCNICO_DE_NÍVEL_MÉDIO, Abreviacao = ETituloProfissionalEmiteRA.Técnico_em_Agricultura.Descricao(), TituloMasculino = ETituloProfissionalEmiteRA.Técnico_em_Agricultura.Descricao(), TituloFeminino = ETituloProfissionalEmiteRA.Técnico_em_Agricultura.Descricao() })
                .ComUsuarioCadastroID(10)
                .ComDataCadastro(Now)
                .Criar();
            empresaAlterada.ProfissionaisQuadroTecnico.First().ProfissionalSistema.Titulos.Add(profissionalTitulo);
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