namespace Test.Logic.Modules.Service.Anuidade.Profissional
{
    using System.Linq;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Anuidade;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Test.Logic.Builders.Financeiro.Boleto;
    using static System.DateTime;
    using Test.Logic.Builders.DividaAtiva;
    using Test.Logic.Builders.Anuidade.Cobranca;

    [TestFixture]
    public class PrescreverAnuidadeProfissionalTest : AnuidadeTestBase
    {

        [Test]
        public void Ao_Prescrever_Uma_Anuidade_E_Nao_For_Possivel_Obter_Na_Base_De_Dados_Retornar_Quebra_De_Regra() 
        {
            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);


            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Prescrever_Uma_Anuidade_E_A_Mesma_Nao_Estiver_Ativa_Retornar_Quebra_De_Regra()
        {
            var retornoBD = AnuidadeProfissionalValida();
            retornoBD.SituacaoValorID = ESituacaoAnuidade.ARQUIVADA;

            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);


            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Prescrever_Uma_Anuidade_E_O_Exercicio_Nao_For_Inferior_A_Cinco_Anos_Retornar_Quebra_De_Regra()
        {
            var retornoBD = AnuidadeProfissionalValida();
            retornoBD.Ano = Today.AddYears(-4).Year;
            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);


            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Prescrever_Uma_Anuidade_Que_Esta_Quite_Retornar_Quebra_De_Regra()
        {
            var exercicio = Today.AddYears(-6).Year;

            var retornoBD = AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
                .Quite(500, exercicio)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComAno(exercicio)
                 .ComProfissionalSistema(ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .Criar())
                .Criar();
            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);


            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Prescrever_Uma_Anuidade_Que_Possui_Boleto_Valido_Nao_Vencido_Retornar_Quebra_De_Regra()
        {
            var retornoBD = AnuidadeProfissionalValida();
            retornoBD.Parcelas.First().BoletoID = 1;
            retornoBD.Parcelas.First().Boleto = BoletoBuilder.CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today)
                .ComValor(150)
                .Criar();
            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Prescrever_Uma_Anuidade_Que_Esteja_Em_Cobranca_Com_Situacao_Encaminhar_Para_Divida_Retornar_Quebra_De_Regra()
        {
            var retornoBD = AnuidadeProfissionalValida();

            retornoBD.ProfissionalSistema.AnuidadeCobrancas.Add(AnuidadeCobrancaBuilder
                                .CriarUmaNovaAnuidadeCobranca()
                                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)                                
                                .AdicionarExercicio(AnuidadeCobrancaExercicioBuilder
                                    .CriarUmaNovaAnuidadeCobrancaExercicio()
                                    .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                                    .ComExercicio(retornoBD.Ano)
                                    .Criar())
                                .Criar());               
              

            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Prescrever_Uma_Anuidade_Que_Esteja_Na_Divida_Nao_Arquivada_Ou_Prescrita_Na_Divida_Retornar_Quebra_De_Regra()
        {
            var retornoBD = AnuidadeProfissionalValida();

            retornoBD.ProfissionalSistema.AnuidadesProfissional.Add(
                AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
                    .ComAno(retornoBD.Ano)
                    .ComSituacao(ESituacaoAnuidade.ATIVA)
                    .ComTotalDeParcelas(1)
                    .ComTotalDeParcelasPagas(0)
                    .EmAbertoComNossoNumero(1000, Today.AddYears(-6).Year)
                    .AdicionarDividaAtivaAnuidade(DividaAtivaAnuidadeBuilder
                        .CriarUmaNovaDividaAtivaAnuidade()
                        .ComExercicio(retornoBD.Ano)
                        .ComSituacao( ESituacaoDividaAtivaAnuidade.ATIVA)
                        .ComDividaAtiva(DividaAtivaBuilder
                                .CriarUmaNovaDividaAtiva()
                                .ComSituacao(ESituacaoDividaAtiva.EM_PROTESTO)
                                .Criar())
                        .Criar())
                    .Criar());

            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Prescrever_Uma_Anuidade_A_Situacao_Da_Mesma_Deve_Ser_Prescrita()
        {
            var retornoBD = AnuidadeProfissionalValida();
           
            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidade.PRESCRITA, anuidade.SituacaoValorID);
        }

        [Test]
        public void Ao_Prescrever_Uma_Anuidade_A_Situacao_Da_Parcela_Deve_Ser_Prescrita()
        {
            var retornoBD = AnuidadeProfissionalValida();

            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidade.PRESCRITA, anuidade.Parcelas.First().SituacaoValorID);
        }


        [Test]
        public void Ao_Prescrever_Uma_Anuidade_O_Titulo_E_Guias_Devem_Ser_Cancelados()
        {
            var retornoBD = AnuidadeProfissionalValida();

            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoTitulo.CANCELADO, anuidade.Titulo.SituacaoValorID);
            Assert.AreEqual(ESituacaoGuia.CANCELADO, anuidade.Titulo.Guias.First().SituacaoValorID);
        }


        [Test]
        public void Ao_Prescrever_Uma_Anuidade_O_Usuario_De_Atualizacao_Deve_Ser_O_Logado()
        {
            var retornoBD = AnuidadeProfissionalValida();

            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(UsuarioLogado.UsuarioID, anuidade.UsuarioAtualizacaoID);
          
        }

        [Test]
        public void Ao_Prescrever_Uma_Anuidade_A_Data_De_Atualizacao_Deve_Ser_A_Atual()
        {
            var retornoBD = AnuidadeProfissionalValida();

            RepositorioAnuidadeProfissional.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoBD);

            var anuidade = AnuidadeProfissionalService.Prescrever(0, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, anuidade.DataAtualizacao.Value.Date);
        }


        private AnuidadeProfissional AnuidadeProfissionalValida() 
        {
            return AnuidadeProfissionalBuilder.CriarUmaNovaAnuidadeProfissional()
                .ComAno(Today.AddYears(-6).Year)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTotalDeParcelas(1)
                .ComTotalDeParcelasPagas(0)
                .EmAbertoComNossoNumero(1000, Today.AddYears(-6).Year)
                .ComProfissionalSistema(ProfissionalSistemaBuilder
                    .CriarUmNovoProfissional()
                    .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                    .Criar())
                .Criar();

        }
    }
}
