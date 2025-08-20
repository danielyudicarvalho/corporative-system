using Domain.Logic.Entities.Ouvidoria;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.Ouvidoria
{
    public class ManifestoMap : EntityTypeConfiguration<Manifesto>
    {
        public ManifestoMap()
        {
            // Primary Key
            HasKey(t => t.ManifestoID);
            Property(t => t.Sigiloso).IsRequired();
            Property(t => t.Anonimo).IsRequired();
            Property(t => t.OrigemManifestoValorID).IsRequired();
            Property(t => t.ProtocoloIDManifesto).IsRequired();
            Property(t => t.ServicoIDAssunto).IsRequired();
            Property(t => t.DescricaoManifesto).IsRequired();
            Property(t => t.DataPrevisaoResposta).IsRequired();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("Manifesto");

            Property(t => t.ManifestoID).HasColumnName("ManifestoID");
            Property(t => t.Sigiloso).HasColumnName("Sigiloso");
            Property(t => t.Anonimo).HasColumnName("Anonimo");
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.NomeManifestante).HasColumnName("NomeManifestante");
            Property(t => t.CpfCnpj).HasColumnName("CpfCnpj");
            Property(t => t.Email).HasColumnName("Email");
            Property(t => t.OrigemManifestoValorID).HasColumnName("OrigemManifestoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NumeroProtocoloInformado).HasColumnName("NumeroProtocoloInformado");
            Property(t => t.ProtocoloIDManifesto).HasColumnName("ProtocoloIDManifesto");
            Property(t => t.ServicoIDAssunto).HasColumnName("ServicoIDAssunto").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ManifestoTipoID).HasColumnName("ManifestoTipoID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DescricaoManifesto).HasColumnName("DescricaoManifesto");
            Property(t => t.DataPrevisaoResposta).HasColumnName("DataPrevisaoResposta");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.SolicitacaoAtendida).HasColumnName("SolicitacaoAtendida");
            Property(t => t.RespostaOuvidoria).HasColumnName("RespostaOuvidoria");

            HasRequired(x => x.ProtocoloManifesto).WithMany().HasForeignKey(x => x.ProtocoloIDManifesto);
            HasRequired(x => x.ServicoAssunto).WithMany().HasForeignKey(x => x.ServicoIDAssunto);

            HasOptional(x => x.ManifestoTipo).WithMany().HasForeignKey(x => x.ManifestoTipoID);
            HasOptional(x => x.Pessoa).WithMany().HasForeignKey(x => x.PessoaID);
            HasOptional(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            HasMany(t => t.TelefonesManifestante).WithMany().Map(m =>
            {
                m.ToTable("ManifestoTelefoneManifestante");
                m.MapLeftKey("ManifestoID");
                m.MapRightKey("TelefoneID");
            });

            Ignore(x => x.Anexos);
        }
    }
}