namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaMap : EntityTypeConfiguration<ProfissionalSistema>
    {
        public ProfissionalSistemaMap()
        {
            HasKey(t => t.PessoaID);

            Property(t => t.NumeroRegistro).IsRequired().HasMaxLength(20);
            Property(t => t.NumeroVisto).IsOptional().HasMaxLength(20);
            Property(t => t.RegistroNacionalProfissional).IsOptional().HasMaxLength(20);
            Property(t => t.UFRegistroID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoProfissionalValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.MotivoSituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoDataDeDescontoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.StatusTransmissao).IsOptional().HasMaxLength(4);

            ToTable("ProfissionalSistema", "dbo");

            HasOptional(t => t.UsuarioAtualizacaoProfissional).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoProfissionalID);

            //Não mapeado
            Ignore(_ => _.TituloProfissionalID);
            Ignore(_ => _.Anexo);
            Ignore(_ => _.TipoProfissional);
            Ignore(t => t.HabilitadoEmissaoReceitaPorMandadoSeguranca);
        }
    }
}