using Moq;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.ConversaoProrrogacao
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarAnuidadeConversaoOuProrrogacaoNivelTecnicoTest : BaseGerarAnuidadeConversaoOuProrrogacaoTest
    {
        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Nível_Técnico_No_Mesmo_Exercício_Não_Deve_Gerar_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeTecnico, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, Today, Today.Year, (EMes)Today.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(0, anuidade.Valor, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Com_Primeira_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_No_Mesmo_Exercício_Da_Quitação_Não_Deve_Gerar_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioValido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComPrimeiraAnuidadeQuitada(ValorAnuidadeTecnico, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, Today, Today.Year, (EMes)Today.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(0, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Sem_Título_A_Ser_Convertido_Ou_Prorrogado_Não_Deve_Gerar_Anuidade()
        {
            var profissionalTitulo = ProfissionalTituloBuilder
                .CriarUmnovoProfissionalTitulo()
                .ComDataFim(Today.AddDays(-1))
                .ComUsuarioCadastroID(10)
                .ComSituacao(ESituacaoProfissionalTitulo.ATIVO)
                .ComDataCadastro(Now)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, profissionalTitulo, Today, Today.Year, (EMes)Today.Month, UsuarioLogado);

            Assert.False(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Nível_Técnico_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Corrente()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoDefinitivoValidoESuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 1, 1);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.All(g => g.Exercicio == ExercicioCorrente));
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Com_Anuidade_Em_Aberto_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Mesmo_Exercício_Deve_Gerar_Anuidade_Integral_Com_Desconto_De_15_Porcento_Em_Janeiro_Menos_O_Valor_Ja_Pago_Na_Anuidade_De_Técnico()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoDefinitivoValidoESuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComPagamentoIniciadoEmAberto(ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico - profissional.AnuidadesProfissional.First().Titulo.Valor, PorcentagemDescontoJaneiro);
            var data = new DateTime(ExercicioCorrente, 1, 1);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(data), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Fora_Do_Exercício_Da_Quitação_Deve_Gerar_Anuidade_Com_Desconto_De_15_Porcento_Em_Janeiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeTecnico, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDescontoJaneiro);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, DataUltimoDiaJaneiro, DataUltimoDiaJaneiro.Year, (EMes)DataUltimoDiaJaneiro.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Fora_Do_Exercício_Da_Quitação_Deve_Gerar_Anuidade_Duodécimo_Sem_Desconto_Em_Fevereiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeTecnico, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, EMes.FEVEREIRO);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, DataUltimoDiaFevereiro, DataUltimoDiaFevereiro.Year, (EMes)DataUltimoDiaFevereiro.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Fora_Do_Exercício_Da_Quitação_Deve_Gerar_Anuidade_Duodécimo_Sem_Desconto_Em_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioGeracaoAnuidade);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeTecnico, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, EMes.MARÇO);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, DataUltimoDiaMarco, DataUltimoDiaMarco.Year, (EMes)DataUltimoDiaMarco.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Definitivo_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Mesmo_Exercício_A_Partir_De_Julho_Não_Deve_Gerar_Anuidade()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoDefinitivoValido()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeTecnico, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            profissional.AnuidadesProfissional.First().Titulo.Valor = ValorAnuidadeTecnico;
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 7, 1);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(0, anuidade.Valor, anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Técnico_No_Exercício_Deve_Gerar_Anuidade_Com_Desconto_De_15_Porcento_Em_Janeiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeTecnico, PorcentagemDescontoJaneiro);
            var data = new DateTime(ExercicioCorrente, 1, 1);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(data), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Técnico_No_Exercício_Deve_Gerar_Anuidade_Sem_Desconto_Em_Fevereiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 2, 1);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, EMes.FEVEREIRO);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Técnico_No_Exercício_Deve_Gerar_Anuidade_Sem_Desconto_Em_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 3, 1);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, EMes.MARÇO);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Técnico_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Técnico_No_Exercício_Sendo_Aprovado_No_Próximo_Exercício_Deve_Gerar_Anuidade_Sem_Desconto_Em_Dezembro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeTecnico, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 1);
            var dataFutura = data.AddYears(1);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeTecnico, EMes.DEZEMBRO);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(dataFutura);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, dataFutura, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, anuidade.ValorMenosDesconto(), anuidade.ObterMensagensPorExtenso());
        }
    }
}