namespace Domain.Logic.Entities.Diaria.Cotacao
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using static System.DateTime;

    public class DiariaCotacaoHistorico : BaseEntity
    {
        public DiariaCotacaoHistorico() { }

        public DiariaCotacaoHistorico(EAcaoDiariaCotacao acao, DiariaCotacao cotacao, int usuarioID)
        {
            AcaoValorID = acao;
            SituacaoValorID = cotacao.SituacaoValorID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            CriarHistoricoPorAcao(cotacao);
        }

        public int DiariaCotacaoHistoricoID { get; set; }
        public int DiariaCotacaoID { get; set; }
        public EAcaoDiariaCotacao AcaoValorID { get; set; }
        public string Justificativa { get; set; }
        public ESituacaoDiariaCotacao? SituacaoValorID { get; set; }
        public int? DiariaMotivoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DiariaCotacao Cotacao { get; set; }
        public virtual DiariaMotivo Motivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            return EhValido;
        }

        public bool HistoricoPodeSerDetalhado()
        {
            return !string.IsNullOrWhiteSpace(Justificativa) || Motivo != null;
        }

        private void CriarHistoricoPorAcao(DiariaCotacao cotacao)
        {
            switch (AcaoValorID)
            {
                case EAcaoDiariaCotacao.Escolha_de_Passagem:
                    Justificativa = cotacao.Justificativa;
                    break;
                case EAcaoDiariaCotacao.Situação_Alterada:
                    switch (SituacaoValorID)
                    {
                        case ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO:
                        case ESituacaoDiariaCotacao.COTAÇÃO_ENCERRADA:
                        case ESituacaoDiariaCotacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA:
                            Justificativa = cotacao.Justificativa;
                            DiariaMotivoID = cotacao.DiariaMotivoID;
                            break;
                    }
                    break;
                case EAcaoDiariaCotacao.Autorização_emissão_de_passagem:
                    Justificativa = cotacao.Justificativa;
                    DiariaMotivoID = cotacao.DiariaMotivoID;
                    break;
            }
        }
    }
}