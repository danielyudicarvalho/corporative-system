namespace Test.Logic.Modules.Service.Diaria.Reembolso
{
    using Builders.Diaria;
    using Builders.Diaria.Reembolso;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Reembolso;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaReembolsoServiceTest
    {
        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Solicitação_De_Diária_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>()));

            var solicitacao = _service.Analisar(Guid.NewGuid(), ReembolsoDeferidoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Em_Que_A_Situação_Seja_Rejeitado_E_O_Motivo_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoRejeitadoTela(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoDeferidoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.DataAtualizacao.HasValue && r.DataAtualizacao.Value.Date == Today && r.UsuarioAtualizacaoID.HasValue && r.UsuarioAtualizacaoID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Os_Campos_Data_Análise_E_Usuário_Análise_Devem_Estar_Preenchidos_E_Devem_Ser_Validos()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoDeferidoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.DataAnalise.HasValue && r.DataAnalise.Value.Date == Today && r.UsuarioAnaliseID.HasValue && r.UsuarioAnaliseID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pelo_Deferimento_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Com_Situação_De_Análise_Deferida()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoDeferidoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.DEFERIDO));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pelo_Deferimento_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Aguardando_Autorização()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoDeferidoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pelo_Deferimento_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Aguardando_Autorização_Com_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoDeferidoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.DEFERIDO && r.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Análise_de_Reembolso_Realizada && h.SituacaoValorID == ESituacaoDiariaReembolso.AGUARDANDO_AUTORIZAÇÃO)));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pela_Rejeição_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Com_Situação_De_Análise_Rejeitado()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoRejeitadoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pela_Rejeição_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Rejeitado_Com_Histórico_Valido()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, ReembolsoRejeitadoTela(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO && r.Historicos.Any(h => h.AcaoValorID == EAcaoDiariaReembolso.Análise_de_Reembolso_Realizada && h.SituacaoValorID == r.SituacaoValorID)));
        }

        [Test]
        public void Dado_Analisar_Reembolso_Realizado_Em_Que_Tenha_Sido_Optado_Pela_Rejeição_A_Solicitação_De_Diária_Deve_Possuir_Reembolso_Rejeitado_Com_Os_Motivos_Informados_Pelo_Usuário()
        {
            var solicitacao = SolicitacaoValidaParaAnalisarReembolso();
            var analise = ReembolsoRejeitadoTela();
            _motivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(MotivoRejeicao());
            _repository.Setup(_ => _.ObterPorGuid(It.IsAny<Guid>())).Returns(solicitacao);

            solicitacao = _service.Analisar(solicitacao.Id, analise, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Reembolsos.Any(r => r.SituacaoAnaliseValorID == ESituacaoDiariaReembolsoAnalise.REJEITADO && analise.MotivosRejeicao.All(motivo => r.MotivosRejeicao.Any(m => m.DiariaMotivoID == motivo.DiariaMotivoID))));
        }

        private DiariaReembolso ReembolsoDeferidoTela()
        {
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComDiariaReembolsoID(1)
                .ComSituacaoAnalise(ESituacaoDiariaReembolsoAnalise.DEFERIDO)
                .Criar();
        }
        private DiariaReembolso ReembolsoRejeitadoTela()
        {
            return DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComDiariaReembolsoID(1)
                .ComJustificativaAnalise("Justificativa")
                .ComSituacaoAnalise(ESituacaoDiariaReembolsoAnalise.REJEITADO)
                .AdicionarMotivoRejeicao(new DiariaMotivo { DiariaMotivoID = 1 })
                .Criar();
        }
        private DiariaMotivo MotivoRejeicao()
        {
            return DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(10)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComDescricao("Motivo")
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_solicitação_de_reembolso)
                .Criar();
        }
        private DiariaSolicitacao SolicitacaoValidaParaAnalisarReembolso()
        {
            var reembolso = DiariaReembolsoBuilder
                .CriarUmaNovaDiariaReembolso()
                .ComSituacao(ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE)
                .ComDiariaReembolsoID(1)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS)
                .AdicionarReembolso(reembolso)
                .Criar();

            reembolso.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}