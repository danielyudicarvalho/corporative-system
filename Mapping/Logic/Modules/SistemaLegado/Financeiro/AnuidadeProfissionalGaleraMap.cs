using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Galera.Financeiro;

namespace Mapping.Logic.Modules.SistemaLegado.Financeiro
{
    public class AnuidadeProfissionalGaleraMap : EntityTypeConfiguration<AnuidadeProfissionalGaleraPoco>
    {
        public AnuidadeProfissionalGaleraMap()
        {
            // Primary Key
            HasKey(t => t.Sequencial);

            //// Table & Column Mappings
            ToTable("ddono006");
            Property(t => t.Sequencial).HasColumnName("sequencial");
            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.ExercicioAnuidade).HasColumnName("anpg");
            Property(t => t.DataPagamento).HasColumnName("dtpg");
            Property(t => t.NumeroRecibo).HasColumnName("nrec");
            Property(t => t.ValorPago).HasColumnName("valr");
            Property(t => t.TipoSituacao).HasColumnName("TpoSit");
            Property(t => t.Observacao).HasColumnName("obs");
            Property(t => t.NumeroRegistroProfissional).HasColumnName("ncar");

            HasRequired(t => t.Profissional).WithMany().HasForeignKey(t => t.Codigo);
        }
    }
}
