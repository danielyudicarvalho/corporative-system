namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AreaRamalMap : EntityTypeConfiguration<AreaRamal>
    {
        public AreaRamalMap()
        {
            HasKey(t => t.AreaRamalID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AreaRamal", "dbo");

            HasRequired(t => t.Area).WithMany(t => t.Ramais).HasForeignKey(t => t.AreaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
        }
    }
}