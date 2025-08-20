namespace Mapping.Logic.Modules.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ColaboradorAreaLotacaoRamalMap : EntityTypeConfiguration<ColaboradorAreaLotacaoRamal>
    {
        public ColaboradorAreaLotacaoRamalMap()
        {
            HasKey(t => t.ColaboradorAreaLotacaoRamalID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ColaboradorAreaLotacaoRamal", "dbo");

            HasOptional(t => t.PessoaArea).WithMany(t => t.Ramais).HasForeignKey(t => t.PessoaAreaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}