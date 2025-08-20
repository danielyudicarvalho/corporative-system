using System.ComponentModel.DataAnnotations.Schema;
using Domain.Logic.Entities.Atendimento;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Atendimento
{
    public class SolicitacaoSituacaoMap : EntityTypeConfiguration<SolicitacaoSituacao>
    {
        public SolicitacaoSituacaoMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoSituacaoID);

            // Properties

            // Table & Column Mappings
            ToTable("SolicitacaoSituacao");

            Property(t => t.SolicitacaoID).HasColumnName("SolicitacaoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID")
               .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioID).HasColumnName("UsuarioID");

            Property(t => t.TipoEntregaDocumentoValorID).HasColumnName("TipoEntregaDocumentoValorID")
              .HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            // Relationships
            HasRequired(t => t.Solicitacao)
                .WithMany(t => t.Situacoes)
                .HasForeignKey(d => d.SolicitacaoID);

            HasRequired(t => t.Usuario)
             .WithMany()
             .HasForeignKey(d => d.UsuarioID);

            HasOptional(t => t.Municipio)
                .WithMany()
                .HasForeignKey(t => t.MunicipioID);
        }


    }
}
