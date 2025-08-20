namespace Mapping.Logic.Modules.Fiscalizacao
{
    using Domain.Logic.Entities.Fiscalizacao;
    using System.Data.Entity.ModelConfiguration;

    public class EnderecoFiscalizacaoMap : EntityTypeConfiguration<EnderecoFiscalizacao>
    {
        public EnderecoFiscalizacaoMap()
        {
            // Primary Key
            HasKey(t => t.EnderecoFiscalizacaoID);

            Property(t => t.Logradouro).HasMaxLength(250);
            Property(t => t.Numero).HasMaxLength(20);
            Property(t => t.Cep).HasMaxLength(10);
            Property(t => t.Bairro).HasMaxLength(250);
            Property(t => t.Complemento).HasMaxLength(100);
            Property(t => t.CaixaPostal).HasMaxLength(10);

            ToTable("EnderecoFiscalizacao", "dbo");

            HasOptional(x => x.Municipio).WithMany().HasForeignKey(x => x.MunicipioID);
            HasOptional(x => x.CoordenadaGeografica).WithMany().HasForeignKey(x => x.CoordenadaGeograficaID);
        }
    }
}