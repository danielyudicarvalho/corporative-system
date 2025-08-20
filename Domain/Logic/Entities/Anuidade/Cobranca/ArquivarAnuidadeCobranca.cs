namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;

    public partial class AnuidadeCobranca
    {
        internal void EstadoValidoArquivar()
        {
            if (string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a Justificativa!");

            if (!ProcessoMotivoID.HasValue || ProcessoMotivoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Motivo!");
        }

        internal void VerificaSePodeArquivar(UsuarioLogado usuarioLogado)
        {
            if (!PodeSerArquivada)
                AdicionarQuebraDeRegra($"Não é possível arquivar cobrança com a situação {SituacaoValorID.Descricao()}!");

            if (ExisteAnuidadeValidaParaExercicio() && !QuitouAlgumaAnuidadeEmCobranca())
                AdicionarQuebraDeRegra("Não é possível arquivar cobrança com todas as anuidades em aberto!");

            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            ProcessoAdministrativo.VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (ProcessoAdministrativo.EhValido) return;

            EhValido = false;
            AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
        }

        internal void Arquivar(int processoMotivoID, string justificativa, int usuarioID)
        {
            if (!PodeSerArquivada) return;

            SituacaoValorID = ESituacaoAnuidadeCobranca.ARQUIVADA;
            ProcessoMotivoID = processoMotivoID;
            Justificativa = justificativa;
            AtualizarUsuarioEDataDeAtualizacao(usuarioID);
            CriarHistorico(usuarioID);
        }
    }
}