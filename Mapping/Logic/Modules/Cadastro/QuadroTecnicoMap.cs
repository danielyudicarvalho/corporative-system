using Domain.Logic.Entities.Cadastro.PJ.Empresa;

namespace Mapping.Logic.Modules.Cadastro
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class QuadroTecnicoMap : EntityTypeConfiguration<QuadroTecnico>
    {
        public QuadroTecnicoMap()
        {
            // Primary Key
            HasKey(t => t.QuadroTecnicoID);

            // Table & Column Mappings
            ToTable("QuadroTecnico", "dbo");

            Property(t => t.ProfissionalPessoaID).HasColumnName("ProfissionaPessoalID").IsRequired();
            Property(t => t.EmpresaPessoaID).HasColumnName("EmpresaPessoaID").IsRequired();
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID").IsRequired();
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID").IsOptional();
            Property(t => t.DataCadastro).HasColumnName("DataCadastro").IsRequired();
            Property(t => t.DataAtualizacao).HasColumnName("DataAtulizacao").IsOptional();
            Property(t => t.DataInicio).HasColumnName("DataInicio").IsRequired();
            Property(t => t.DataFinal).HasColumnName("DataFinal").IsOptional();
            Property(t => t.NumeroART).HasColumnName("NumeroART").IsOptional().HasMaxLength(21);
            Property(t => t.ArtID).HasColumnName("ArtID").IsOptional();
            Property(t => t.ResponsavelTecnicoProcessoPessoaJuridicaID).HasColumnName("ResponsavelTecnicoProcessoPessoaJuridicaID").IsOptional();
            Property(t => t.EmpresaSistemaMovimentoID).HasColumnName("EmpresaSistemaMovimentoID").IsOptional();
            Property(t => t.ProcessoID).HasColumnName("ProcessoID").IsOptional();

            // Relationships
            HasRequired(x => x.EmpresaSistema).WithMany(x => x.ProfissionaisQuadroTecnico).HasForeignKey(x => x.EmpresaPessoaID);
            HasRequired(x => x.ProfissionalSistema).WithMany(x => x.Empresas).HasForeignKey(x => x.ProfissionalPessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Art).WithMany(x => x.QuadrosTecnicos).HasForeignKey(x => x.ArtID);
            HasOptional(x => x.ResponsavelTecnicoProcessoPessoaJuridica).WithMany(t => t.QuadrosTecnicos).HasForeignKey(x => x.ResponsavelTecnicoProcessoPessoaJuridicaID);
            HasOptional(x => x.EmpresaSistemaMovimento).WithMany().HasForeignKey(x => x.EmpresaSistemaMovimentoID);
            HasOptional(x => x.Processo).WithMany().HasForeignKey(x => x.ProcessoID);
        }
    }
}
