namespace Test.Logic.Modules.Service.Cadastro.Estrutura
{
    using Test.Logic.Builders.Cadastro.Estrutura;
    using System.Linq;
    using global::Domain.Logic.Entities.Cadastro.Estrutura;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Administracao;
    using static System.DateTime;

    [TestFixture]
    public partial class InserirEstruturaBasicaTest
    {
        [Test]
        public void Ao_Finalizar_Um_Integrante_Na_Estrutura_Basica_E_Nao_Encontrala_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var estrutura = service.FinalizarIntegrante(1, 1,  usuarioLogado);

            Assert.False(estrutura.EhValido,estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Finalizar_Um_Integrante_Na_Estrutura_Basica_E_Nao_Encontrar_A_Pessoa_Area_Informada_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.FinalizarIntegrante(1, 66, usuarioLogado);

            Assert.False(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Finalizar_Um_Integrante_Na_Estrutura_Basica_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.FinalizarIntegrante(1, 1, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Finalizar_Um_Integrante_Na_Estrutura_Basica_A_Data_Final_E_Usuario_E_Data_De_Atualizacao_Devem_Estar_Preenchidos()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EstruturaBasicaFinalizarValida());

            var estrutura = service.FinalizarIntegrante(1, 1, usuarioLogado);

            Assert.True(estrutura.EhValido, estrutura.ObterMensagensPorExtenso());
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, estrutura.DataAtualizacao.Value.Date);
            Assert.AreEqual(Today, estrutura.Integrantes.Last().PessoaArea.DataFinal.Value.Date);
            Assert.AreEqual(Today, estrutura.Integrantes.Last().DataAtualizacao.Value.Date);
            Assert.AreEqual(usuarioLogado.UsuarioID, estrutura.Integrantes.Last().UsuarioAtualizacaoID);
            Assert.AreEqual(1, estrutura.Integrantes.Last().PessoaAreaID);
        }



        public EstruturaBasica EstruturaBasicaFinalizarValida()
        {

            var estrutura = EstruturaBasicaValida();
            estrutura.Integrantes.Add(EstruturaBasicaPessoaBuilder
                .CriarUmNovoIntegrante()
                .ComSituacaoValorID(ESituacaoEstruturaBasicaPessoa.ATIVO)
                .ComPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                        .ComPessoaAreaID(1)
                        .ComPessoa(ProfissionalValido())
                        .ComDataInicio(Today.Date.AddDays(-5))
                        .Criar())
                .Criar());

            return estrutura;
        }


    }
}
