namespace Mapping.Logic.Modules.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System.Data.Entity.ModelConfiguration;

    public class TituloCertidaoPessoaFisicaMap : EntityTypeConfiguration<TituloCertidaoPessoaFisica>
    {
        public TituloCertidaoPessoaFisicaMap()
        {
            HasKey(t => t.TituloCertidaoPessoaFisicaID);

            Property(t => t.Titulo).IsRequired().HasMaxLength(500);
            Property(t => t.InstituicaoCampus).IsOptional().HasMaxLength(500);
            Property(t => t.TipoTitulo).IsRequired().HasMaxLength(50);
            Property(t => t.Atribuicao).IsOptional();
            Property(t => t.Restricao).IsOptional();

            ToTable("TituloCertidaoPessoaFisica", "dbo");

            HasRequired(t => t.CertidaoPessoaFisica).WithMany(t => t.Titulos).HasForeignKey(x => x.CertidaoPessoaFisicaID);
        }
    }
}