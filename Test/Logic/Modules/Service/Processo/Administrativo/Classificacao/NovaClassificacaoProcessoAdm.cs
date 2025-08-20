using System.Collections.Generic;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Autenticacao;
using Domain.Logic.Entities.Administracao;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo.Classificacao;
using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao;
using Domain.Logic.Services.Processo.Administrativo.Classificacao;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Processo.Administrativo.Classificacao;

namespace Test.Logic.Modules.Service.Processo.Administrativo.Classificacao
{
    [TestFixture]
    public class NovaClassificacaoProcessoAdm
    {
        private readonly Mock<IClassificacaoProcessoAdmRepository> repository;
        private IClassificacaoProcessoAdmService service;
        private readonly UsuarioLogado usuarioLogado;

        public NovaClassificacaoProcessoAdm()
        {
            repository = new Mock<IClassificacaoProcessoAdmRepository>();
            repository.Setup(x => x.Inserir(It.IsAny<ClassificacaoProcessoAdm>())).Returns(true);
            service = new ClassificacaoProcessoAdmService(repository.Object);
            usuarioLogado = new UsuarioLogado
            {
                CPF = "31061756211",
                Email = "teste@teste.com.br",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 33,
                PessoaID = 36,
                PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 10, PessoaID = 1 }}
            };
        }


        [Test]
        public void Ao_Cadastar_Uma_Nova_Classificacao_E_Não_Informar_O_Servico_Retornar_Quebra_De_Regra()
        {
            var classificacao = ClassificacaoProcessoAdmBuilder.CriarUmaNovaClassificacaoProcessoAdmBuilder()
                .Criar();

            classificacao = service.Nova(classificacao, usuarioLogado);

            Assert.False(classificacao.EhValido,classificacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Uma_Nova_Classificacao_E_Não_Informar_A_Descricao_Retornar_Quebra_De_Regra()
        {
            var classificacao = ClassificacaoProcessoAdmBuilder.CriarUmaNovaClassificacaoProcessoAdmBuilder()
                .ComServicoID(15)
                .Criar();

            classificacao = service.Nova(classificacao, usuarioLogado);

            Assert.False(classificacao.EhValido, classificacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Cadastar_Uma_Nova_Classificacao_E_A_Mesma_Ja_Estiver_Cadastrada_Retornar_Quebra_De_Regra()
        {
            var classificacao = ClassificacaoProcessoAdmBuilder.CriarUmaNovaClassificacaoProcessoAdmBuilder()
                .ComServicoID(15)
                .ComDescricao("Teste")
                .Criar();

            repository.Setup(x => x.ExisteClassificacaoParaOServico(It.IsAny<string>(), It.IsAny<int>()))
                .Returns(true);

            classificacao = service.Nova(classificacao, usuarioLogado);

            Assert.False(classificacao.EhValido, classificacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Uma_Nova_Classificacao_Que_Atenda_As_Todas_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var classificacao = ClassificacaoProcessoAdmBuilder.CriarUmaNovaClassificacaoProcessoAdmBuilder()
                .ComServicoID(15)
                .ComDescricao("Teste")
                .Criar();

            repository.Setup(x => x.ExisteClassificacaoParaOServico(It.IsAny<string>(), It.IsAny<int>()))
                .Returns(false);

            classificacao = service.Nova(classificacao, usuarioLogado);

            Assert.True(classificacao.EhValido, classificacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Uma_Nova_Classificacao_A_Situação_De_Ser_Ativo()
        {
            var classificacao = ClassificacaoProcessoAdmBuilder.CriarUmaNovaClassificacaoProcessoAdmBuilder()
                .ComServicoID(15)
                .ComDescricao("Teste")
                .Criar();

            repository.Setup(x => x.ExisteClassificacaoParaOServico(It.IsAny<string>(), It.IsAny<int>()))
                .Returns(false);

            classificacao = service.Nova(classificacao, usuarioLogado);

            Assert.True(classificacao.EhValido, classificacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoClassificacaoProcessoAdm.ATIVO,classificacao.SituacaoValorID);
        }
    }
}
