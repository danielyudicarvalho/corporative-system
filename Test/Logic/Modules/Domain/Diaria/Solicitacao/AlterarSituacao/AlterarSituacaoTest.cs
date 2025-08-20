namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Diaria.Solicitacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Alterar_Situação_Em_Que_O_Processo_Administrativo_Da_Solicitação_De_Diária_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            solicitacao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            solicitacao.AlterarSituacao(AlterarSituacaoReanaliseTela(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Alterar_Situação_Realizada_Os_Campos_De_Atualização_Da_Solicitação_De_Diária_Devem_Estar_Preenchidos_E_Validos()
        {
            var solicitacao = SolicitacaoValidaParaAlterarSituacao();
            var solicitacaoTela = AlterarSituacaoReanaliseTela();

            solicitacao.AlterarSituacao(solicitacaoTela, _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DataAtualizacao.HasValue);
            Assert.True(solicitacao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, solicitacao.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioAtualizacaoID);
        }

        private DiariaSolicitacao SolicitacaoValidaParaAlterarSituacao()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDiariaSolicitacao.DEVOLUÇÃO_DE_VALORES)
                .Criar();
        }
    }
}