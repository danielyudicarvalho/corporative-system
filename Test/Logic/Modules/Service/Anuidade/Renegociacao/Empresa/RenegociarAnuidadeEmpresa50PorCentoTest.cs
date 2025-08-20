namespace Test.Logic.Modules.Service.Anuidade.Renegociacao.Empresa
{
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class RenegociarAnuidadeEmpresa50PorCentoTest : BaseRenegociacaoEmpresaTest
    {
        [Test]
        public void Dada_Renegociação_De_Anuidade_Realizada_De_Uma_Empresa_Que_Tenha_Junta_Comercial_Fora_MS_E_Que_Possua_Exercícios_Anteriores_Em_Aberto_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Matriz_Com_Junta_Comercial_Fora_Do_MS()
        {
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ÉMatriz()
                .ComDuasAnuidadesEmAberto(ValorAnuidadeFaixa7, ExercicioGeracaoAnuidade)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ComUnidadeFederativaCartorioJunta(EUF.ES)
                .Criar();
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(empresa);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && x.Descricao == ETipoDescontoAnuidade.Por_matriz_com_junta_comercial_fora_do_MS.Descricao())));
        }

        [Test]
        public void Dada_Renegociação_De_Anuidade_Realizada_De_Uma_Empresa_Que_Seja_Filial_Com_Capital_Social_Da_Matriz_E_Que_Possua_Exercícios_Anteriores_Em_Aberto_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Filial_Com_Capital_Social_Informado_Na_Matriz()
        {
            var matriz = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .Criar();
            var empresa = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComDuasAnuidadesEmAberto(ValorAnuidadeFaixa7, ExercicioGeracaoAnuidade)
                .ComMatriz(matriz)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComCapitalSocialInformadoNaMatriz()
                .ComEnderecoDeCorrespondencia()
                .Criar();
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(empresa);

            var anuidade = _renegociacaoAnuidadeService.GerarRenegociacao(RenegociarAnuidadePoco(empresa), DataPrimeiroDiaAbril, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).Any());
            Assert.True(anuidade.ObterGuiasAtivasComExercicioMaiorOuIgual(ExercicioCorrente).GroupBy(g => g.Exercicio).All(g => g.Any(x => x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_filial_com_capital_social_informado_na_matriz__por_matriz_com_junta_comercial_fora_do_MS && x.Descricao == ETipoDescontoAnuidade.Por_filial_com_capital_social_informado_na_matriz.Descricao())));
        }
    }
}