namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.Data.Entity.ModelConfiguration;
    using System.ComponentModel.DataAnnotations.Schema;

    public class ResponsavelTecnicoProcessoPessoaJuridicaMap : EntityTypeConfiguration<ResponsavelTecnicoProcessoPessoaJuridica>
    {
        public ResponsavelTecnicoProcessoPessoaJuridicaMap()
        {
            // Primary Key
            HasKey(t => t.ResponsavelTecnicoProcessoPessoaJuridicaID);

            // Properties            
            Property(t => t.ProcessoID).IsRequired();
            Property(t => t.NumeroArt).IsOptional().HasMaxLength(21);
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();

            // Table & Column Mappings
            ToTable("ResponsavelTecnicoProcessoPessoaJuridica", "dbo");
            Property(t => t.ResponsavelTecnicoProcessoPessoaJuridicaID).HasColumnName("ResponsavelTecnicoProcessoPessoaJuridicaID");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.SolicitacaoPessoaJuridicaItemID).HasColumnName("SolicitacaoPessoaJuridicaItemID");
            Property(t => t.ProfissionalSistemaID).HasColumnName("ProfissionalSistemaID");
            Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");
            Property(t => t.CargaHorariaTrabalhoDiaria).HasColumnName("CargaHorariaTrabalhoDiaria");
            Property(t => t.FormaContratacaoValorID).HasColumnName("FormaContratacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ProlaboreRemuneracao).HasColumnName("ProlaboreRemuneracao");
            Property(t => t.CargoDesempenhoValorID).HasColumnName("CargoDesempenhoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.VinculoEmpregaticioValorID).HasColumnName("VinculoEmpregaticioValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ArtID).HasColumnName("ArtID");
            Property(t => t.NumeroArt).HasColumnName("NumeroArt");
            Property(t => t.ConstaComoResponsavelNaCertidao).HasColumnName("ConstaComoResponsavelNaCertidao");
            Property(t => t.RequerExcepcionalidade).HasColumnName("RequerExcepcionalidade");
            Property(t => t.SolicitacaoExcepcionalidadeID).HasColumnName("SolicitacaoExcepcionalidadeID");
            Property(t => t.ResponsavelTecnicoProcessoPessoaJuridicaAnteriorID).HasColumnName("ResponsavelTecnicoProcessoPessoaJuridicaAnteriorID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            // Relationships
            HasRequired(t => t.ProcessoPessoaJuridica).WithMany(t => t.ResponsaveisTecnicoProcessoPessoaJuridica).HasForeignKey(d => d.ProcessoID);
            HasRequired(t => t.ResponsavelTecnico).WithMany().HasForeignKey(d => d.ProfissionalSistemaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(x => x.Art).WithMany().HasForeignKey(x => x.ArtID);
            HasOptional(x => x.SolicitacaoPessoaJuridicaItem).WithMany().HasForeignKey(x => x.SolicitacaoPessoaJuridicaItemID);
            HasOptional(x => x.SolicitacaoExcepcionalidade).WithMany().HasForeignKey(x => x.SolicitacaoExcepcionalidadeID);
            HasOptional(x => x.ResponsavelTecnicoProcessoPessoaJuridicaAnterior).WithMany().HasForeignKey(x => x.ResponsavelTecnicoProcessoPessoaJuridicaAnteriorID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(t => t.VincularSolicitacaoExcepcionalidade);
        }
    }
}
