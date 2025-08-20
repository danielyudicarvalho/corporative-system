namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro;
    public class CartorioMap : EntityTypeConfiguration<Cartorio>
    {
        public CartorioMap()
        {
           

            ToTable("Cartorio", "dbo");

            HasKey(x => x.CartorioID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.Nome).HasMaxLength(200).IsRequired();

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
