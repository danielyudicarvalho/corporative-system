namespace Test.Logic.Modules.Service.Diaria.Solicitacao.AtualizarSituacao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoDiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_De_Diária_Esteja_Aguardando_Prestação_De_Contas_Com_Período_Inferior_A_10_Dias_Não_Deve_Adicionar_Bloqueio()
        {
            var solicitacao = SolicitacaoAguardandoPrestacaoContasValidaParaBloqueio();
            solicitacao.Roteiros.First().DataHoraFim = Today;
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(ConfiguracaoQtdDiasSemRealizarPrestacao());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.False(solicitacao.BloqueiosAtivos.Any(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_De_Diária_Esteja_Aguardando_Prestação_De_Contas_E_Possua_Bloqueio_Ativo_Para_Prestação_De_Contas_Não_Deve_Adicionar_Novo_Bloqueio()
        {
            var solicitacao = SolicitacaoAguardandoPrestacaoContasValidaParaBloqueio();
            var bloqueio = DiariaSolicitacaoBloqueioBuilder
                .CriarUmaNovaDiariaSolicitacaoBloqueio()
                .ComDiariaSolicitacaoBloqueioID(10)
                .ComSolicitacao(solicitacao)
                .ComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO)
                .ComMotivoBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas)
                .Criar();
            solicitacao.Bloqueios.Add(bloqueio);
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(ConfiguracaoQtdDiasSemRealizarPrestacao());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.AreEqual(1, solicitacao.BloqueiosAtivos.Count(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_De_Diária_Esteja_Aguardando_Prestação_De_Contas_E_A_Configuração_De_Qtd_De_Dias_Não_Exista_Na_Base_De_Dados_Não_Deve_Adicionar_Bloqueio()
        {
            var solicitacao = SolicitacaoAguardandoPrestacaoContasValidaParaBloqueio();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>()));
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.False(solicitacao.BloqueiosAtivos.Any(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_De_Diária_Esteja_Aguardando_Prestação_De_Contas_E_A_Configuração_De_Qtd_De_Dias_Não_Possua_O_Campo_Inteiro_Preenchido_Não_Deve_Adicionar_Bloqueio()
        {
            var configuracao = ConfiguracaoQtdDiasSemRealizarPrestacao();
            configuracao.Inteiro = null;
            var solicitacao = SolicitacaoAguardandoPrestacaoContasValidaParaBloqueio();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracao);
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.False(solicitacao.BloqueiosAtivos.Any(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
            }, mensagem => { }, _usuarioLogado);
        }

        [Test]
        public void Dado_Atualizar_Situação_Em_Que_A_Solicitação_Realizada_De_Diária_Que_Esteja_Aguardando_Prestação_De_Contas_A_Solicitação_De_Diária_Deve_Possuir_Bloqueio_Ativo_De_Prestação_De_Contas()
        {
            var solicitacao = SolicitacaoAguardandoPrestacaoContasValidaParaBloqueio();
            _repository.Setup(x => x.ObterComSituacaoGerarProcesso()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesQueEstaoAguardandoAssinaturaQueForamAssinadosOuDocumentoRecebidoQueForamAssinados()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);
            _repository.Setup(x => x.ObterSolicitacoesParaBloquearPorFaltaDePrestacaoDeContas()).Returns(new List<DiariaSolicitacao> { solicitacao }.AsQueryable());
            _configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(ConfiguracaoQtdDiasSemRealizarPrestacao());
            _repository.Setup(x => x.ObterSolicitacoesComReembolsoAprovadoParaAnexarDocNoProcessoAdm()).Returns(Enumerable.Empty<DiariaSolicitacao>().AsQueryable);

            _service.Atualizar((total, qtdProcessados) =>
            {
                Assert.True(solicitacao.BloqueiosAtivos.Any(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas));
            }, mensagem => { }, _usuarioLogado);
        }

        private DiariaSolicitacao SolicitacaoAguardandoPrestacaoContasValidaParaBloqueio()
        {
            var roteiro = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComDataHoraFim(Today.AddDays(-12))
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}159753")
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProtocolo(protocolo)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS)
                .AdicionarRoteiro(roteiro)
                .Criar();
        }
        private ConfiguracaoModulo ConfiguracaoQtdDiasSemRealizarPrestacao()
        {
            return ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComTipo(ETipoConfiguracaoModulo.Quantidade_dias_sem_realizar_prestação_de_contas)
                .ComInteiro(10)
                .Criar();
        }
    }
}