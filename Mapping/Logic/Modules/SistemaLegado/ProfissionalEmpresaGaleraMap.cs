namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalEmpresaGaleraMap : EntityTypeConfiguration<ProfissionalEmpresaGaleraPoco>
    {
        public ProfissionalEmpresaGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.Sequencial);

            //// Table & Column Mappings
            this.ToTable("ddono015");
            this.Property(t => t.Sequencial).HasColumnName("sequencial");
            this.Property(t => t.EmpresaID).HasColumnName("codigo");
            this.Property(t => t.RtQt).HasColumnName("rtqt");
            this.Property(t => t.DatAd).HasColumnName("dtad");
            this.Property(t => t.ProfissionalID).HasColumnName("sqpr");
            this.Property(t => t.JtRa).HasColumnName("jtra");
            this.Property(t => t.Registro).HasColumnName("regi");
            this.Property(t => t.Remu).HasColumnName("remu");
            this.Property(t => t.CtRa).HasColumnName("ctra");
            this.Property(t => t.SeRi).HasColumnName("seri");
            this.Property(t => t.Inss).HasColumnName("inss");
            this.Property(t => t.Iss).HasColumnName("iss");
            this.Property(t => t.AtaCo).HasColumnName("dtco");
            this.Property(t => t.DataBa).HasColumnName("dtba");
            this.Property(t => t.DataCadastro).HasColumnName("data_cad");
            this.Property(t => t.NumeroRegistroProfissional).HasColumnName("ncar");
            this.Property(t => t.NumeroRegistroEmpresa).HasColumnName("ncaremp");
            this.Property(t => t.ArtCargo).HasColumnName("art_cargo");
            this.Property(t => t.ExecepVence).HasColumnName("execep_vence");
        }
    }
}
