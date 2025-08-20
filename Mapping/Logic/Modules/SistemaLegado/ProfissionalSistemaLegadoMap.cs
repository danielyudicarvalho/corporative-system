namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaLegadoMap : EntityTypeConfiguration<ProfissionalSistemaLegado>
    {
        public ProfissionalSistemaLegadoMap()
        {
            // Primary Key
            this.HasKey(t => t.ProfissionalPocoID);

            //// Table & Column Mappings
            this.ToTable("ddono001");
            this.Property(t => t.ProfissionalPocoID).HasColumnName("cdpr_t");
            this.Property(t => t.Nome).HasColumnName("nome");
            this.Property(t => t.CPF).HasColumnName("cpf");
            this.Property(t => t.NumeroRegistro).HasColumnName("ncar");
            this.Property(t => t.NumeroVisto).HasColumnName("nuvi");
            this.Property(t => t.TipoProfissional).HasColumnName("tipo");
            this.Property(t => t.DataValidadeProfissionalProvisorio).HasColumnName("dtva");
            this.Property(t => t.SituacaoPocoID).HasColumnName("moti");
            this.Property(t => t.Naturalidade).HasColumnName("natu");
            this.Property(t => t.CidadeID).HasColumnName("cida");
            this.Property(t => t.Complemento).HasColumnName("complemento");
            this.Property(t => t.Bairro).HasColumnName("bair");
            this.Property(t => t.Estado).HasColumnName("esta");
            this.Property(t => t.TipoEndereco).HasColumnName("sien");
            this.Property(t => t.Cep).HasColumnName("cep");
            this.Property(t => t.DDD).HasColumnName("ddd");
            this.Property(t => t.Ramal).HasColumnName("raml");
            this.Property(t => t.Celular).HasColumnName("celular");
            this.Property(t => t.Fax).HasColumnName("fax");
            this.Property(t => t.Email).HasColumnName("mail");
            this.Property(t => t.Pais).HasColumnName("pais");
            this.Property(t => t.Endereco).HasColumnName("ende");
            this.Property(t => t.Senha).HasColumnName("senha");
            this.Property(t => t.DataValidadeAnuidade).HasColumnName("dte1");

            //Relationships
            this.HasRequired(t => t.Situacao).WithMany().HasForeignKey(t => t.SituacaoPocoID);
        }
    }
}
