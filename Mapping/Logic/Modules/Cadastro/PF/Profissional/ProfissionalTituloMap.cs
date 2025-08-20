namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalTituloMap : EntityTypeConfiguration<ProfissionalTitulo>
    {
        public ProfissionalTituloMap()
        {
            HasKey(t => t.ProfissionalTituloID);

            Property(t => t.Atribuicao).IsOptional();
            Property(t => t.Restricao).IsOptional();
            Property(t => t.ProcessoID).IsOptional();
            Property(t => t.ExercicioCadastro).IsRequired();

            ToTable("ProfissionalTitulo", "dbo");

            Property(t => t.ProfissionalTituloID).HasColumnName("ProfissionalTituloID");
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");
            Property(t => t.DataColacaoConclusaoCurso).HasColumnName("DataColacaoConclusaoCurso");
            Property(t => t.DataFim).HasColumnName("DataFim");
            Property(t => t.InstituicaoCursoID).HasColumnName("InstituicaoCursoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.Atribuicao).HasColumnName("Atribuicao");
            Property(t => t.Restricao).HasColumnName("Restricao");
            Property(t => t.PossuiGeorreferenciamento).HasColumnName("PossuiGeorreferenciamento");
            Property(t => t.ProcessoID).HasColumnName("ProcessoID");
            Property(t => t.ExercicioCadastro).HasColumnName("ExercicioCadastro");

            HasRequired(t => t.Profissional).WithMany(t => t.Titulos).HasForeignKey(t => t.PessoaID);
            HasRequired(t => t.TituloProfissional).WithMany().HasForeignKey(t => t.TituloProfissionalID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.InstituicaoCurso).WithMany().HasForeignKey(t => t.InstituicaoCursoID);
            HasOptional(t => t.TituloPai).WithMany(t => t.TitulosFilhos).HasForeignKey(t => t.ProfissionalTituloPaiID);
            HasOptional(t => t.Processo).WithMany().HasForeignKey(t => t.ProcessoID);

            Ignore(x => x.EhProvisorio);
        }
    }
}