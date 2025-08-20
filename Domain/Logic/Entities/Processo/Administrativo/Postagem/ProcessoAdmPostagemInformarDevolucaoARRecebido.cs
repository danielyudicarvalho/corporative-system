namespace Domain.Logic.Entities.Processo.Administrativo.Postagem
{
    using System.Linq;
    using Autenticacao;
    using Cadastro.Correios;
    using Cadastro.Postagem;
    using ConstantTypes;
    public partial class ProcessoAdmPostagem
    {
        public void VerificaSePodeInformarDevolucaoARRecebido(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeReceberAROuInformarDevolucaoARRecebido(usuarioLogado);
            VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem.RECEBIDO_AR);
        }

        public void InformarDevolucaoARRecebido(ReceberAR devolucaoRecebimentoAR, MotivoDevolucaoAR motivoDevolucao, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInformarDevolucaoARRecebido(usuarioLogado);
            if (!EhValido) return;

            UltimoControlePostagem.InformarDevolucaoARRecebido(devolucaoRecebimentoAR, motivoDevolucao, usuarioLogado.UsuarioID);
            if (!UltimoControlePostagem.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(UltimoControlePostagem.ObterMensagens());
                return;
            }

            LimparDataPrevisaoTermoIniciaNoJulgamentoValidoProcessoAI(usuarioLogado.UsuarioID);
            LimparDataPrevisaoInscricaoEmDivdaAtiva();

            AtribuirSituacaoPostagem(ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA, usuarioLogado.UsuarioID);
        }

        private void LimparDataPrevisaoTermoIniciaNoJulgamentoValidoProcessoAI(int usuarioID)
        {
            if (!ProcessoAIJulgamentos.Any()) return;

            foreach (var julgamento in ProcessoAIJulgamentos.Where(x => x.EhOJulgamentoValido()))
                julgamento.LimparDataPrevisaoTermoInicial(usuarioID);
        }


        private void LimparDataPrevisaoInscricaoEmDivdaAtiva()
        {
            if (!NotificacoesInscricaoDividaAtiva.Any()) return;

            foreach (var notificacaoInscricao in NotificacoesInscricaoDividaAtiva.Where(x => x.Cobranca.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA))
                notificacaoInscricao.LimparDataDePrevisao();
        }

    }
}