namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaConselheiroMap : EntityTypeConfiguration<ProfissionalSistemaConselheiro>
    {
        public ProfissionalSistemaConselheiroMap()
        {
            HasKey(x => x.ProfissionalSistemaConselheiroID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.ModalidadeCursoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.TipoEmpresaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProfissionalSistemaConselheiro", "dbo");

            HasRequired(x => x.Profissional).WithMany(x => x.Conselheiros).HasForeignKey(x => x.ProfissionalSistemaID);
            HasRequired(x => x.Area).WithMany(t => t.Conselheiros).HasForeignKey(x => x.AreaID);
            HasRequired(x => x.PessoaJuridica).WithMany().HasForeignKey(x => x.PessoaJuridicaID);
            HasRequired(x => x.CalendarioRenovacaoTerco).WithMany(t => t.Conselheiros).HasForeignKey(x => x.CalendarioRenovacaoTercoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(x => x.ConselheiroEfetivo).WithMany(x => x.Suplentes).HasForeignKey(x => x.ProfissionalSistemaConselheiroEfetivoID);
            HasOptional(x => x.ConselheiroOrigem).WithMany(t => t.SuplentesEfetivados).HasForeignKey(x => x.ProfissionalSistemaConselheiroOrigemID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.LicenciamentoValido).WithMany().HasForeignKey(x => x.ProfissionalSistemaConselheiroLicenciamentoValidoID);
        }
    }
}