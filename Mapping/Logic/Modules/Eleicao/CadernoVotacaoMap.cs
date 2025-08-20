namespace Mapping.Logic.Modules.Eleicao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Eleicao;
    public class CadernoVotacaoMap : EntityTypeConfiguration<CadernoVotacao>
    {
        public CadernoVotacaoMap()
        {
            // Primary Key
            HasKey(t => t.CadernoVotacaoID);

            Property(t => t.ProfissionalSistemaID)
                .IsRequired();
            Property(t => t.Inspetoria)
                .IsRequired();
            Property(t => t.Ano)
                .IsRequired();
            Property(t => t.TipoVotacaoValorID)
                .IsRequired();
            Property(t => t.Cpf)
                .IsRequired();


            // Table & Column Mappings
            ToTable("CadernoVotacao");
            Property(t => t.CadernoVotacaoID).HasColumnName("CadernoVotacaoID");
            Property(t => t.MunicipioEndereco).HasColumnName("MEndereco");
            Property(t => t.MunicipioVotacao).HasColumnName("MVotacao");
            Property(t => t.Cpf).HasColumnName("CPF");
            Property(t => t.ProfissionalSistemaID).HasColumnName("ProfissionalSistemaID");
            Property(t => t.NumeroRegistro).HasColumnName("NumeroRegistro");
            Property(t => t.Rnp).HasColumnName("RNP");

            Property(t => t.DataNascimento).HasColumnName("DataNascimento");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.Inspetoria).HasColumnName("Inspetoria");
            Property(t => t.Urna).HasColumnName("Urna");
            Property(t => t.Ano).HasColumnName("Ano");

            Property(t => t.TipoVotacaoValorID).HasColumnName("TipoVotacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            

            // Relationships
            HasRequired(x => x.ProfissionalSistema).WithMany(x=>x.CadernosVotacao).HasForeignKey(x => x.ProfissionalSistemaID);

         
        }

    }
}
