namespace Mapping.Logic.Modules.Administracao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Administracao;
    public class ServicoAprovadorMap : EntityTypeConfiguration<ServicoAprovador>
    {
        public ServicoAprovadorMap()
        {
            HasKey(x => x.ServicoAprovadorID);

            ToTable("ServicoAprovador", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Servico).WithMany(x => x.Aprovadores).HasForeignKey(s => s.ServicoID);

            HasRequired(x => x.Area).WithMany().HasForeignKey(s => s.AreaID);
            HasRequired(x => x.Cargo).WithMany().HasForeignKey(s => s.CargoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(s => s.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(s => s.UsuarioAtualizacaoID);
        }
    }
}
