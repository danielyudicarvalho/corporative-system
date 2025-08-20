namespace Mapping.Logic.Modules.Receituario.Externa
{
    using Domain.Logic.Entities.Receituario.Externa;
    using System.Data.Entity.ModelConfiguration;

    public class ReceitaAgroExternaRecomendacaoTecnicaMap : EntityTypeConfiguration<ReceitaAgroExternaRecomendacaoTecnica>
    {
        public ReceitaAgroExternaRecomendacaoTecnicaMap()
        {
            HasKey(t => t.ReceitaAgroExternaRecomendacaoTecnicaID);

            Property(t => t.NomePopularDiagnostico).IsRequired().HasMaxLength(100);
            Property(t => t.EpocaAplicacao).IsRequired().HasMaxLength(100);
            Property(t => t.Observacao).IsRequired().HasMaxLength(200);
            Property(t => t.InstrucoesAplicacaoAerea).IsOptional().HasMaxLength(256);

            ToTable("ReceitaAgroExternaRecomendacaoTecnica", "dbo");

            Ignore(x => x.DiagnosticoDescricao);
            Ignore(x => x.ClasseAgronomicaDescricao);
            Ignore(x => x.ClasseToxicologicaDescricao);
            Ignore(x => x.ProdutoDescricao);
            Ignore(x => x.ClasseToxicologicaIDIAGRO);
            Ignore(x => x.ModalidadeDescricao);

            HasRequired(t => t.ReceitaAgroExterna).WithMany(t => t.Recomendacoes).HasForeignKey(t => t.ReceitaAgroExternaID);
        }
    }
}