namespace Test.Logic.Modules.Service.Financeiro.Titulo
{
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using Test.Logic.Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using Commons.Util;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Services.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    internal class InserirTituloFinanceiroMaunalServiceTest
    {

        private readonly Mock<ITituloFinanceiroRepository> repository;
        private readonly Mock<ICriterioCobrancaRepository> criterioCobrancaRepository;
        private readonly ITituloFinanceiroService service;

        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 234, Nome = "Usuário Teste" };
        public InserirTituloFinanceiroMaunalServiceTest()
        {
            repository = new Mock<ITituloFinanceiroRepository>();
            criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();

            repository.Setup(x => x.Inserir(It.IsAny<Titulo>())).Returns(true);

            service = new TituloFinanceiroService(repository.Object, criterioCobrancaRepository.Object);
        }



        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_E_Nao_Informar_O_Tipo_Criterio_De_Cobranca_Retornar_Quebra_De_Regra()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>()));

            var titulo = service.Inserir(1, 0, 1, DateTime.Today, null, null, null, usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_E_Nao_For_Possivel_Obter_O_Criterio_De_Cobranca_Retornar_Quebra_De_Regra() 
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>()));

            var titulo = service.Inserir(1, 1, 1, DateTime.Today, null, null, null, usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_E_Informar_Uma_Quantidade_Maior_De_Parcelas_Permitidas_No_Criterio_De_Cobranca_Retornar_Quebra_De_Regra()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterCriterio(false,2));

            var titulo = service.Inserir(1, 1, 3, DateTime.Today, null, null, null, usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_E_Informar_Uma_Faixa_De_Criterio_De_Cobranca_Que_Nao_Exista_Retornar_Quebra_De_Regra()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterCriterio(true));

            var titulo = service.Inserir(1, 1, 1, DateTime.Today, null,2, null, usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_E_Nao_Informar_Valor_Quando_O_Criterio_De_Cobranca_Possuir_Valor_Mutavel_Retornar_Quebra_De_Regra()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>())).Returns(CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComAnoReferencia(DateTime.Now.Year)
                .ComQuantidadeMaximaParcelamento(1)
                .ComValorMutavel(true)
                .ComQuantidadeDiasAVencer(10)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Taxa_de_utilização_de_auditório_PJ)
                .Criar());

            var titulo = service.Inserir(1, 1, 1, DateTime.Today, null,null, null, usuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterCriterio());

            var titulo = service.Inserir(1, 1, 1, DateTime.Today, null, null, null, usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_O_Total_De_Parcelas_Deve_Corresponder_Ao_Total_Informado()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterCriterio());

            var total = 2;

            var titulo = service.Inserir(1, 1, total, DateTime.Today, null, null, null, usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(total, titulo.TotalParcelas);
            
        }


        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_A_Quantidade_De_Guias_Deve_Corresponder_Ao_Total_Informado()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterCriterio());

            var total = 2;

            var titulo = service.Inserir(1, 1, total, DateTime.Today, null, null, null, usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(total, titulo.TotalParcelas);
            Assert.AreEqual(total, titulo.GuiasAtivas.Count());

        }


        [Test]
        public void Ao_Inserir_Um_Titulo_Financeiro_A_Propriedada_Gerado_Manual_Deve_Ser_Verdadeira()
        {
            criterioCobrancaRepository.Setup(c => c.ObterCriterioAtivoPorTipoCriterioIDEExercicio(It.IsAny<int>(), It.IsAny<int>())).Returns(ObterCriterio());

            var total = 2;

            var titulo = service.Inserir(1, 1, total, DateTime.Today, null, null, null, usuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(true, titulo.GeradoManual);

        }



        private CriterioCobranca ObterCriterio(bool comFaixa = false, int quantidadeParcela = 10)         
        {
            var criterio =
                 CriterioCobrancaBuilder                 
                .CriarUmNovoCriterio()
                .ComAnoReferencia(DateTime.Now.Year)
                .ComCriterioCobrancaID(6854)
                .ComQuantidadeMaximaParcelamento(quantidadeParcela)
                .ComQuantidadeDiasAVencer(10)                
                .ComNaturezaFinanceira(NaturezaFinanceiraBuilder
                    .CriarUmaNovaNaturezaFinanceira()
                    .ComSituacao(ESituacao.ATIVO)
                    .ComNaturezaFinanceiraID(89)
                    .ComGrupoParticionamentoID(21)
                    .ComDebitoPlanoContasContabilID(31)
                    .ComCreditoPlanoContasContabilID(68)
                    .ComDescricao(ETipoCriterioCobranca.Taxa_de_utilização_de_auditório_PJ.Descricao())
                    .Criar())
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Taxa_de_utilização_de_auditório_PJ)                
                .Criar();

            if (comFaixa)
            {
                criterio.Faixas.Add(FaixaCriterioCobrancaBuilder.CriarUmaNovaFaixaDeCriterio()
                    .ComFaixaCriterioCobrancaID(1)
                    .ComInicio(0.1D)
                    .ComValor(15000)
                    .Criar());
            }
            else
                criterio.Valor = 1500.56M;


            return criterio;

        }
    }
}
