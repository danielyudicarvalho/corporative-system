namespace Mapping.Logic.Modules.GestaoDocumento
{
    using Domain.Logic.Entities.GestaoDocumento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class GeDocHistoricoMap : EntityTypeConfiguration<GeDocHistorico>
    {
        public GeDocHistoricoMap()
        {
            HasKey(x => x.GeDocHistoricoID);

            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("GeDocHistorico", "dbo");

            HasRequired(x => x.Documento).WithMany(t => t.Historicos).HasForeignKey(x => x.GeDocID);
            HasOptional(x => x.Area).WithMany().HasForeignKey(x => x.AreaID);
            HasOptional(x => x.Servico).WithMany().HasForeignKey(x => x.ServicoID);
            HasOptional(x => x.DocumentoOriginal).WithMany().HasForeignKey(x => x.SumarioAnexoOriginalID);
            HasOptional(x => x.DocumentoVisualizacao).WithMany().HasForeignKey(x => x.SumarioAnexoVisualizacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
        }
    }
}