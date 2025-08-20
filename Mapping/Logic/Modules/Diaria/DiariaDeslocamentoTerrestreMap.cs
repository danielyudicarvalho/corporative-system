namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.DeslocamentoTerrestre;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaDeslocamentoTerrestreMap : EntityTypeConfiguration<DiariaDeslocamentoTerrestre>
    {
        public DiariaDeslocamentoTerrestreMap()
        {
            HasKey(t => t.DiariaDeslocamentoTerrestreID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaDeslocamentoTerrestre", "dbo");

            HasRequired(t => t.MunicipioDestino).WithMany(t => t.DiariasDeslocamentoTerrestreDestino).HasForeignKey(t => t.MunicipioDestinoID);
            HasRequired(t => t.MunicipioOrigem).WithMany(t => t.DiariasDeslocamentoTerrestreOrigem).HasForeignKey(t => t.MunicipioOrigemID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}