namespace Domain.Logic.Entities.Atendimento
{
    using Administracao;
    using Autenticacao;
    using ConstantTypes;
    using Domain.Architecture;
    using System;
    using static System.DateTime;

    public class HistoricoProcesso : BaseEntity
    {
        public HistoricoProcesso() { }

        public HistoricoProcesso(ESituacaoProcessoAtendimento situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioEDataDeCadastro(usuarioID);
        }

        public HistoricoProcesso(ESituacaoProcessoAtendimento situacaoValorID, int areaID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AreaID = areaID;
            InformarUsuarioEDataDeCadastro(usuarioID);
        }

        public int HistoricoProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public ESituacaoProcessoAtendimento SituacaoValorID { get; set; }
        public int? AreaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual Area Camara { get; set; }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            return EhValido;
        }

        public string ObterParaEnviarEmailOuNotificacao()
        {
            switch (SituacaoValorID)
            {
                case ESituacaoProcessoAtendimento.DISTRIBUÍDO:
                    return "Foi distribuído";
                case ESituacaoProcessoAtendimento.FINALIZADO:
                    return "Foi finalizado";
                case ESituacaoProcessoAtendimento.CANCELADO:
                    return "Foi cancelado";
                case ESituacaoProcessoAtendimento.ARQUIVADO:
                    return "Foi arquivado";
                default:
                    throw new ArgumentOutOfRangeException(nameof(SituacaoValorID), SituacaoValorID, null);
            }
        }

        private void InformarUsuarioEDataDeCadastro(int usuarioID) 
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}