namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ArtContratanteGaleraMap : EntityTypeConfiguration<ArtContratanteGaleraPoco>
    {
        public ArtContratanteGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.Codigo);

            //// Table & Column Mappings
            this.ToTable("artw_mmcont");
            this.Property(t => t.Codigo).HasColumnName("codigo");
            this.Property(t => t.CodigoArt).HasColumnName("codart");
            this.Property(t => t.Contratante).HasColumnName("contratante");
            this.Property(t => t.CpfCnpj).HasColumnName("cpfcnpj");
            this.Property(t => t.Endereco).HasColumnName("endereco");
            this.Property(t => t.Bairro).HasColumnName("bairro");
            this.Property(t => t.Cep).HasColumnName("cep");
            this.Property(t => t.Endereco).HasColumnName("endereco");
            this.Property(t => t.CodigoCiddade).HasColumnName("codcidade");
            this.Property(t => t.ValorServico).HasColumnName("valor_servico");
            this.Property(t => t.TaxaIndividual).HasColumnName("taxa_individual");

            //Relationships
            this.HasRequired(t => t.Art).WithMany(t => t.Contratantes).HasForeignKey(t => t.CodigoArt);
        }
    }
}
