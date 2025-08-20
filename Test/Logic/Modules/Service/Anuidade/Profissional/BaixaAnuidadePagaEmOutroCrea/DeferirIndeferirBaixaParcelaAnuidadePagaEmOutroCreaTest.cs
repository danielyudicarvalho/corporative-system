using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.BaixaAnuidadePagaEmOutroCrea
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro.Anuidade.Profissional.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Anuidade;
    using global::Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Anuidade.BaixaAnuidadeOutroCrea;
    using global::Domain.Logic.Services.Anuidade.Profissional;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class DeferirIndeferirBaixaParcelaAnuidadePagaEmOutroCreaTest
    {
        private readonly IAprovarSolicitacaoBaixaAnuidadeService _service;
        private readonly Mock<ISolicitacaoBaixaAnuidadeRepository> _repositorioSolicitacaoBaixaAnuidade;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", GrupoAcessoID = 1, UsuarioID = 10, PessoaID = 1 };

        public DeferirIndeferirBaixaParcelaAnuidadePagaEmOutroCreaTest()
        {
            _repositorioSolicitacaoBaixaAnuidade = new Mock<ISolicitacaoBaixaAnuidadeRepository>();
            var repositorioFeriado = new Mock<IFeriadoRepository>();
            var protocoloService = new Mock<IProtocoloService>();
            var repositorioAnuidadeProfissional = new Mock<IAnuidadeProfissionalRepository>();
            var repositorioAnuidadeProfissionalParcela = new Mock<IAnuidadeProfissionalParcelaRepository>();
            var repositorioTituloFinanceiro = new Mock<ITituloFinanceiroRepository>();
            var repositorioCriterioCobranca = new Mock<ICriterioCobrancaRepository>();
            var configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            var profissionalRepository = new Mock<IProfissionalSistemaRepository>();

            ConfigurarMok(repositorioFeriado, protocoloService, repositorioAnuidadeProfissional, repositorioAnuidadeProfissionalParcela);

            var anuidadeProfissionalService = new AnuidadeProfissionalService(repositorioAnuidadeProfissional.Object, repositorioTituloFinanceiro.Object, repositorioFeriado.Object, repositorioCriterioCobranca.Object, repositorioAnuidadeProfissionalParcela.Object, configuracaoModuloRepository.Object,profissionalRepository.Object);
            _service = new AprovarSolicitacaoBaixaAnuidadeService(_repositorioSolicitacaoBaixaAnuidade.Object, anuidadeProfissionalService);
        }

        private void ConfigurarMok(Mock<IFeriadoRepository> repositorioFeriado, Mock<IProtocoloService> protocoloService, Mock<IAnuidadeProfissionalRepository> repositorioAnuidadeProfissional, Mock<IAnuidadeProfissionalParcelaRepository> repositorioAnuidadeProfissionalParcela)
        {
            protocoloService.Setup(_ => _.GerarProtocolo(It.IsAny<ETipoProtocolo>())).Returns(new Protocolo { NumeroProtocolo = "20170000000", TipoProtocoloValorID = ETipoProtocolo.Baixa_Anuidade, Tipo = "B" });
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.Inserir(It.IsAny<SolicitacaoBaixaAnuidade>())).Returns(true);
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade().Criar());
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.Atualizar(It.IsAny<SolicitacaoBaixaAnuidade>())).Returns(true);
            repositorioFeriado.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(DateTime.Now);
            repositorioAnuidadeProfissional.Setup(_ => _.Atualizar(It.IsAny<AnuidadeProfissional>())).Returns(true);
            repositorioAnuidadeProfissionalParcela.Setup(_ => _.Atualizar(It.IsAny<AnuidadeProfissionalParcela>())).Returns(true);
        }

        [Test]
        public void Dada_Solicitação_Diferente_De_Ativa_Ao_Chamar_Método_PodeDeferirOuIndeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.EXCLUÍDA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Ativa_Ao_Chamar_Método_PodeDeferirOuIndeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Tenha_Parcelas_A_Serem_Deferidas_Ou_Indeferidas_Ao_Chamar_Método_PodeDeferirOuIndeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                //.ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.PodeDeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Tenha_Parcelas_A_Serem_Deferidas_Ou_Indeferidas_Ao_Chamar_Método_PodeDeferirOuIndeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.PodeDeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Sejam_Do_Confea_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComAnuidadeRecebidaDoConfea(DateTime.Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Sejam_Do_Confea_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                //.ComAnuidadeRecebidaDoConfea(Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Tenham_Baixa_Automática_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioQuitadaPorBaixaAutomatica(DateTime.Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Tenham_Baixa_Automática_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                //.ComAnuidadeDoExercicioQuitadaPorBaixaAutomatica(Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Tenham_Pagamento_A_Menor_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComAnuidadeDoExercicioComPagamentoAMenor(DateTime.Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Tenham_Pagamento_A_Menor_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                //.ComAnuidadeDoExercicioComPagamentoAMenor(Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Sejam_Do_Sistema_Legado_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComAnuidadeDoSistemaLegado(DateTime.Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Tenha_AnuidadeProfissional_Referente_Aos_Exercícios_Informados_Que_Sejam_Do_Sistema_Legado_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                //.ComAnuidadeDoSistemaLegado(Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Tenha_AnuidadeProfissional_Que_Seja_De_Renegociação_Referente_Aos_Exercícios_Informados_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .ComRenegociacaoEmAberto(DateTime.Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Que_Não_Tenha_AnuidadeProfissional_Que_Seja_De_Renegociação_Referente_Aos_Exercícios_Informados_Ao_Chamar_Método_PodeDeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                //.ComRenegociacaoEmAberto(Today.Year, 10, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Técnico)
                .Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuário_Que_Não_Seja_Funcionário_Do_CREA_Ao_Chamar_Método_PodeDeferirOuIndeferirParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_Avaliação()
        {
            _usuarioLogado.GrupoAcessoID = (int)EGrupoAcesso.EXTERNO;
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);
            _usuarioLogado.GrupoAcessoID = (int)EGrupoAcesso.CREA;

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Usuário_Que_Seja_Funcionário_Do_CREA_Ao_Chamar_Método_PodeDeferirOuIndeferirParcelasDaSolicitacao_Deve_Permitir_Realizar_Avaliação()
        {
            _usuarioLogado.GrupoAcessoID = (int)EGrupoAcesso.CREA;
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.Protocolo = new Protocolo();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_Parcelas_Para_Deferir_Ou_Indeferir_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                //.ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_Parcelas_Para_Deferir_Ou_Indeferir_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Sem_Situação_Da_Aprovação_Para_Deferir_Ou_Indeferir_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                //.ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_Situação_Da_Aprovação_Para_Deferir_Ou_Indeferir_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_A_Situação_Indeferida_E_Sem_Justificativa_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.INDEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_A_Situação_Indeferida_E_Com_Justificativa_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa("Teste")
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.INDEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_A_Situação_Arquivada_E_Sem_Justificativa_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Não_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.ARQUIVADA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.False(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Solicitação_Com_A_Situação_Arquivada_E_Com_Justificativa_Ao_Chamar_Método_EstadoValidoAvaliarParcelasDaSolicitacao_Deve_Permitir_Realizar_A_Avaliação()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa("Teste")
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.ARQUIVADA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Aprovação_Realizada_Quando_O_Profissional_Não_Possuir_Anuidade_Gerada_Deve_Gerar_Anuidade()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.Anuidades.Any(), solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Aprovação_Realizada_Quando_O_Profissional_Não_Possuir_Anuidade_Gerada_Deve_Gerar_Anuidade_E_O_Total_De_Anuidades_Geradas_Deve_Corresponder_Aos_Exercícios_Informados()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);

            Assert.True(solicitacaoBaixaAnuidade.Anuidades.Any(), solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoBaixaAnuidade.Anuidades.Count, solicitacaoBaixaAnuidade.Anos.Count, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Aprovação_Realizada_Ao_Deferir_Todas_As_Parcelas_Deferidas_Devem_Estar_Com_A_Situação_Deferida()
        {
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);
            solicitacaoBaixaAnuidade.VerificaSeParcelasEstaoComSituacaoDeAprovacao(solicitacaoBaixaAnuidade.ParcelasJaPagas, ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.DEFERIDA);

            Assert.True(solicitacaoBaixaAnuidade.EhValido, solicitacaoBaixaAnuidade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Aprovação_Realizada_Ao_Deferir_Todas_As_Parcelas_Da_AnuidadeProfissional_Devem_Estar_Baixadas()
        {
            var anuidadeProfissional = new AnuidadeProfissional();
            var solicitacaoBaixaAnuidade = SolicitacaoBaixaAnuidadeBuilder.CriarUmaNovaSolicitacaoBaixaAnuidade()
                .ComTotalParcelas(5)
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComAno(new List<int> { DateTime.Today.Year })
                .ComParcelasAguardandoAprovacao(new List<int> { 1, 2, 3 })
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA)
                .ComSolicitacaoBaixaAnuidadeID(1)
                .ComJustificativa(string.Empty)
                .ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar.DEFERIDA)
                .ComParcelasJaPagas(new List<int> { 1, 2, 3 })
                .Criar();
            solicitacaoBaixaAnuidade.ProfissionalSistema = ProfissionalSistemaBuilder.CriarUmNovoProfissional().Criar();
            _repositorioSolicitacaoBaixaAnuidade.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoBaixaAnuidade);

            solicitacaoBaixaAnuidade = _service.DeferirOuIndeferirParcelasDaSolicitacao(solicitacaoBaixaAnuidade, _usuarioLogado);
            anuidadeProfissional.VerificaSeParcelasDaAnuidadeProfissionalEstaoComSituacaoBaixadas(solicitacaoBaixaAnuidade, solicitacaoBaixaAnuidade.ParcelasJaPagas);

            Assert.True(anuidadeProfissional.EhValido, anuidadeProfissional.ObterMensagensPorExtenso());
        }
    }
}