namespace Mapping.Logic.Modules.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ColaboradorEnquadramentoFuncionalMap : EntityTypeConfiguration<ColaboradorEnquadramentoFuncional>
    {
        public ColaboradorEnquadramentoFuncionalMap()
        {
            HasKey(t => t.ColaboradorEnquadramentoFuncionalID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ColaboradorEnquadramentoFuncional", "dbo");

            HasRequired(t => t.Colaborador).WithMany(t => t.Enquadramentos).HasForeignKey(t => t.ColaboradorID);
            HasRequired(t => t.Cargo).WithMany(t => t.Enquadramentos).HasForeignKey(t => t.CargoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}