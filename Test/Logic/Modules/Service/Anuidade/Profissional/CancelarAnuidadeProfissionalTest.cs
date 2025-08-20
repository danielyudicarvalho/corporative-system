using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Anuidade;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Financeiro;
using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;

namespace Test.Logic.Modules.Service.Anuidade.Profissional
{
    [TestFixture]
    public class CancelarAnuidadeProfissionalTest : AnuidadeTestBase
    {
        [Test]
        public void Anuidade_Profissional_Cancelamento_Anuidade_Com_Pagamento_Não_Cancelar()
        {
            var anuidade = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(ExercicioCorrente).ComDataDePagamento(DateTime.Today).ComAnuidadeProfissionalID(25)
                .ComTotalDeParcelas(1).ComTotalDeParcelasPagas(1)
                .Quite(ValorAnuidadeSuperior,ExercicioCorrente).Criar();

            ConfigurarMok(anuidade);

            var retorno = AnuidadeProfissionalService.Cancelar(25, UsuarioLogado);

            Assert.False(retorno.EhValido,retorno.ObterMensagensPorExtenso());
        }

       [Test]
       public void Anuidade_Profissional_Cancelamento_Anuidade_Com_Titulo_De_Renegociacao_Não_Cancelar()
       {
           var anuidade = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
              
               .DeRenegociacaoNivelSuperiorComDuasAnuidadesRenegociadas(ExercicioCorrente,ValorAnuidadeFaixa1)
               .Criar();
           ConfigurarMok(anuidade);

           var retorno = AnuidadeProfissionalService.Cancelar(25, UsuarioLogado);

           Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
       }


       [Test]
       public void Anuidade_Profissional_Cancelamento_Anuidade_Com_Titulo_Com_Pagamento_Não_Cancelar()
       {
           var anuidade = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
               .EmAberto(ValorAnuidadeSuperior,ExercicioCorrente)
               .Criar();
           ConfigurarMok(anuidade);

           anuidade.Titulo = TituloBuilder.CriarUmTitulo()
               .ComPagamento(ValorAnuidadeFaixa1)
               .ComSituacao(ESituacaoTitulo.ATIVO)
               .ComValor(ValorAnuidadeFaixa1)
               .Criar();

           var retorno = AnuidadeProfissionalService.Cancelar(25, UsuarioLogado);

           Assert.False(retorno.EhValido, retorno.ObterMensagensPorExtenso());
       }


       [Test]
       public void Anuidade_Profissional_Cancelamento_Anuidade_Ativa_Sem_Pagamento_Cancelar()
       {
           var anuidade = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
               .EmAberto(ValorAnuidadeSuperior, ExercicioCorrente)
               .Criar();
            ConfigurarMok(anuidade);

           var retorno = AnuidadeProfissionalService.Cancelar(25, UsuarioLogado);

           Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
       }
        

        private void ConfigurarMok(AnuidadeProfissional anuidadeProfissional)
        {
            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(anuidadeProfissional);
        }
    }
}
