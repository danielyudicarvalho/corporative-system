namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class EmpresaGaleraMap : EntityTypeConfiguration<EmpresaSistemaLegado>
    {
        public EmpresaGaleraMap()
        {
            // Primary Key
            HasKey(t => t.EmpresaPocoID);

            //// Table & Column Mappings
            ToTable("ddono007");
            Property(t => t.EmpresaPocoID).HasColumnName("codigo");
            Property(t => t.NumeroRegistro).HasColumnName("nreg");
            Property(t => t.NumeroVisto).HasColumnName("numvi");
            Property(t => t.RazaoSocial).HasColumnName("raso");
            Property(t => t.CNPJ).HasColumnName("cgc");
            Property(t => t.TipoEmpresa).HasColumnName("tiem");
            Property(t => t.DataValidade).HasColumnName("valvis");
            Property(t => t.SituacaoPocoID).HasColumnName("siem");
            Property(t => t.Complemento).HasColumnName("comple");
            Property(t => t.Endereco).HasColumnName("ende");
            Property(t => t.Bairro).HasColumnName("bair");
            Property(t => t.Estado).HasColumnName("esta");
            Property(t => t.CidadeID).HasColumnName("cida");
            Property(t => t.Cep).HasColumnName("cep");
            Property(t => t.Telefone).HasColumnName("tele");
            Property(t => t.DDD).HasColumnName("ddd");
            Property(t => t.Fax).HasColumnName("fax");
            Property(t => t.Email).HasColumnName("mail");
            Property(t => t.CaixaPostal).HasColumnName("caixapost");
            Property(t => t.SituEndereco).HasColumnName("situend");
            Property(t => t.NomeFantasia).HasColumnName("nofa");            

            //Relationships
            HasRequired(t => t.Situacao).WithMany().HasForeignKey(t => t.SituacaoPocoID);
        }
    }
}
