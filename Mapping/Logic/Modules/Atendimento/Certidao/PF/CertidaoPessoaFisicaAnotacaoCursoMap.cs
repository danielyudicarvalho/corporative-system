namespace Mapping.Logic.Modules.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System.Data.Entity.ModelConfiguration;

    public class CertidaoPessoaFisicaAnotacaoCursoMap : EntityTypeConfiguration<CertidaoPessoaFisicaAnotacaoCurso>
    {
        public CertidaoPessoaFisicaAnotacaoCursoMap()
        {
            HasKey(t => t.CertidaoPessoaFisicaAnotacaoCursoID);

            Property(t => t.Tipo).IsRequired().HasMaxLength(200);
            Property(t => t.NomeCurso).IsRequired().HasMaxLength(200);
            Property(t => t.InstituicaoEnsino).IsRequired().HasMaxLength(200);
            Property(t => t.Descricao).IsRequired().HasMaxLength(500);

            ToTable("CertidaoPessoaFisicaAnotacaoCurso", "dbo");

            HasRequired(t => t.CertidaoPessoaFisica).WithMany(t => t.Cursos).HasForeignKey(x => x.CertidaoPessoaFisicaID);
        }
    }
}