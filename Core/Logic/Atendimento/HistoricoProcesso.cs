namespace Core.Logic.Atendimento
{
    using Administracao;
    using Autenticacao;
    using ConstantTypes;
    using System;

    public class HistoricoProcesso
    {
        public int HistoricoProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int? AreaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual Area Camara { get; set; }
    }
}
