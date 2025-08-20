namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;    
    using Domain.Logic.Entities.Postagem;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class HistoricoAutoInfracao : BaseEntity
    {
        public HistoricoAutoInfracao()
        {
        }

        public HistoricoAutoInfracao(EAcaoAutoInfracao acaoAutoInfracaoID, int usuarioID)
        {
            DataHistorico = Now;
            AcaoHistoricoValorID = acaoAutoInfracaoID;
            UsuarioHistoricoID = usuarioID;
        }

        public int HistoricoAutoInfracaoID { get; set; }
        public DateTime DataHistorico { get; set; }
        public int AutoInfracaoID { get; set; }
        public ESituacaoAutoInfracao? SituacaoValorID { get; set; }
        public int? EnderecoAutuadoFiscalizacaoID { get; set; }
        public EAcaoAutoInfracao AcaoHistoricoValorID { get; set; }
        public int UsuarioHistoricoID { get; set; }
        public int? AreaModalidadeID { get; set; }
        public int? AutoSubstitutoID { get; set; }
        public int? AutoSubstituidoID { get; set; }
        public int? DefesaAutoInfracaoID { get; set; }

        public int? PublicacaoDiarioOficialID { get; set; }        
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }

        public virtual PublicacaoDiarioOficial PublicacaoDiarioOficial { get; set; }
        public virtual AutoInfracao AutoInfracao { get; set; }
        public virtual AutoInfracao AutoInfracaoSubstituto { get; set; }
        public virtual AutoInfracao AutoInfracaoSubstituido { get; set; }
        public virtual DefesaAutoInfracao DefesaAutoInfracao { get; set; }
        public virtual EnderecoFiscalizacao EnderecoAutuado { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Area AreaModalidade { get; set; }
        public bool AcaoPodeSerDetalhada => new[] { EAcaoAutoInfracao.ARQUIVADO, EAcaoAutoInfracao.BOLETO_GERADO }.Contains(AcaoHistoricoValorID);

        internal static HistoricoAutoInfracao MontarHistoricosApresentarDefesa(AutoInfracao autoInfracao, DefesaAutoInfracao defesaAutoInfracao)
        {
            var historicoDefesa = CriarHistorico(defesaAutoInfracao.DefesaRecurso.UsuarioCadastroID.Value, Now, EAcaoAutoInfracao.DEFESA_APRESENTADA, autoInfracao.SituacaoValorID);
            historicoDefesa.DefesaAutoInfracao = defesaAutoInfracao;
            return historicoDefesa;
        }
        internal static HistoricoAutoInfracao CriarHistorico(int usuarioID, DateTime dataHistorico, EAcaoAutoInfracao acaoAutoInfracao, ESituacaoAutoInfracao? situacaoAutoInfracao = null)
        {
            return new HistoricoAutoInfracao
            {
                DataHistorico = dataHistorico,
                AcaoHistoricoValorID = acaoAutoInfracao,
                SituacaoValorID = situacaoAutoInfracao,
                UsuarioHistoricoID = usuarioID
            };
        }

        public override bool EstadoValido()
        {
            if (UsuarioHistoricoID == 0)
            {
                AdicionarQuebraDeRegra("Usuário da ação do histórico não informado!");
                return false;
            }

            if (DataHistorico == MinValue)
            {
                AdicionarQuebraDeRegra("Data da ação do histórico não informada!");
                return false;
            }

            switch (AcaoHistoricoValorID)
            {
                case EAcaoAutoInfracao.PROCESSO_GERADO:
                    ValidarHistoricoProcessoGerado();
                    break;

                case EAcaoAutoInfracao.ATUALIZAÇÃO_DA_SITUAÇÃO_DA_POSTAGEM:
                    ValidarHistoricoAtualizaSituacaoDaPostagem();
                    break;
                default:
                    AdicionarQuebraDeRegra("Ação do histórico não informada!");
                    break;
            }

            return EhValido;
        }

        public void CriarHistorico()
        {
            switch (AcaoHistoricoValorID)
            {
                case EAcaoAutoInfracao.PROCESSO_GERADO:
                    CriarHistoricoProcessoGerado();
                    break;
                case EAcaoAutoInfracao.ATUALIZAÇÃO_DA_SITUAÇÃO_DA_POSTAGEM:
                    CriarHistoricoAtualizaSituacaoDaPostagem();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoHistoricoValorID), AcaoHistoricoValorID, null);
            }
        }

        private void CriarHistoricoProcessoGerado()
        {
            SituacaoValorID = AutoInfracao.SituacaoValorID;
        }

        private void CriarHistoricoAtualizaSituacaoDaPostagem() 
        {
            PublicacaoDiarioOficialID = AutoInfracao.PublicacaoDiarioOficialID;
            SituacaoPostagemValorID = AutoInfracao.SituacaoPostagemValorID;
        }

        private void ValidarHistoricoProcessoGerado()
        {
            if (SituacaoValorID == 0 || SituacaoValorID != ESituacaoAutoInfracao.PROCESSO_GERADO)
                AdicionarQuebraDeRegra("Situação informada incorretamente!");
        }

        private void ValidarHistoricoAtualizaSituacaoDaPostagem()
        {
            if (SituacaoPostagemValorID == null || SituacaoPostagemValorID <= 0)             
                AdicionarQuebraDeRegra("Situação da postagem informada incorretamente!");

            if(PublicacaoDiarioOficialID.HasValue && SituacaoPostagemValorID != ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL)
                AdicionarQuebraDeRegra($"Situação da postagem deve ser {ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL.Descricao()}!");


        }
    }
}
