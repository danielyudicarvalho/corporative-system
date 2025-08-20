namespace Mapping.Logic.Modules.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System.Data.Entity.ModelConfiguration;

    public class CertidaoAcervoTecnicoContratanteAtividadeMap : EntityTypeConfiguration<CertidaoAcervoTecnicoContratanteAtividade>
    {
        public CertidaoAcervoTecnicoContratanteAtividadeMap()
        {
            HasKey(t => t.CertidaoAcervoTecnicoContratanteAtividadeID);

            Property(t => t.DescricaoAtividadeArt).IsRequired().HasMaxLength(200);
            Property(t => t.DescricaoGrupoArt).IsOptional().HasMaxLength(256);
            Property(t => t.DescricaoGrupoArtPai).IsOptional().HasMaxLength(256);
            Property(t => t.DescricaoTipoObraServicoArt).IsOptional().HasMaxLength(500);
            Property(t => t.DescricaoTipoObraServicoArtComplementar).IsOptional().HasMaxLength(500);
            Property(t => t.DescricaoUnidadeAtividadeArt).IsRequired().HasMaxLength(200);
            Property(t => t.DescricaoNivelAtividadeArt).HasMaxLength(200);

            ToTable("CertidaoAcervoTecnicoContratanteAtividade", "dbo");

            HasRequired(t => t.CertidaoAcervoTecnicoContratante).WithMany(t => t.Atividades).HasForeignKey(x => x.CertidaoAcervoTecnicoContratanteID);

            Ignore(t => t.AtividadeTecnica);
        }
    }
}