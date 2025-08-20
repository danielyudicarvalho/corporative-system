namespace Test.Logic.Modules.Service.Anuidade.Profissional.ConversaoProrrogacao
{
    using Moq;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;
    public partial class GerarAnuidadeConversaoOuProrrogacaoNivelSuperiorTest : BaseGerarAnuidadeConversaoOuProrrogacaoTest
    {
        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Mesmo_Exercício_Não_Deve_Gerar_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, Today, Today.Year, (EMes)Today.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(0, titulo.Valor, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Com_Primeira_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_No_Mesmo_Exercício_Da_Quitação_Não_Deve_Gerar_Anuidade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComPrimeiraAnuidadeQuitada(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, Today, Today.Year, (EMes)Today.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(0, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Nível_Superior_Realizada_O_Campo_Exercício_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Exercício_Corrente()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade);
            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, DataUltimoDiaJaneiro, DataUltimoDiaJaneiro.Year, (EMes)DataUltimoDiaJaneiro.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.Exercicio == DataUltimoDiaJaneiro.Year));
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Fora_Do_Exercício_Da_Quitação_Deve_Gerar_Anuidade_Com_Desconto_De_15_Porcento_Em_Janeiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, DataUltimoDiaJaneiro, DataUltimoDiaJaneiro.Year, (EMes)DataUltimoDiaJaneiro.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Fora_Do_Exercício_Da_Quitação_Deve_Gerar_Anuidade_Duodécimo_Sem_Desconto_Em_Fevereiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.FEVEREIRO);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, DataUltimoDiaFevereiro, DataUltimoDiaFevereiro.Year, (EMes)DataUltimoDiaFevereiro.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Com_Anuidade_Quitada_Convertendo_Ou_Prorrogando_Título_Fora_Do_Exercício_Da_Quitação_Deve_Gerar_Anuidade_Duodécimo_Sem_Desconto_Em_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioGeracaoAnuidade);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.MARÇO);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, DataUltimoDiaMarco, DataUltimoDiaMarco.Year, (EMes)DataUltimoDiaMarco.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Deve_Gerar_Anuidade_Com_Desconto_De_15_Porcento_Em_Janeiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDescontoJaneiro);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, titulo.ValorMenosDesconto(data), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Janeiro_O_Tipo_Da_Anuidade_Deve_Ser_Integral()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Integral, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Fevereiro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.FEVEREIRO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Fevereiro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.FEVEREIRO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, EMes.FEVEREIRO, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(11, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Março_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Março_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(10, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Abril_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.ABRIL, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Abril_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.ABRIL, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);
            
            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(9, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Maio_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.MAIO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Maio_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.MAIO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(8, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Junho_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JUNHO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Junho_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JUNHO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(7, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Julho_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JULHO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Julho_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JULHO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(6, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Agosto_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.AGOSTO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Agosto_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.AGOSTO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(5, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Setembro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.SETEMBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Setembro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.SETEMBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(4, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Outubro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.OUTUBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Outubro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.OUTUBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(3, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Novembro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.NOVEMBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Novembro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.NOVEMBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(2, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Dezembro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);


            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnuidade.Complementar, titulo.AnuidadesProfissional.First().TipoAnuidadeValorID, titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Em_Dezembro_O_Tipo_Da_Anuidade_Deve_Ser_Complementar_Com_Data_De_Solicitação_E_Quantidade_De_Duodécimos_Preenchidos()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 1);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(data);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            var anuidade = titulo.AnuidadesProfissionalAtivas.Last(x => x.TipoAnuidadeValorID == ETipoAnuidade.Complementar && x.Ano == ExercicioCorrente);
            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(data, anuidade.DataSolicitacao?.Date);
            Assert.AreEqual(1, anuidade.QuantidadeDuodecimo);
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Deve_Gerar_Anuidade_Sem_Desconto_Em_Fevereiro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.FEVEREIRO, 1);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.FEVEREIRO);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Deve_Gerar_Anuidade_Sem_Desconto_Em_Março()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.MARÇO);
            var data = new DateTime(ExercicioCorrente, (int)EMes.MARÇO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Com_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Não_Deve_Gerar_Anuidade()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(0, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Definitivo_Com_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Técnico_No_Exercício_Não_Deve_Gerar_Anuidade()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorDefinitivoValidoETecnicoProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComAnuidadeDoExercicioEmAberto(ValorAnuidadeSuperior, ExercicioCorrente, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.JANEIRO, 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(0, titulo.ValorMenosDesconto(), titulo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Profissional_Nível_Superior_Provisório_Sem_Anuidade_Do_Exercício_Provisório_Convertendo_Ou_Prorrogando_Título_Nível_Superior_No_Exercício_Sendo_Aprovado_No_Próximo_Exercício_Deve_Gerar_Anuidade_Sem_Desconto_Em_Dezembro()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloSuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, (int)EMes.DEZEMBRO, 1);
            var dataFutura = data.AddYears(1);
            var valorAnuidade = CalcularERetornarValorDuodecimo(ValorAnuidadeSuperior, EMes.DEZEMBRO);

            RepositorioFeriado.Setup(x => x.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(dataFutura);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, dataFutura, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(valorAnuidade, titulo.ValorMenosDesconto(dataFutura), titulo.ObterMensagensPorExtenso());
        }
    }
}