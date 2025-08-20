namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class InstituicaoCampusMap : EntityTypeConfiguration<InstituicaoCampus>
    {
        public InstituicaoCampusMap()
        {
            // Primary Key
            HasKey(t => t.InstituicaoCampusID);

            // Properties
            Property(t => t.PessoaJuridicaID).IsRequired();
            Property(t => t.MunicipioID).IsRequired();

            // Table & Column Mappings
            ToTable("InstituicaoCampus");
            Property(t => t.MunicipioID).HasColumnName("MunicipioID");
            Property(t => t.InstituicaoCampusID).HasColumnName("InstituicaoCampusID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Nome).HasColumnName("Nome").HasMaxLength(100);
            Property(t => t.Email).HasColumnName("Email").IsOptional().HasMaxLength(50);

            // Relationships
            HasRequired(t => t.Municipio).WithMany().HasForeignKey(d => d.MunicipioID);
            HasRequired(t => t.Instituicao).WithMany(x => x.Campus).HasForeignKey(d => d.PessoaJuridicaID);
            HasMany(t => t.Enderecos).WithMany().Map(m =>
            {
                m.ToTable("InstituicaoCampusEndereco");
                m.MapLeftKey("InstituicaoCampusID");
                m.MapRightKey("EnderecoID");
            });
            HasMany(t => t.Telefones).WithMany().Map(m =>
            {
                m.ToTable("InstituicaoCampusTelefone");
                m.MapLeftKey("InstituicaoCampusID");
                m.MapRightKey("TelefoneID");
            });
        }
    }
}
