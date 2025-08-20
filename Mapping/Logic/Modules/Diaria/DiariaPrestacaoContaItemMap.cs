namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    public class DiariaPrestacaoContaItemMap : EntityTypeConfiguration<DiariaPrestacaoContaItem>
    {
        public DiariaPrestacaoContaItemMap()
        {
            HasKey(x => x.DiariaPrestacaoContaItemID);

            Property(x => x.Placa).IsOptional().HasMaxLength(7);
            Property(x => x.Modelo).IsOptional().HasMaxLength(200);
            Property(x => x.Marca).IsOptional().HasMaxLength(200);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaPrestacaoContaItem", "dbo");

            HasRequired(x => x.PrestacaoConta).WithMany(t => t.Itens).HasForeignKey(x => x.DiariaPrestacaoContaID);
            HasRequired(x => x.Roteiro).WithMany().HasForeignKey(x => x.DiariaSolicitacaoRoteiroID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            HasMany(t => t.AnexosRoteiro).WithMany().Map(m =>
            {
                m.ToTable("DiariaPrestacaoContaItemAnexoRoteiro");
                m.MapLeftKey("DiariaPrestacaoContaItemID");
                m.MapRightKey("SumarioAnexoID");
            });

            Ignore(x => x.Anexos);
        }
    }
}