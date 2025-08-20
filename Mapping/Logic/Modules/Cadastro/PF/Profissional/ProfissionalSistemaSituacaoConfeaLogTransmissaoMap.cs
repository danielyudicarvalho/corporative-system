namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaSituacaoConfeaLogTransmissaoMap : EntityTypeConfiguration<ProfissionalSistemaSituacaoConfeaLogTransmissao>
    {
        public ProfissionalSistemaSituacaoConfeaLogTransmissaoMap()
        {
            HasKey(x => x.ProfissionalSistemaSituacaoConfeaLogTransmissaoID);

            Property(x => x.SituacaoProfissionalConfeaID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.MensagemRetorno).HasMaxLength(2000);

            ToTable("ProfissionalSistemaSituacaoConfeaLogTransmissao", "dbo");

            HasRequired(x => x.ProfissionalSistema).WithMany(x => x.LogTransmissaoSituacoesConfea).HasForeignKey(x => x.ProfissionalPessoaID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioID);
        }
    }
}