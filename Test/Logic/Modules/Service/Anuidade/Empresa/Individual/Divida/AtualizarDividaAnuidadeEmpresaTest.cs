namespace Test.Logic.Modules.Service.Anuidade.Empresa.Individual
{
    using Builders.Anuidade.Cobranca;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Builders.DividaAtiva;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::Domain.Logic.Services.Anuidade.Empresa;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtualizarDividaAnuidadeEmpresaTeste : AnuidadeTestBase
    {
        public AtualizarDividaAnuidadeEmpresaTeste()
        {
            renegociacaoAnuidadeService = new Mock<IRenegociacaoAnuidadeService>();

            GerarAnuidadeEmpresaService = new GeraAnuidadeEmpresaService(RepositorioTituloFinanceiro.Object, RepositorioCriterio.Object, RepositorioFeriado.Object, AnuidadeEmpresaService, renegociacaoAnuidadeService.Object, RepositorioEmpresaSistema.Object);
            ConfigurarMok();
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_A_Empresa_Informada_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var titulo = GerarAnuidadeEmpresaService.AtualizarDividaExercicio(10, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_A_Empresa_Informada_Possua_Anuidade_Do_Exercício_Anterior_Em_Aberto_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ComDuasAnuidadesEmAberto(CapitalSocialFaixa7, Today.Year)
                .Criar();
            empresaSistema.AnuidadesEmpresa.Last(a => a.Ano == Today.Year).Parcelas.ToList().ForEach(p => p.Boleto = null);
            empresaSistema.AnuidadesEmpresa.Last(a => a.Ano == Today.Year).Titulo.Guias.Clear();
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(empresaSistema);

            var titulo = GerarAnuidadeEmpresaService.AtualizarDividaExercicio(empresaSistema.PessoaID, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_A_Empresa_Informada_Possua_Anuidade_Do_Exercício_Em_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaValidaParaAtualizarDividaExercicio();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComDividaAtivaID(10)
                .Criar();
            var dividaAtivaAnuidade = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeEmpresa(empresaSistema.AnuidadesEmpresa.Last())
                .ComDividaAtiva(dividaAtiva)
                .Criar();
            empresaSistema.AnuidadesEmpresa.Last().DividasAtiva.Add(dividaAtivaAnuidade);
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(empresaSistema);

            var titulo = GerarAnuidadeEmpresaService.AtualizarDividaExercicio(empresaSistema.PessoaID, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_A_Empresa_Informada_Possua_Cobrança_De_Anuidade_Do_Exercício_Para_Encaminhar_Para_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var empresaSistema = EmpresaValidaParaAtualizarDividaExercicio();
            var anuidadeCobrancaExercicio = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComExercicio(Today.Year)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .ComAnuidadeCobrancaExercicioID(10)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .AdicionarExercicio(anuidadeCobrancaExercicio)
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .Criar();
            empresaSistema.AnuidadeCobrancas.Add(anuidadeCobranca);
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(empresaSistema);

            var titulo = GerarAnuidadeEmpresaService.AtualizarDividaExercicio(empresaSistema.PessoaID, Today.Year, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Em_Que_A_Empresa_Informada_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaValidaParaAtualizarDividaExercicio());

            var titulo = GerarAnuidadeEmpresaService.AtualizarDividaExercicio(10, Today.Year, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Atualizar_Divida_Do_Exercício_Realizada_O_Empresa_Deve_Possuir_Anuidade_Do_Exercício_Com_Guias_Ativas()
        {
            RepositorioEmpresaSistema.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EmpresaValidaParaAtualizarDividaExercicio());

            var titulo = GerarAnuidadeEmpresaService.AtualizarDividaExercicio(10, Today.Year, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(g => g.Exercicio == Today.Year));
        }

        private EmpresaSistema EmpresaValidaParaAtualizarDividaExercicio()
        {
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondencia()
                .ÉMatriz()
                .ComCapitalSocial(CapitalSocialFaixa7)
                .ComAnuidadeDoExercicioQuitada(Today.Year - 1, ValorAnuidadeFaixa7)
                .ComAnuidadeDoExercicioEmAberto(CapitalSocialFaixa7, Today.Year)
                .Criar();
            empresaSistema.AnuidadesEmpresa.Last(a => a.Ano == Today.Year).Parcelas.ToList().ForEach(p => p.Boleto = null);
            empresaSistema.AnuidadesEmpresa.Last(a => a.Ano == Today.Year).Titulo.Guias.Clear();

            return empresaSistema;
        }

        private void ConfigurarMok()
        {
            RepositorioCriterio.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioCriterio.Setup(_ => _.ObterPorID(It.IsAny<object>())).Returns(CriterioCobrancaFactory.CriterioCobrancaEmpresa(ExercicioCorrente, ValorAnuidadeFaixa1, ValorAnuidadeFaixa2, ValorAnuidadeFaixa3, ValorAnuidadeFaixa4, ValorAnuidadeFaixa5, ValorAnuidadeFaixa6, ValorAnuidadeFaixa7));
            RepositorioEmpresaSistema.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(EmpresaSistemaFactory.GeraEmpresaComCapitalSocial(CapitalSocialFaixa1));
        }
    }
}