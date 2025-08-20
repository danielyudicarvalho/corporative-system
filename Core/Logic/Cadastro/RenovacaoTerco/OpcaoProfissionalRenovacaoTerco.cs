namespace Core.Logic.Cadastro.RenovacaoTerco
{
    using ConstantTypes;
    using System;

    public class OpcaoProfissionalRenovacaoTerco
    {
        public int OpcaoProfissionalRenovacaoTercoID { get; set; }
        public int CalendarioRenovacaoTercoID { get; set; }
        public int? ProfissionalTituloRenovacaoTercoID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public int? EntidadeClasseCalendarioRenovacaoTercoID { get; set; }
        public long ProtocoloID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacao SituacaoValorID { get; set; }

        public virtual CalendarioRenovacaoTerco CalendarioRenovacaoTerco { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual ProfissionalTituloRenovacaoTerco ProfissionalTituloRenovacaoTerco { get; set; }
        public virtual EntidadeClasseCalendarioRenovacaoTerco EntidadeClasseCalendarioRenovacaoTerco { get; set; }
        public virtual Protocolo Protocolo { get; set; }
    }
}
