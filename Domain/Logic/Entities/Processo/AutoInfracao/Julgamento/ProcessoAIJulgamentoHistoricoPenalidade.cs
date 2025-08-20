namespace Domain.Logic.Entities.Processo.AutoInfracao.Julgamento
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes.Processo.AutoInfracao;
    using System;
    using static System.DateTime;

    public class ProcessoAIJulgamentoHistoricoPenalidade : BaseEntity
    {
        public ProcessoAIJulgamentoHistoricoPenalidade() { }

        public ProcessoAIJulgamentoHistoricoPenalidade(ESituacaoPenalidade situacaoPenalidadeValorID, ProcessoMotivo motivo, int usuarioID)
        {
            SituacaoPenalidadeValorID = situacaoPenalidadeValorID;
            Motivo = motivo;
            ProcessoMotivoID = motivo?.ProcessoMotivoID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int ProcessoAIJulgamentoHistoricoPenalidadeID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public ESituacaoPenalidade SituacaoPenalidadeValorID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual ProcessoAIJulgamento Julgamento { get; set; }
        public virtual ProcessoMotivo Motivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (SituacaoPenalidadeValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação da penalidade!");
            else if (SituacaoPenalidadeValorID == ESituacaoPenalidade.Nulidade)
            {
                if (Motivo == null)
                    AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
                else
                {
                    Motivo.VerificaSeEstaAtivoESituacaoRelatoJulgamentoEhValida(ESituacaoPenalidadeComSituacaoRelato.NULIDADE);
                    if (!Motivo.EhValido) AdicionarQuebrasDeRegra(Motivo.ObterMensagens());
                }
            }

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }
    }
}