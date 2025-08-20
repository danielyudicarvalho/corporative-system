namespace Mapping.Logic.Modules.Receituario
{
    using Domain.Logic.Entities.Receituario;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ReceitaAgronomicaMap : EntityTypeConfiguration<ReceitaAgronomica>
    {
        public ReceitaAgronomicaMap()
        {
            HasKey(t => t.ReceitaAgronomicaID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UfRegistroProfissionalID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.CpfProfissional).HasMaxLength(11);
            Property(t => t.NomeProfissional).HasMaxLength(200);
            Property(t => t.RnpProfissional).HasMaxLength(20);
            Property(t => t.NumeroReceita).HasMaxLength(20);
            Property(t => t.NumeroVistoProfissional).HasMaxLength(20);
            Property(t => t.NumeroReceita).HasMaxLength(14);
            Property(t => t.NumeroReceitaExterno).HasMaxLength(20);
            Property(t => t.MotivoCancelamento).HasMaxLength(1000);
            Property(t => t.CulturaDescricao).HasMaxLength(200);

            ToTable("ReceitaAgronomica", "dbo");

            HasRequired(x => x.ProfissionalSistema).WithMany(x => x.Receitas).HasForeignKey(x => x.ProfissionalID);
            HasRequired(s => s.ReceitaAgronomicaProdutor).WithRequiredPrincipal(ad => ad.ReceitaAgronomica);
            HasOptional(s => s.UsuarioAtualizacao).WithMany().HasForeignKey(s => s.UsuarioAtualizacaoID);
            HasOptional(s => s.LocalDescarte).WithMany(t => t.ReceitasAgronomicas).HasForeignKey(s => s.LocalDescarteEmbalagemID);
            HasOptional(s => s.UsuarioCancelamento).WithMany().HasForeignKey(s => s.UsuarioCancelamentoID);
            HasOptional(s => s.EnderecoCorrespondencia).WithMany().HasForeignKey(s => s.EnderecoCorrespondenciaID);
            HasMany(t => t.TitulosDoProfissional).WithMany().Map(m =>
            {
                m.ToTable("ReceitaAgronomicaTituloProfissional");
                m.MapLeftKey("ReceitaAgronomicaID");
                m.MapRightKey("ProfissionalTituloID");
            });
            HasOptional(s => s.Art).WithMany(x => x.ReceitasAgronomicas).HasForeignKey(s => s.ArtID);
        }
    }
}