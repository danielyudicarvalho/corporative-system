namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using System.Linq;
    using Autenticacao;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    partial class DiariaSolicitacao
    {
        private void VerificaSePodeConfirmarOuRefazerPrestacaoDeContas(Usuario usuario)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_CONFIRMAÇÃO);

            if (usuario == null)
                AdicionarQuebraDeRegra("Usuário não informado!");

            if (!EhValido) return;

            usuario.PessoaFisica.VerificaSePossuiCargoAtivo(ObterCargoDoPrimeiroAprovador());

            if (usuario.PessoaFisica.EhValido) return;

            AdicionarQuebrasDeRegra(usuario.PessoaFisica.ObterMensagens());
        }

        internal void ConfirmarPrestacaoDeContas(Usuario usuarioConfirmacao, string observacao)
        {

            VerificaSePodeConfirmarOuRefazerPrestacaoDeContas(usuarioConfirmacao);

            if (!EhValido) return;

            PrestacaoContaValida.InformarUsuarioEObservacaoConferencia(usuarioConfirmacao.UsuarioID, observacao);
            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioConfirmacao.UsuarioID);
        }

        internal void RefazerPrestacaoDeContaContas(Usuario usuarioConfirmacao, string justificativa)
        {

            VerificaSePodeConfirmarOuRefazerPrestacaoDeContas(usuarioConfirmacao);

            if (!EhValido) return;

            PrestacaoContaValida.InformarUsuarioEObservacaoConferencia(usuarioConfirmacao.UsuarioID, justificativa);
            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioConfirmacao.UsuarioID);

            ValidarRefazerPrestacaoConta();
        }

        private void ValidarRefazerPrestacaoConta()
        {
            if (string.IsNullOrEmpty(PrestacaoContaValida.ObservacaoConferencia))
                AdicionarQuebraDeRegra("Informe a justificativa para refazer a prestãção de contas!");

            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA);
        }

        private int ObterCargoDoPrimeiroAprovador()
        {
            return Aprovacoes.FirstOrDefault(x => x.SituacaoDecisaoValorID == ESituacaoDiariaSolicitacaoAprovacao.DEFERIDA)?.Aprovador?.CargoID ?? 0;
        }
    }
}
