namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using Architecture;
    using Art;
    using Atendimento;
    using Cadastro;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using ConstantTypes;
    using System;

    public class VotacaoProcesso : BaseEntity
    {
        public VotacaoProcesso() { }

        public VotacaoProcesso(AreaResponsavelProcesso area, ArtProcessoPessoaFisica art)
        {
            AreaResponsavelProcesso = area;
            AreaResponsavelProcessoID = area.AreaResponsavelProcessoID;
            ArtID = art.ArtID;
            NumeroArt = art.NumeroArt;
        }

        public VotacaoProcesso(AreaResponsavelProcesso area)
        {
            AreaResponsavelProcesso = area;
            AreaResponsavelProcessoID = area.AreaResponsavelProcessoID;
            TituloProfissionalID = area.TituloProfissionalID;
        }

        public VotacaoProcesso(AreaResponsavelProcesso area, ProcessoPFExclusaoResponsabilidade processoPFExclusaoResponsabilidade)
        {
            AreaResponsavelProcesso = area;
            AreaResponsavelProcessoID = area.AreaResponsavelProcessoID;
            EmpresaSistemaID = processoPFExclusaoResponsabilidade.EmpresaSistemaID;
            NumeroArt = processoPFExclusaoResponsabilidade.NumeroArt;
            TituloProfissionalID = processoPFExclusaoResponsabilidade.TituloProfissionalID;
        }

        public VotacaoProcesso(AreaResponsavelProcesso area, ResponsavelTecnicoProcessoPessoaJuridica responsavelTecnicoProcessoPessoaJuridica)
        {
            AreaResponsavelProcesso = area;
            AreaResponsavelProcessoID = area.AreaResponsavelProcessoID;
            ProfissionalID = responsavelTecnicoProcessoPessoaJuridica.ProfissionalSistemaID;
            TituloProfissionalID = responsavelTecnicoProcessoPessoaJuridica.TituloProfissionalID;
        }

        public VotacaoProcesso(AreaResponsavelProcesso area, int empresaSistemaID)
        {
            AreaResponsavelProcesso = area;
            AreaResponsavelProcessoID = area.AreaResponsavelProcessoID;
            EmpresaSistemaID = empresaSistemaID;
        }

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
        public bool ExecutouBaixaLegado { get; set; }
        public virtual Processo Processo { get; set; }
        public virtual AreaResponsavelProcesso AreaResponsavelProcesso { get; set; }
        public virtual TituloProfissional TituloProfissional { get; set; }
        public virtual Art Art { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual EmpresaSistema EmpresaSistema { get; set; }

        public bool AprovacaoFoiFeitaEmJaneiro()
        {
            return (ExecutouRotina ?? false) && DataExecucao.HasValue && DataExecucao.Value.Month == (int)EMes.JANEIRO;
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
