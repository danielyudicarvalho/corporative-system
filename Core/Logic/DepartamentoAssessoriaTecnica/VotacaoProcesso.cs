namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using System;
    using Atendimento;
    using Cadastro;
    using Art;

    public class VotacaoProcesso
    {
        public int VotacaoProcessoID { get; set; }
        public int ProcessoID { get; set; }
        public int AreaResponsavelProcessoID { get; set; }
        public int? TituloProfissionalID { get; set; }
        public int? ArtID { get; set; }
        public string NumeroArt { get; set; }
        public int? ProfissionalID { get; set; }
        public int? EmpresaSistemaID { get; set; }
        public bool? DeferiuAdReferendum { get; set; }
        public DateTime? DataAdReferendum { get; set; }
        public bool? DeferiuCamara { get; set; }
        public DateTime? DataCamara { get; set; }
        public bool? DeferiuPlenario { get; set; }
        public DateTime? DataPlenario { get; set; }
        public bool? ExecutouRotina { get; set; }
        public DateTime? DataExecucao { get; set; }

        public virtual Processo Processo { get; set; }
        public virtual AreaResponsavelProcesso AreaResponsavelProcesso { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Art Art { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }
    }
}
