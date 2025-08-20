namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class TituloProcessoPessoaFisicaMap : EntityTypeConfiguration<TituloProcessoPessoaFisica>
    {
        public TituloProcessoPessoaFisicaMap()
        {
            // Primary Key
            HasKey(t => t.TituloProcessoPessoaFisicaID);

            // Properties            
            Property(t => t.ProcessoID).IsRequired();

            // Table & Column Mappings
            ToTable("TituloProcessoPessoaFisica", "dbo");
            Property(t => t.TituloProcessoPessoaFisicaID).HasColumnName("TituloProcessoPessoaFisicaID");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");
            Property(t => t.DataColacaoConclusao).HasColumnName("DataColacaoConclusao");
            Property(t => t.InstituicaoCursoID).HasColumnName("InstituicaoCursoID");
            Property(t => t.SolicitacaoItemRegistroID).HasColumnName("SolicitacaoItemRegistroID");
            Property(t => t.TipoRegistroPessoaFisicaValorID).HasColumnName("TipoRegistroPessoaFisicaValorID");
            Property(t => t.Atribuicao).HasColumnName("Atribuicao");
            Property(t => t.DataFim).HasColumnName("DataFim");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TituloProcessoPessoaFisicaAnteriorID).HasColumnName("TituloProcessoPessoaFisicaAnteriorID");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");

            // Relationships          
            HasRequired(t => t.ProcessoPessoaFisica).WithMany(t => t.Titulos).HasForeignKey(d => d.ProcessoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(t => t.TituloProfissional).WithMany().HasForeignKey(d => d.TituloProfissionalID);
            HasOptional(t => t.InstituicaoCurso).WithMany().HasForeignKey(d => d.InstituicaoCursoID);
            HasOptional(t => t.SolicitacaoItemRegistro).WithMany().HasForeignKey(d => d.SolicitacaoItemRegistroID);
            HasOptional(t => t.TituloProcessoPessoaFisicaAnterior).WithMany().HasForeignKey(d => d.TituloProcessoPessoaFisicaAnteriorID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}