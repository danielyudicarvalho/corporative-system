namespace Test.Logic.Modules.Service.Diaria.DevolucaoValor
{
    using Builders.Cadastro.Arquivo;
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using global::Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using Moq;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public partial class DevolucaoValorDiariaSolicitacaoServiceTest
    {
        private const string NomeDoBancoArquivoAtivo = "nomeDoBancoArquivoAtivo";

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.RealizarDevolucaoValor(Guid.NewGuid(), RealizarDevolucaoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Realizada_A_Situação_Da_Solicitação_De_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Análise_Da_Devolução_De_Valores()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            solicitacao = _service.RealizarDevolucaoValor(solicitacao.Id, RealizarDevolucaoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES, solicitacao.DevolucaoValorValida.SituacaoValorID);
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Realizada_A_Solicitação_De_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Deve_Deve_Possuir_Devolução_Item_Valida()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            solicitacao = _service.RealizarDevolucaoValor(solicitacao.Id, RealizarDevolucaoTela(), NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, solicitacao.DevolucaoValorValida.DevolucaoItemValida);
        }

        [Test]
        public void Dado_Realizar_Devolução_De_Valor_Realizada_A_Solicitação_De_Devolução_De_Valor_Valida_Da_Solicitação_De_Diária_Deve_Deve_Possuir_Devolução_Item_Valida_Com_Os_Valores_Informados_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaRealizarDevolucaoValores();
            var realizarDevolucaoTela = RealizarDevolucaoTela();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _anexoService.Setup(_ => _.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            solicitacao = _service.RealizarDevolucaoValor(solicitacao.Id, realizarDevolucaoTela, NomeDoBancoArquivoAtivo, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(realizarDevolucaoTela.Observacao, solicitacao.DevolucaoValorValida.DevolucaoItemValida.Observacao);
            Assert.AreNotEqual(null, solicitacao.DevolucaoValorValida.DevolucaoItemValida.SumarioAnexoID);
        }

        private DiariaDevolucaoValorItem RealizarDevolucaoTela()
        {
            var sumarioAnexo = SumarioAnexoBuilder
                .CriarUmNovoAnexo()
                .ComSumarioAnexoID(10)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivoID(Guid.NewGuid())
                .ComArquivo(new byte[50])
                .ComNomeArquivo("Comprovante Pagamento.pdf")
                .ComSumarioAnexo(sumarioAnexo)
                .Criar();
            return DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .ComObservacao("Observação")
                .ComComprovantePagamento(anexo)
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaRealizarDevolucaoValores()
        {
            var devolucaoValor = DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComSituacao(ESituacaoDiariaDevolucaoValor.PENDENTE)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES)
                .ComDevolucaoValorValida(devolucaoValor)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
        }
    }
}