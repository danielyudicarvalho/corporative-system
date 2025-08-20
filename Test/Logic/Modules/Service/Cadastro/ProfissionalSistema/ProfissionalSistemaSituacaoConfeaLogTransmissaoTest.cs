namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using System;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public class ProfissionalSistemaSituacaoConfeaLogTransmissaoTest
    {
        private readonly Mock<IProfissionalSistemaRepository> reposiotry;
        private readonly UsuarioLogado usuarioLogado;
        private readonly IProfissionalSistemaSituacaoConfeaService service;

        public ProfissionalSistemaSituacaoConfeaLogTransmissaoTest()
        {
            reposiotry = new Mock<IProfissionalSistemaRepository>();
            reposiotry.Setup(x => x.Atualizar(It.IsAny<ProfissionalSistema>())).Returns(true);

            usuarioLogado = new UsuarioLogado { UsuarioID = 5, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };

            service = new ProfissionalSistemaSituacaoConfeaService(reposiotry.Object);
        }

        [Test]
        public void Ao_Inserir_Log_Transmissao_Da_Situação_CONFEA_E_Não_Encontrar_O_Profissional_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var profissional = service.InserirLogTransmissao(new ProfissionalSistemaSituacaoConfeaLogTransmissao(), usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Log_Transmissao_Da_Situação_CONFEA_E_Não_Informar_SituaçãoProfissionalConfeaID_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var log = LogTransmissaoTeste();
            log.SituacaoProfissionalConfeaID = 0;

            var profissional = service.InserirLogTransmissao(log, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Log_Transmissao_Da_Situação_CONFEA_E_Não_Informar_MensagemRetorno_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var log = LogTransmissaoTeste();
            log.MensagemRetorno = string.Empty;

            var profissional = service.InserirLogTransmissao(log, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Log_Transmissao_Da_Situação_CONFEA_E_Não_Data_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var log = LogTransmissaoTeste();
            log.Data = DateTime.MinValue;

            var profissional = service.InserirLogTransmissao(log, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Log_Transmissao_Da_Situação_CONFEA_E_Não_Informar_UsuarioID_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var log = LogTransmissaoTeste();
            log.UsuarioID = 0;

            var profissional = service.InserirLogTransmissao(log, new UsuarioLogado());

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Log_Transmissao_Que_Satisfacam_Retornar_Sucesso()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var log = LogTransmissaoTeste();

            var profissional = service.InserirLogTransmissao(log, usuarioLogado);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        public ProfissionalSistemaSituacaoConfeaLogTransmissao LogTransmissaoTeste()
        {
            return ProfissionalSistemaSituacaoConfeaLogTransmissaoBuilder
                .CriarUmNovoSituacaoConfeaLogTransmissaoBuilder()
                .ComSituacaoProfissionalConfeaID(ESituacaoProfissionalSistemaCONFEA.Ativo)
                .ComMensagemRetorno("TESTE")
                .ComProfissionalPessoaID(2)
                .ComData(DateTime.Today)
                .Criar();
        }

        public ProfissionalSistema ProfissionalSistemaTeste()
        {
            return ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComPessoaID(6)
                .ComNome("Teste")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(DateTime.Today.Year, 500,
                    ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
        }
    }
}
