namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class TituloProfissionalMap : EntityTypeConfiguration<TituloProfissional>
    {
        public TituloProfissionalMap()
        {
            // Primary Key
            HasKey(t => t.TituloProfissionalID);

            // Properties
            Property(t => t.Codigo).IsRequired().HasMaxLength(9);
            Property(t => t.TituloMasculino).IsRequired().HasMaxLength(156);
            Property(t => t.TituloFeminino).IsRequired().HasMaxLength(156);
            Property(t => t.Abreviacao).IsRequired().HasMaxLength(100);
            Property(t => t.ModalidadeCursoValorID).IsRequired();
            Property(t => t.NivelFormacaoID).IsRequired();
            Property(t => t.GrupoCursoValorID).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.PodeEmitirRA).IsRequired();

            // Table & Column Mappings
            ToTable("TituloProfissional");
            Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");
            Property(t => t.Codigo).HasColumnName("Codigo");
            Property(t => t.TituloMasculino).HasColumnName("TituloMasculino");
            Property(t => t.TituloFeminino).HasColumnName("TituloFeminino");
            Property(t => t.Abreviacao).HasColumnName("Abreviacao");
            Property(t => t.ModalidadeCursoValorID).HasColumnName("ModalidadeCursoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NivelFormacaoID).HasColumnName("NivelFormacaoID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.GrupoCursoValorID).HasColumnName("GrupoCursoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.PodeEmitirRA).HasColumnName("PodeEmitirRA"); 

            // Relationships
            HasRequired(t => t.ModalidadeCurso).WithMany().HasForeignKey(t => t.ModalidadeCursoValorID);
        }
    }
}
