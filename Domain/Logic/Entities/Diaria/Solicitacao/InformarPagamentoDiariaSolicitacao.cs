namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Diaria;
    using System;
    using static System.DateTime;

    public partial class DiariaSolicitacao
    {
        public bool PodeInformarPagamento()
        {
            return SituacaoValorID == ESituacaoDiariaSolicitacao.AUTORIZADA && ProcessoAdministrativo?.AreaAtualID == (int)EArea.SETOR_FINANCEIRO_E_CONTÁBIL;
        }

        public void InformarPagamento(DateTime dataPagamento, Anexo anexo, int usuarioID)
        {
            VerificaSePodeInformarPagamento();
            if (!EhValido) return;

            DataPagamento = dataPagamento;
            Anexo = anexo;
            EstadoValidoInformarPagamento();
            if (!EhValido) return;

            var anexoSolicitacao = new DiariaSolicitacaoAnexo(ETipoAnexoSolicitacaoDiaria.Pagamento, Anexo.SumarioAnexo, ESituacaoDiariaSolicitacaoSumarioAnexo.ATIVO, usuarioID);
            AdicionarAnexo(anexoSolicitacao);
            if (!EhValido) return;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
        }

        private void VerificaSePodeInformarPagamento()
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AUTORIZADA);
            if (!EhValido) return;

            ProcessoAdministrativo.VerificaSeEstaNaArea(EArea.SETOR_FINANCEIRO_E_CONTÁBIL);
            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void EstadoValidoInformarPagamento()
        {
            if (!DataPagamento.HasValue | DataPagamento == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de pagamento!");

            if (Anexo == null || Anexo.Arquivo.Length == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o anexo!");
            else if (Anexo.SumarioAnexo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o sumário anexo!");
        }
    }
}