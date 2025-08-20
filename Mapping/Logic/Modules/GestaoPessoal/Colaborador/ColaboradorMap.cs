namespace Mapping.Logic.Modules.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ColaboradorMap : EntityTypeConfiguration<Colaborador>
    {
        public ColaboradorMap()
        {
            HasKey(t => t.ColaboradorID);

            Property(t => t.NumeroConselho).IsOptional().HasMaxLength(20);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Colaborador", "dbo");

            HasRequired(t => t.PessoaFisica).WithMany(t=>t.Colaboradores).HasForeignKey(t => t.PessoaFisicaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.EnquadramentoFuncional).WithMany().HasForeignKey(t => t.ColaboradorEnquadramentoFuncionalID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}