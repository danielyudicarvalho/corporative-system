namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class SolicitacaoPessoaJuridicaItemMap : EntityTypeConfiguration<SolicitacaoPessoaJuridicaItem>
    {

        public SolicitacaoPessoaJuridicaItemMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoPessoaJuridicaItemID);

            // Properties
            Property(t => t.NumeroArt).IsOptional().HasMaxLength(21);

            // Table & Column Mappings
            ToTable("SolicitacaoPessoaJuridicaItem", "dbo");

            Property(t => t.SolicitacaoPessoaJuridicaItemID).HasColumnName("SolicitacaoPessoaJuridicaItemID");
            Property(t => t.SolicitacaoPessoaJuridicaID).HasColumnName("SolicitacaoPessoaJuridicaID");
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

            // Relationships
            HasRequired(t => t.SolicitacaoPessoaJuridica).WithMany(t => t.ResponsaveisTecnicos).HasForeignKey(d => d.SolicitacaoPessoaJuridicaID);
            HasRequired(t => t.ResponsavelTecnico).WithMany().HasForeignKey(d => d.ProfissionalSistemaID);
            HasOptional(t => t.TituloProfissional).WithMany().HasForeignKey(d => d.TituloProfissionalID);
            HasOptional(t => t.Art).WithMany().HasForeignKey(d => d.ArtID);
            HasOptional(t => t.SolicitacaoExcepcionalidade).WithMany().HasForeignKey(d => d.SolicitacaoExcepcionalidadeID);

            //Colunas não Mapeadas
            Ignore(t => t.VincularSolicitacaoExcepcionalidade);
        }
    }
}
