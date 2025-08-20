namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaDevolucaoValorItemMap : EntityTypeConfiguration<DiariaDevolucaoValorItem>
    {
        public DiariaDevolucaoValorItemMap()
        {
            HasKey(x => x.DiariaDevolucaoValorItemID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaDevolucaoValorItem", "dbo");

            HasRequired(x => x.DevolucaoValor).WithMany(t => t.Itens).HasForeignKey(x => x.DiariaDevolucaoValorID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.SumarioAnexo).WithMany().HasForeignKey(x => x.SumarioAnexoID);
            HasOptional(x => x.MotivoRejeicao).WithMany().HasForeignKey(x => x.DiariaMotivoRejeicaoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(t => t.ComprovantePagamento);
        }
    }
}