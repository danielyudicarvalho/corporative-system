namespace Test.Logic.Modules.Service.Atendimento.Certidao.PJ.Imprimir
{
    using Builders.Atendimento.Certidao.PJ;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using static System.DateTime;

    [TestFixture]
    public class ImprimirCertidaoPessoaJuridicaDesatualizadaOuVencidaTest : BaseCertidaoPessoaJuridicaTest
    {
        private readonly Guid _numeroCertidao = Guid.NewGuid();

        [Test]
        public void Dada_Certidão_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Imprimir()
        {
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>()));

            var certidaoPessoaJuridica = _service.ObterParaImprimirDesatualizadaOuVencida(_numeroCertidao, _usuarioLogado);

            Assert.False(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Certidão_Que_Não_Esteja_Ativa_E_O_Usuário_Logado_Seja_Funcionário_Do_CREA_Deve_Imprimir()
        {
            var certidaoPessoaJuridica = CertidaoPessoaJuridicaBuilder
                .CriarUmaNovaCertidaoPessoaJuridica()
                .ComSituacaoValorID(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA)
                .ComDataValidade(Today)
                .Criar();
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimirDesatualizadaOuVencida(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Certidão_Que_Não_Esteja_Ativa_E_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_Não_Deve_Imprimir()
        {
            var certidaoPessoaJuridica = CertidaoPessoaJuridicaBuilder
                .CriarUmaNovaCertidaoPessoaJuridica()
                .ComSituacaoValorID(ESituacaoCertidaoPessoaJuridica.DESATUALIZADA)
                .ComDataValidade(Today)
                .Criar();
            var usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA, UsuarioID = 33, PessoaID = 36 };
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimirDesatualizadaOuVencida(_numeroCertidao, usuarioLogado);

            Assert.False(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Certidão_Que_Esteja_Vencida_E_O_Usuário_Logado_Seja_Funcionário_Do_CREA_Deve_Imprimir()
        {
            var certidaoPessoaJuridica = CertidaoPessoaJuridicaBuilder
                .CriarUmaNovaCertidaoPessoaJuridica()
                .ComSituacaoValorID(ESituacaoCertidaoPessoaJuridica.ATIVA)
                .ComDataValidade(Today.AddDays(-1))
                .Criar();
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimirDesatualizadaOuVencida(_numeroCertidao, _usuarioLogado);

            Assert.True(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Certidão_Que_Esteja_Vencida_E_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_Não_Deve_Imprimir()
        {
            var certidaoPessoaJuridica = CertidaoPessoaJuridicaBuilder
                .CriarUmaNovaCertidaoPessoaJuridica()
                .ComSituacaoValorID(ESituacaoCertidaoPessoaJuridica.ATIVA)
                .ComDataValidade(Today.AddDays(-1))
                .Criar();
            var usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA, UsuarioID = 33, PessoaID = 36 };
            _repository.Setup(_ => _.ObterPorChave(It.IsAny<string>())).Returns(certidaoPessoaJuridica);

            certidaoPessoaJuridica = _service.ObterParaImprimirDesatualizadaOuVencida(_numeroCertidao, usuarioLogado);

            Assert.False(certidaoPessoaJuridica.EhValido, certidaoPessoaJuridica.ObterMensagensPorExtenso());
        }
    }
}