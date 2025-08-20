namespace Mapping.Logic.Modules.Cadastro.Arquivo.Anexo
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    public class AnexoArquivoMap : EntityTypeConfiguration<AnexoArquivo>
    {
        public AnexoArquivoMap()
        {
            HasKey(x => x.stream_id);

            ToTable("AnexoArquivo");

            Ignore(x => x.SumarioAnexo);
        }
    }
}
