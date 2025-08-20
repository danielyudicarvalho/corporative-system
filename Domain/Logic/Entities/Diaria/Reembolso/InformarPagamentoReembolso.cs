namespace Domain.Logic.Entities.Diaria.Reembolso
{
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Diaria;
    using static System.DateTime;

    public partial class DiariaReembolso
    {
        public bool PodeInformarPagamento()
        {
            return SituacaoValorID == ESituacaoDiariaReembolso.AUTORIZADO && Solicitacao?.ProcessoAdministrativo?.AreaAtualID == (int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL;
        }

        public void InformarPagamento(Anexo anexo, int usuarioID)
        {
            VerificaSePodeInformarPagamento();
            if (!EhValido) return;

            AnexoPag = anexo;
            EstadoValidoInformarPagamento();
            if (!EhValido) return;

            UsuarioInformouPagamentoID = usuarioID;
            DataInformouPagamento = Now;
            SumarioAnexoPagamentoID = anexo.SumarioAnexo?.SumarioAnexoID ?? 0;
            AnexoPagamento = anexo.SumarioAnexo;

            AtualizarSituacaoGerandoHistorico(EAcaoDiariaReembolso.Pagamento_de_Reembolso_Realizado, ESituacaoDiariaReembolso.FINALIZADO, usuarioID);
            if (!EhValido) return;

            AtualizarDataAtualizacaoUsuarioAtualizacaoID(usuarioID);
        }

        private void VerificaSePodeInformarPagamento()
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaReembolso.AUTORIZADO);
            if (!EhValido) return;

            Solicitacao.ProcessoAdministrativo.VerificaSeEstaNaArea(EArea.SETOR_FINANCEIRO_E_CONTÁBIL);
            if (Solicitacao.ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(Solicitacao.ProcessoAdministrativo.ObterMensagens());
        }
        private void EstadoValidoInformarPagamento()
        {
            if (AnexoPag == null || AnexoPag.Arquivo.Length == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o anexo!");
            else if (AnexoPag.SumarioAnexo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o sumário anexo!");
        }
    }
}