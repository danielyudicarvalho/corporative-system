namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaSolicitacaoRoteiroMap : EntityTypeConfiguration<DiariaSolicitacaoRoteiro>
    {
        public DiariaSolicitacaoRoteiroMap()
        {
            HasKey(t => t.DiariaSolicitacaoRoteiroID);

            Property(t => t.Justificativa).IsOptional().HasMaxLength(500);
            Property(t => t.MeioTransporteValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaSolicitacaoRoteiro", "dbo");

            HasRequired(t => t.Solicitacao).WithMany(t => t.Roteiros).HasForeignKey(t => t.DiariaSolicitacaoID);
            HasRequired(t => t.MunicipioOrigem).WithMany().HasForeignKey(t => t.MunicipioOrigemID);
            HasRequired(t => t.MunicipioDestino).WithMany().HasForeignKey(t => t.MunicipioDestinoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.DeslocamentoTerrestre).WithMany().HasForeignKey(t => t.DiariaDeslocamentoTerrestreID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}