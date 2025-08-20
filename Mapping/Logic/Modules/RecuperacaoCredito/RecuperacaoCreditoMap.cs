namespace Mapping.Logic.Modules.RecuperacaoCredito
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RecuperacaoCreditoMap : EntityTypeConfiguration<RecuperacaoCredito>
    {
        public RecuperacaoCreditoMap()
        {
            HasKey(x => x.RecuperacaoCreditoID);

            Property(x => x.NumeroTermo).IsOptional().HasMaxLength(20);
            Property(t => t.IdentificacaoRepresentanteLegal).IsOptional().HasMaxLength(50);
            Property(x => x.TipoDividaRecuperacaoCreditoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.ProcessoAISituacaoPenalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.PassoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoPagamentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RecuperacaoCredito", "dbo");

            HasRequired(x => x.Calendario).WithMany().HasForeignKey(x => x.RecuperacaoCreditoCalendarioID);
            HasRequired(x => x.Pessoa).WithMany(x => x.RecuperacoesCredito).HasForeignKey(x => x.PessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(x => x.ProcessoAdmDocumento).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasOptional(x => x.ProcessoAIPenalidade).WithMany().HasForeignKey(x => x.ProcessoAIPenalidadeID);
            HasOptional(x => x.UsuarioColaboradorCREA).WithMany().HasForeignKey(x => x.UsuarioColaboradorCREAID);
            HasOptional(x => x.UsuarioDevedor).WithMany().HasForeignKey(x => x.UsuarioDevedorID);
            HasOptional(x => x.UsuarioRepresentanteLegal).WithMany().HasForeignKey(x => x.UsuarioRepresentanteLegalID);
            HasOptional(x => x.UsuarioPrimeiraTestemunha).WithMany().HasForeignKey(x => x.UsuarioPrimeiraTestemunhaID);
            HasOptional(x => x.UsuarioSegundaTestemunha).WithMany().HasForeignKey(x => x.UsuarioSegundaTestemunhaID);
            HasOptional(x => x.ProcessoAdministrativo).WithMany().HasForeignKey(x => x.ProcessoAdministrativoID);
            HasOptional(x => x.Titulo).WithMany(t => t.RecuperacoesCreditos).HasForeignKey(x => x.TituloID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}