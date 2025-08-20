namespace Mapping.Logic.Modules.Cadastro.Estrutura
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    public class EstruturaBasicaMap : EntityTypeConfiguration<EstruturaBasica>
    {
        public EstruturaBasicaMap()
        {
            HasKey(x => x.EstruturaBasicaID);

            ToTable("EstruturaBasica","dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Area).WithMany(x => x.EstruturasBasicas).HasForeignKey(x => x.AreaID);
            HasRequired(x => x.Calendario).WithMany(x=>x.EstruturasBasicasBasicas).HasForeignKey(x => x.CalendarioID);

            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

        }
    }
}
