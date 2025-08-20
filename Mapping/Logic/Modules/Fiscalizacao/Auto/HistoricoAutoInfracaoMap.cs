using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Fiscalizacao.Auto;

namespace Mapping.Logic.Modules.Fiscalizacao.Auto
{
    public class HistoricoAutoInfracaoMap :  EntityTypeConfiguration<HistoricoAutoInfracao>
    {
        public HistoricoAutoInfracaoMap()
        {
            // Primary Key
            HasKey(t => t.HistoricoAutoInfracaoID);

            // Table & Column Mappings
            ToTable("HistoricoAutoInfracao");

            Property(t => t.HistoricoAutoInfracaoID).HasColumnName("HistoricoAutoInfracaoID");
            Property(t => t.DataHistorico).HasColumnName("DataHistorico");
            Property(t => t.AutoInfracaoID).HasColumnName("AutoInfracaoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.EnderecoAutuadoFiscalizacaoID).HasColumnName("EnderecoAutuadoFiscalizacaoID");
            Property(t => t.AcaoHistoricoValorID).HasColumnName("AcaoHistoricoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioHistoricoID).HasColumnName("UsuarioHistoricoID");
            Property(t => t.AreaModalidadeID).HasColumnName("AreaModalidadeID");

            HasRequired(x => x.AutoInfracao).WithMany(x => x.Historicos).HasForeignKey(x => x.AutoInfracaoID);

            HasOptional(x => x.AutoInfracaoSubstituido).WithMany().HasForeignKey(x => x.AutoSubstituidoID);
            HasOptional(x => x.AutoInfracaoSubstituto).WithMany().HasForeignKey(x => x.AutoSubstitutoID);

            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioHistoricoID);

            HasOptional(x => x.EnderecoAutuado).WithMany().HasForeignKey(x => x.EnderecoAutuadoFiscalizacaoID);
            HasOptional(x => x.AreaModalidade).WithMany().HasForeignKey(x => x.AreaModalidadeID);

        }
    }
}
