namespace Mapping.Logic.Modules.Receituario.Externa
{
    using Domain.Logic.Entities.Receituario.Externa;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReceitaAgroExternaMap : EntityTypeConfiguration<ReceitaAgroExterna>
    {
        public ReceitaAgroExternaMap()
        {
            HasKey(t => t.ReceitaAgroExternaID);

            Property(t => t.CpfProfissional).IsRequired().HasMaxLength(11);
            Property(t => t.NomeProfissional).IsRequired().HasMaxLength(200);
            Property(t => t.NumeroReceita).IsRequired().HasMaxLength(20);
            Property(t => t.NomeProdutor).IsRequired().HasMaxLength(156);
            Property(t => t.CpfCnpjProdutor).IsRequired().HasMaxLength(14);
            Property(t => t.LocalizacaoPropriedadeRural).IsRequired().HasMaxLength(156);
            Property(t => t.InscricaoEstadual).IsOptional().HasMaxLength(9);
            Property(t => t.NomePropriedade).IsRequired().HasMaxLength(96);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ReceitaAgroExterna", "dbo");

            Ignore(x => x.CulturaDescricao);

            HasRequired(t => t.ProfissionalCredenciado).WithMany(t=>t.ReceitasExterna).HasForeignKey(t => t.ReceitaAgroCredenciamentoProfissionalID);
        }
    }
}