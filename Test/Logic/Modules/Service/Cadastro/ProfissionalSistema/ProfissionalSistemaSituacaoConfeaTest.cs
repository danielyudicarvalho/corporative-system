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
    using System.Collections.Generic;
    using System.Linq;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public class ProfissionalSistemaSituacaoConfeaTest
    {
        private readonly Mock<IProfissionalSistemaRepository> reposiotry;
        private readonly UsuarioLogado usuarioLogado;
        private readonly IProfissionalSistemaSituacaoConfeaService service;

        public ProfissionalSistemaSituacaoConfeaTest()
        {
            reposiotry = new Mock<IProfissionalSistemaRepository>();
            reposiotry.Setup(x => x.Atualizar(It.IsAny<ProfissionalSistema>())).Returns(true);

            usuarioLogado = new UsuarioLogado { UsuarioID = 5, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };

            service = new ProfissionalSistemaSituacaoConfeaService(reposiotry.Object);
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_Não_Encontrar_O_Profissional_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var profissional = service.Inserir(0, null, usuarioLogado);

            Assert.False(profissional.EhValido,profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_Não_Informar_As_Situacoes_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var profissional = service.Inserir(6, null, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_O_Profissional_Ja_Possuir_A_Mesma_Não_Deve_Adicionar()
        {
            var profissional = ProfissionalSistemaTeste();

            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(profissional);
            var situacoes = SituacaoConfeaTeste();

            profissional.SituacoesConfea.Add(situacoes.First());

            profissional = service.Inserir(6, SituacaoConfeaTeste(), usuarioLogado);

            Assert.AreEqual(profissional.SituacoesConfea.Count , 1);
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_A_SituaçãoProfissionalConfeaID_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var situacoes = SituacaoConfeaTeste();
            situacoes.First().SituacaoProfissionalConfeaID = 0;

            var profissional = service.Inserir(6, situacoes, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_A_DataInicio_Não_Foi_Informada_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var situacoes = SituacaoConfeaTeste();
            situacoes.First().DataInicio = DateTime.MinValue;

            var profissional = service.Inserir(6, situacoes, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_A_DataInicio_For_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var situacoes = SituacaoConfeaTeste();
            situacoes.First().DataInicio = DateTime.Today.AddDays(1);

            var profissional = service.Inserir(6, situacoes, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_A_DataFinal_For_MinValue_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var situacoes = SituacaoConfeaTeste();
            situacoes.First().DataFinal = DateTime.MinValue;

            var profissional = service.Inserir(6, situacoes, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_A_DataFinal_For_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var situacoes = SituacaoConfeaTeste();
            situacoes.First().DataFinal = DateTime.Today.AddDays(1);

            var profissional = service.Inserir(6, situacoes, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_Não_Informar_O_Usuario_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var situacoes = SituacaoConfeaTeste();
            situacoes.First().Usuario = string.Empty;

            var profissional = service.Inserir(6, situacoes, usuarioLogado);

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_E_Não_Informar_O_Usuario_De_Cadastro_Retornar_Quebra_De_Regra()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var profissional = service.Inserir(6, SituacaoConfeaTeste(), new UsuarioLogado());

            Assert.False(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Situação_CONFEA_Que_Satisfacam_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            reposiotry.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProfissionalSistemaTeste());

            var profissional = service.Inserir(6, SituacaoConfeaTeste(),usuarioLogado);

            Assert.True(profissional.EhValido, profissional.ObterMensagensPorExtenso());
        }

        public List<ProfissionalSistemaSituacaoConfea> SituacaoConfeaTeste()
        {
            return new List<ProfissionalSistemaSituacaoConfea>  { ProfissionalSistemaSituacaoConfeaBuilder
                .CriarUmNovoProfissionalSistemaSituacaoConfeaBuilder()
                .ComSituacaoProfissionalConfeaID(ESituacaoProfissionalSistemaCONFEA.Ativo)
                .ComDataInicio(DateTime.Today)
                .ComUsuario("ELIENE")
                .Criar()

            };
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
