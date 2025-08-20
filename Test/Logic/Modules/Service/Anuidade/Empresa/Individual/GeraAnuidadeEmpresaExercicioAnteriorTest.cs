using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Financeiro;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema;

namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    [TestFixture]
    public partial class GeraAnuidadeEmpresaTest
    {
        [Test]
        public void Empresa_GerarAnuidadeComExercicioAnteriorAbertoEmDezembroParaJaneiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa1, PorcentagemMulta);
            var valorEmJaneiro = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa1, PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa1, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorEmJaneiro, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Da_Anuidade_E_Dos_Exercícios_Anteriores()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa1, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.Any(g => g.Exercicio == ExercicioGeracaoAnuidade));
            Assert.True(titulo.TitulosOrigem.All(to => titulo.Guias.Any(g => g.Exercicio == to.DataVencimento.Value.Year)));
        }

        [Test]
        public void Empresa_GerarAnuidadeComExercicioAnteriorAbertoEmJaneiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa3, PorcentagemMulta);
            var valorEmJaneiro = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeFaixa3, PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa3, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataUltimoDiaJaneiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorEmJaneiro, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_GerarAnuidadeComExercicioAnteriorAbertoEmFevereiro()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa4, PorcentagemMulta);
            var desconto = decimal.Round(ValorAnuidadeFaixa4 * PorcentagemDescontoFevereiro / 100, 2);
            var valorEmFevereiro = decimal.Round(ValorAnuidadeFaixa4 - desconto, 2);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa4, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataUltimoDiaFevereiro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorEmFevereiro, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Empresa_GerarAnuidadeComExercicioAnteriorAbertoEmMarco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa2, PorcentagemMulta);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa2, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + ValorAnuidadeFaixa2, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            
        }

        [Test]
        public void Empresa_GerarAnuidadeComExercicioAnteriorAbertoAposMarco()
        {
            var valorExercicioAnterior = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa6, PorcentagemMulta);
            var valorAposMarco = CalcularERetornarValorComPorcentagemDeMulta(ValorAnuidadeFaixa6, PorcentagemMulta);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa6, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorExercicioAnterior + valorAposMarco, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
            
        }

        [Test]
        public void Empresa_GerarAnuidadeComDoisExerciciosAnterioresAbertoAposMarco_Pode_Gerar()
        {
            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAsDuasAnuidadesAnteriroresEmAberto(CapitalSocialFaixa6, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Empresa_Que_Possua_Anuidade_Em_Aberto_Do_Exercício_Anterior_Ao_Exercício_Corrente_E_Não_Possua_Anuidade_Do_Exercício_Corrente_Não_Deve_Permitir_Gerar_Renegociação()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComEnderecoDeCorrespondencia()
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade - 2)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_ESPECIAL)
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Renegociação_Gerada_O_Tipo_Do_Critério_Deve_Ser_Do_Tipo_Renegociação()
        {
            var empresaDebito = EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa7, ExercicioGeracaoAnuidade);
            var empresa = EmpresaSistemaFactory.GeraEmpresaFilialSemCapitalSocial(CapitalSocialFaixa7);
            empresa.AnuidadesEmpresa = empresaDebito.AnuidadesEmpresa;
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaRenegociacaoEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(empresa, ExercicioGeracaoAnuidade, DataUltimoDiaMarco, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ, (ETipoCriterioCobrancaAnuidade)titulo.TipoCriterioCobrancaID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_O_Campo_AcrescimoDecrescimoID_Das_Guias_De_Multa_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Multa()
        {
            var acrescimoMulta = CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioGeracaoAnuidade, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7).ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);

            var titulo = GerarAnuidadeEmpresaService.GerarAnuidadeIndividual(EmpresaSistemaFactory.GeraEmpresaComCapitalSocialEAnuidadeDoExercicioAnteriorEmAberto(CapitalSocialFaixa1, ExercicioGeracaoAnuidade), ExercicioGeracaoAnuidade, DataUltimoDiaDezembro, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.Any(g => g.AcrescimoDecrescimoID.HasValue && g.AcrescimoDecrescimoID == acrescimoMulta.AcrescimoDecrescimoID));
        }
    }
}