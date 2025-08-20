using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Galera.Financeiro;

namespace Mapping.Logic.Modules.SistemaLegado.Financeiro
{
    public class AnuidadeEmpresaGaleraMap : EntityTypeConfiguration<AnuidadeEmpresaGaleraPoco>
    {
        public AnuidadeEmpresaGaleraMap()
        {
            // Primary Key
            HasKey(t => t.Sequencial);

            //// Table & Column Mappings
            ToTable("ddono024");
            Property(t => t.Sequencial).HasColumnName("sequencial");
            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.ExercicioAnuidade).HasColumnName("anpg");
            Property(t => t.DataPagamento).HasColumnName("dtpg");
            Property(t => t.NumeroRecibo).HasColumnName("nrec");
            Property(t => t.ValorPago).HasColumnName("valr");
            Property(t => t.TipoSituacao).HasColumnName("tposit");
            Property(t => t.Observacao).HasColumnName("obs");
            Property(t => t.NumeroRegistroEmpresa).HasColumnName("regemp");

            HasRequired(t => t.Empresa).WithMany(t => t.Anuidades).HasForeignKey(t => t.Codigo);
        }
    }
}
