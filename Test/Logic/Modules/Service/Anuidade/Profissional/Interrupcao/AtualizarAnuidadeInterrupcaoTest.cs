namespace Test.Logic.Modules.Service.Anuidade.Profissional.Interrupcao
{
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Test.Logic.Builders.Anuidade.Cobranca;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.DividaAtiva;
    using Test.Logic.Builders.Financeiro.Anuidade.Profissional.AnuidadeProfissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class GerarAnuidadeInterrupcaoTest 
    {

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_Nao_For_Possivel_Obter_O_Titulo_Financeiro_Retornar_Quebra_De_Regra()
        {

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Titulo_Financeiro_Nao_For_De_Anuidade_De_Interrupcao_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.AnuidadesProfissional.Clear();

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Titulo_Financeiro_Possuir_Guias_Ativas_Nao_Vencidas_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Guias.Add(GuiaBuilder.CriarUmaGuia().ComSituacao(ESituacaoGuia.ATIVO).ComDataVencimento(DateTime.Today.AddDays(5)).ComValor(100).Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_Nao_For_Possivel_Obter_O_Profissional_Do_Titulo_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Pessoa = PessoaFisicaBuilder.CriarUmaNovaPessoaFisica().Criar();

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_A_Mesma_Estiver_Em_Cobranca_Com_Situacao_Encaminhar_Para_Divida_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((ProfissionalSistema)tituloBD.Pessoa).AnuidadeCobrancas.Add( AnuidadeCobrancaBuilder.CriarUmaNovaAnuidadeCobranca()
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .AdicionarExercicio(AnuidadeCobrancaExercicioBuilder.CriarUmaNovaAnuidadeCobrancaExercicio()
                    .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                    .ComExercicio(ExercicioCorrente)
                    .Criar())
                .Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_A_Mesma_Estiver_Em_Cobranca_Na_Divida_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((ProfissionalSistema)tituloBD.Pessoa).AnuidadesProfissionalValidas.First().DividasAtiva.Add( DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComDividaAtiva(DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                    .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA).Criar())
                .Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Nao_Possuir_Endereco_De_Correspondencia_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Pessoa.Enderecos.First().TipoEnderecoValorID = ETipoEndereco.RESIDENCIAL;

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Restricao_Que_Impede_Geracao_De_Anuidade_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            tituloBD.Pessoa.Restricoes.Add(RestricaoBuilder.CriarUmaNovaRestricao().ComSituacao(ESituacaoRestricao.ATIVO).ComTipoRestricao(ETipoRestricao.Decisão_Judicial________Impede_cobrança_Anuidade).Criar());

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Uma_Anuidade_Integral_Para_O_Exercicio_Quite_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((ProfissionalSistema)tituloBD.Pessoa).AnuidadesProfissional.Add(AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioCorrente)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Quite(600, ExercicioCorrente)
                .Criar());
               

            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Uma_Anuidade_Do_Exercicio_Anterior_Em_Aberto_Retornar_Quebra_De_Regra()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((ProfissionalSistema)tituloBD.Pessoa).AnuidadesProfissional.Add(AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioCorrente -1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(600,ExercicioCorrente-1)
                .Criar());


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.False(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Uma_Anuidade_Do_Exercicio_Anterior_Em_Aberto_Na_Divida_Retornar_Sucesso()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);

            ((ProfissionalSistema)tituloBD.Pessoa).AnuidadesProfissional.Add(AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComAnuidadeProfissionalID(Guid.NewGuid().GetHashCode())
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(ExercicioCorrente - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .EmAberto(600, ExercicioCorrente - 1)
                 .AdicionarDividaAtivaAnuidade(DividaAtivaAnuidadeBuilder
                        .CriarUmaNovaDividaAtivaAnuidade()
                        .ComExercicio(ExercicioCorrente -1)
                        .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                        .ComDividaAtiva(DividaAtivaBuilder
                                .CriarUmaNovaDividaAtiva()
                                .ComSituacao(ESituacaoDividaAtiva.EM_PROTESTO)
                                .Criar())
                        .Criar())
                .Criar());


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_A_Mesma_Deve_Possuir_Guias_Ativas_Sem_Boleto()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any());

        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Quando_A_Mesma_Nao_For_Do_Exrcicio_Atual_Deve_Possuir_Uma_Guia_Com_20_Por_Cento_De_Multa()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente -1, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(x => x.AcrescimoDecrescimo == null));
            Assert.True(titulo.GuiasAtivas.Any(x =>  x.AcrescimoDecrescimo != null && x.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa));

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_A_Guia_Anterior_Deve_Ser_Cancelada()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any());
            Assert.True(titulo.Guias.Any(x => x.SituacaoValorID == ESituacaoGuia.CANCELADO));

        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Desconto_Por_Doenca_Grave_O_Desconto_Deve_Ser_Mantido()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);
            tituloBD.AnuidadesProfissionalAtivas.First().ProfissionalSistema.TipoDataDeDescontoValorID = ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE;
            tituloBD.AnuidadesProfissionalAtivas.First().ProfissionalSistema.DataInicioDesconto = DateTime.Today.AddYears(-5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(x=>x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave));
            

        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Desconto_POR_TEMPO_DE_CONTRIBUIÇÃO_Deve_Ser_Mantido()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);
            tituloBD.AnuidadesProfissionalAtivas.First().ProfissionalSistema.TipoDataDeDescontoValorID = ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO;
            tituloBD.AnuidadesProfissionalAtivas.First().ProfissionalSistema.DataInicioDesconto = DateTime.Today.AddYears(-5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave));


        }

        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_E_O_Profissional_Possuir_Desconto_POR_IDADE_Deve_Ser_Mantido()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);
            tituloBD.AnuidadesProfissionalAtivas.First().ProfissionalSistema.TipoDataDeDescontoValorID = ETipoDataDeDescontoProfissional.POR_IDADE;
            tituloBD.AnuidadesProfissionalAtivas.First().ProfissionalSistema.DataInicioDesconto = DateTime.Today.AddYears(-5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.GuiasAtivas.Any(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave));


        }


        [Test]
        public void Ao_Atualizar_Anuidae_De_Interrupcao_A_Guia_Gerada_Deve_Ser_Vinculada_Na_Parcela()
        {
            var tituloBD = TituloAnuidadeDeInterrupcao(ExercicioCorrente - 1, 5);


            RepositorioTituloFinanceiro.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(tituloBD);

            var titulo = _gerarAnuidadeService.AtualizarAnuidadeInterrupcao(0, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.AnuidadesProfissionalAtivas.Any(x => x.ParcelasValidas.Any(p => p.GuiasAtivas.Any())));
            
        }


        private Titulo TituloAnuidadeDeInterrupcao(int exercicio, int qtdDuodecimo)
        {

            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComAnuidadeDoExercicioEmAberto(300, exercicio, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();

            profissional.AnuidadesProfissionalValidas.First().TipoAnuidadeValorID = ETipoAnuidade.Proporcional_de_Interrupção;
            profissional.AnuidadesProfissionalValidas.First().QuantidadeDuodecimo = qtdDuodecimo;
            profissional.AnuidadesProfissionalValidas.First().DataSolicitacao = new DateTime(exercicio,qtdDuodecimo,1);
            

            var titulo = TituloBuilder.CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComPessoa(profissional)
                .AdicionarGuia(
                    GuiaBuilder
                        .CriarUmaGuia()
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComValor(300)
                        .ComNumeroDeParcela(1)
                        .ComExercicio(exercicio)
                        .Criar()
                    )
                .Criar();

            titulo.AnuidadesProfissional = profissional.AnuidadesProfissional;

            return titulo;
        }
    }
}