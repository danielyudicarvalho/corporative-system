using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
using System.Data.Entity.ModelConfiguration;

namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    public class ArtProcessoPessoaJuridicaMap : EntityTypeConfiguration<ArtProcessoPessoaJuridica>
    {
        public ArtProcessoPessoaJuridicaMap()
        {
            HasKey(x => x.ArtProcessoPessoaJuridicaID);

            ToTable("ArtProcessoPessoaJuridica", "dbo");

            // Relationships
            HasRequired(t => t.ProcessoPessoaJuridica).WithMany(t => t.Arts).HasForeignKey(d => d.ProcessoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(x => x.Art).WithMany(x => x.ArtsProcessoPessoaJuridica).HasForeignKey(x => x.ArtID);
            HasOptional(x => x.SolicitacaoItemArt).WithMany().HasForeignKey(x => x.SolicitacaoItemArtID);
            HasOptional(x => x.ArtProcessoPessoaJuridicaAnterior).WithMany().HasForeignKey(x => x.ArtProcessoPessoaJuridicaAnteriorID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(t => t.ArtSistemaLegado);
        }
    }
}
