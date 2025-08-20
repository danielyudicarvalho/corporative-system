namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class RaGaleraMap : EntityTypeConfiguration<RaGaleraPoco>
    {
        public RaGaleraMap()
        {
            // Primary Key
            this.HasKey(t => t.Numero);

            //// Table & Column Mappings
            this.ToTable("raw_receita");
            this.Property(t => t.Codigo).HasColumnName("codigo");
            this.Property(t => t.Cpf).HasColumnName("cpf");
            this.Property(t => t.NumeroRegistro).HasColumnName("registro");
            this.Property(t => t.Numero).HasColumnName("numero");
            this.Property(t => t.SituacaoCodigo).HasColumnName("situacao");
            this.Property(t => t.ProfissionalNome).HasColumnName("nome");
            this.Property(t => t.PropriedadeNome).HasColumnName("propriedade");
            this.Property(t => t.ProdutorNome).HasColumnName("produtor");
            this.Property(t => t.CpfCnpjProdutor).HasColumnName("cpfcnpj");
            this.Property(t => t.CidadePropriedadeCodigo).HasColumnName("cidprop");
            this.Property(t => t.Endereco).HasColumnName("localizacao");
            this.Property(t => t.TituloCodigo).HasColumnName("titulo");
            this.Property(t => t.CulturaCodigo).HasColumnName("codcultura");
            this.Property(t => t.AreaATratarCodigo).HasColumnName("areatratar");
            this.Property(t => t.DiagnosticoCodigo).HasColumnName("tpdiagn");
        }
    }
}
