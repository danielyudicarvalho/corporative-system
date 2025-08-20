namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class CDAGaleraMap : EntityTypeConfiguration<CDAGaleraPoco>
    {
        public CDAGaleraMap()
        {
            HasKey(t => t.Codigo);

            Property(t => t.Codigo).HasColumnName("codigo");
            Property(t => t.NumeroCertidao).HasColumnName("numero_certidao");
            Property(t => t.NumeroProcesso).HasColumnName("numero_processo");
            Property(t => t.DataEmissao).HasColumnName("data_emissao");
            Property(t => t.Valor).HasColumnName("valor");
            Property(t => t.CpfCnpj).HasColumnName("co_resp");

            ToTable("jur_certidao");
        }
    }
}