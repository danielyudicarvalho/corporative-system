using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.PF;

namespace Mapping.Logic.Modules.Cadastro.PF
{
    public class PessoaFisicaMap : EntityTypeConfiguration<PessoaFisica>
    {
        public PessoaFisicaMap()
        {
            HasKey(t => t.PessoaID);

            Property(t => t.RG).HasMaxLength(30);
            Property(t => t.OrgaoEmissorID);
            Property(t => t.Naturalidade).HasMaxLength(20);

            ToTable("PessoaFisica");

            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.RG).HasColumnName("RG");
            Property(t => t.OrgaoEmissorID).HasColumnName("OrgaoEmissorID");
            Property(t => t.UFRG).HasColumnName("UFRG").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoEstadoCivilID).HasColumnName("TipoEstadoCivilID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoSexoID).HasColumnName("TipoSexoID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.FatorRHValorID).HasColumnName("FatorRHValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoSanguineoValorID).HasColumnName("TipoSanguineoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.PaisNaturalidadeID).HasColumnName("PaisNaturalidadeID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.PaisNacionalidadeID).HasColumnName("PaisNacionalidadeID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoNecessidadeEspecialValorID).HasColumnName("TipoNecessidadeEspecialValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataNascimento).HasColumnName("DataNascimento");
            Property(t => t.Naturalidade).HasColumnName("Naturalidade");
            Property(t => t.MunicipioNaturalidadeID).HasColumnName("MunicipioNaturalidadeID");
            Property(t => t.MunicipioEleitoralID).HasColumnName("MunicipioEleitoralID");

            HasOptional(t => t.MunicipioNaturalidade).WithMany(t => t.PessoaFisicas).HasForeignKey(d => d.MunicipioNaturalidadeID);
            HasOptional(t => t.MunicipioEleitoral).WithMany().HasForeignKey(d => d.MunicipioEleitoralID);
            HasOptional(t => t.OrgaoEmissor).WithMany().HasForeignKey(d => d.OrgaoEmissorID);
        }
    }
}