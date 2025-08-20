namespace Test.Logic.Modules.Service.Diaria.DevolucaoValor
{
    using Test.Logic.Builders.Diaria.Prestacao;
    using Builders.Diaria.DevolucaoValor;
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    [TestFixture]
    public partial class DevolucaoValorDiariaSolicitacaoServiceTest
    {
        private readonly Guid id = Guid.NewGuid();

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_E_Não_Encontrar_Na_Base_De_Dados_A_Diária_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>()));

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_E_A_Mesma_Não_Nao_Possuir_Uma_Solicitacao_De_Devolucao_Valida_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            solicitacao.DevolucaoValorValida = null;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_E_A_Solicitacao_De_Devolucao_Não_Estiver_Com_A_Situação_AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            solicitacao.DevolucaoValorValida.SituacaoValorID = ESituacaoDiariaDevolucaoValor.PENDENTE;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_E_A_Solicitacao_De_Devolucao_Item_Não_Estiver_Com_A_Pendente_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            solicitacao.DevolucaoValorValida.DevolucaoItemValida.SituacaoValorID = ESituacaoDiariaDevolucaoValorItem.REJEITADA;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_Que_Satisfaca_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAnalisarDevolucao());

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_A_Situação_Da_Solicitacao_De_Devolucao_Deve_Ficar_FINALIZADA_E_Seu_Item_Deferida()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAnalisarDevolucao());

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDevolucaoValor.FINALIZADA, diaria.DevolucaoValorValida.SituacaoValorID);
            Assert.AreEqual(ESituacaoDiariaDevolucaoValorItem.DEFERIDA, diaria.DevolucaoValorValida.Itens.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_E_A_Situação_For_Diferente_De_DEVOLUÇÃO_DE_VALORES_A_Mesma_Não_Deve_Ser_Alterada()
        {
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(ObterDiariaParaAnalisarDevolucao());

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ObterDiariaParaAnalisarDevolucao().SituacaoValorID, diaria.SituacaoValorID);
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_E_A_Situação_For_DEVOLUÇÃO_DE_VALORES_A_Situação_Deve_Ser_Alterada_Para_Finalizada()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES;
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.FINALIZADA, diaria.SituacaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.FINALIZADA, diaria.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(EAcaoDiariaSolicitacao.Atualizar_Situação, diaria.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_Que_Possua_Bloqueio_Por_Devolucao_De_Valores_O_Mesmo_Deve_Ser_Finalizado()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            var bloqueio = DiariaSolicitacaoBloqueioBuilder
                .CriarUmaNovaDiariaSolicitacaoBloqueio()
                .ComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO)
                .ComMotivoBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores)
                .Criar();
            solicitacao.Bloqueios.Add(bloqueio);
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacaoBloqueio.FINALIZADO, bloqueio.SituacaoValorID);
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_Que_O_Comprovante_Foi_Anexado_Na_Prestacao_De_Contas_Não_Deve_Ser_Anexado_No_Processo_Adm()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();

            _documentoProcessoAdministrativoService.Invocations.Clear();

            solicitacao.DevolucaoValorValida.PrestacaoContaAnalise = DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .PossuindoComprovanteDeDevolucaoDeValor()
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA)
                .Criar();
            
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.False(_documentoProcessoAdministrativoService.Invocations.Any());
            
            //Assert.AreEqual(ESituacaoDiariaSolicitacaoBloqueio.FINALIZADO, bloqueio.SituacaoValorID);
        }

        [Test]
        public void Ao_Deferir_Uma_Devolucao_De_Valores_Que_O_Comprovante_Não_Foi_Anexado_Na_Prestacao_De_Contas_O_Arquivo_Deve_Ser_Anexado_No_Processo_Adm()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();

            _documentoProcessoAdministrativoService.Invocations.Clear();

            solicitacao.DevolucaoValorValida.PrestacaoContaAnalise = DiariaPrestacaoContaAnaliseBuilder
                .CriarUmaNovaDiariaPrestacaoContaAnalise()
                .ComSituacao(ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA)
                .Criar();

            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Deferir(id, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.True(_documentoProcessoAdministrativoService.Invocations.Any());

            //Assert.AreEqual(ESituacaoDiariaSolicitacaoBloqueio.FINALIZADO, bloqueio.SituacaoValorID);
        }
        
        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_E_Não_Encontrar_Na_Base_De_Dados_A_Diária_Retornar_Quebra_De_Regra()
        {
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>()));

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_E_A_Mesma_Não_Nao_Possuir_Uma_Solicitacao_De_Devolucao_Valida_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            solicitacao.DevolucaoValorValida = null;
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_E_A_Solicitacao_De_Devolucao_Não_Estiver_Com_A_Situação_AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            solicitacao.DevolucaoValorValida.SituacaoValorID = ESituacaoDiariaDevolucaoValor.PENDENTE;
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_E_A_Solicitacao_De_Devolucao_Item_Não_Estiver_Com_A_Pendente_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            solicitacao.DevolucaoValorValida.Itens.Last().SituacaoValorID = ESituacaoDiariaDevolucaoValorItem.REJEITADA;
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_E_Não_Informar_A_Justificativa_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .ComDiariaMotivoRejeicaoID(15)
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_E_Não_Informar_O_Motivo_Retornar_Quebra_De_Regra()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .ComJustificativaRejeicao("Teste")
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.False(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_Que_Satisfaca_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .ComDiariaMotivoRejeicaoID(15)
                .ComJustificativaRejeicao("Teste")
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Rejeitar_Uma_Devolucao_De_Valores_A_Situação_Da_Devolucao_Deve_Ser_Rejeitada()
        {
            var solicitacao = ObterDiariaParaAnalisarDevolucao();
            var devolucaoItemTela = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .ComDiariaMotivoRejeicaoID(15)
                .ComJustificativaRejeicao("Teste")
                .Criar();
            _repository.Setup(x => x.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            var diaria = _service.Rejeitar(id, devolucaoItemTela, _usuarioLogado);

            Assert.True(diaria.EhValido, diaria.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaDevolucaoValor.REJEITADA, diaria.DevolucaoValorValida.SituacaoValorID);
            Assert.AreEqual(ESituacaoDiariaDevolucaoValorItem.REJEITADA, diaria.DevolucaoValorValida.Itens.Last().SituacaoValorID);
        }

        private DiariaSolicitacao ObterDiariaParaAnalisarDevolucao()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .Criar();
            var itemDevolucao = DiariaDevolucaoValorItemBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacaoItem()
                .ComSituacao(ESituacaoDiariaDevolucaoValorItem.PENDENTE)
                .Criar();
            var devolucaoValor = DiariaDevolucaoValorBuilder
                .CriarUmaNovaDiariaDevolucaoSolicitacao()
                .ComSituacao(ESituacaoDiariaDevolucaoValor.AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES)
                .ComItemValido(itemDevolucao)
                .Criar();
            return DiariaSolicitacaoBuilder.CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS)
                .ComDevolucaoValorValida(devolucaoValor)
                .Criar();
        }
    }
}