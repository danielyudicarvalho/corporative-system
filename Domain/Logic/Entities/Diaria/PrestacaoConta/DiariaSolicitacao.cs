namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using PrestacaoConta;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public bool PodePrestarContas()
        {
            return SituacoesPermitidasPrestarContas().Contains(SituacaoValorID);
        }

        internal void NovaPrestacaoDeContas(DiariaPrestacaoConta prestacaoConta, int usuarioID)
        {
            VerificaSePodeInformarPrestacaoDeContas();
            if (!EhValido) return;

            if (!prestacaoConta.EstadoValido())
            {
                AdicionarQuebrasDeRegra(prestacaoConta.ObterMensagens());
                return;
            }

            PrestacoesDeConta.Add(prestacaoConta);
            PrestacaoContaValida = prestacaoConta;
            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_CONFIRMAÇÃO, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);

        }

        internal void VerificaSePodeInformarPrestacaoDeContas()
        {
            VerificaSeEstaComSituacao(SituacoesPermitidasPrestarContas());
        }

        private ESituacaoDiariaSolicitacao[] SituacoesPermitidasPrestarContas()
        {
            return new[]
            {
                ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA,
                ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES
            };
        }
    }
}