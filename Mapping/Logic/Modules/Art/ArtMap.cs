namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ArtMap : EntityTypeConfiguration<Art>
    {
        public ArtMap()
        {
            HasKey(t => t.ArtID);

            Property(t => t.Numero).IsOptional().HasMaxLength(13);
            Property(t => t.Observacao).IsOptional().HasMaxLength(110);
            Property(t => t.NumeroArtVinculada).IsOptional().HasMaxLength(13);
            Property(t => t.MotivoIndeferimentoSubstituicao).IsOptional().HasMaxLength(500);
            Property(t => t.MotivoCancelamentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoArtValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoParticipacaoTecnicaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoVinculoParticipacaoTecnicaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TituloFinanceiroID).HasColumnName("TituloID");
            Property(t => t.PassoAtualDescricao).IsOptional().HasMaxLength(100);
            Property(t => t.MaiorPassoDescricao).IsOptional().HasMaxLength(100);

            ToTable("Art", "dbo");


            HasMany(x => x.Titulos).WithOptional().WillCascadeOnDelete(true);

            HasRequired(x => x.Profissional).WithMany(t => t.Arts).HasForeignKey(x => x.ProfissionalID);
            HasRequired(x => x.EntidadeClasse).WithMany().HasForeignKey(x => x.EntidadeClasseID);
            HasOptional(x => x.EmpresaContratada).WithMany().HasForeignKey(x => x.EmpresaContratadaID);
            HasOptional(x => x.ArtComplementar).WithMany(t => t.Complementares).HasForeignKey(x => x.ArtComplementarID);
            HasOptional(x => x.ArtSubstituida).WithMany(a => a.ArtsSubstitutas).HasForeignKey(x => x.ArtSubstituidaID);
            HasOptional(x => x.ArtVinculada).WithMany(t => t.Vinculadas).HasForeignKey(x => x.ArtVinculadaID);
            HasOptional(x => x.TituloFinanceiro).WithMany(t => t.Arts).HasForeignKey(x => x.TituloFinanceiroID);
            HasOptional(x => x.UsuarioAprovouDeferiuSubstituicao).WithMany().HasForeignKey(x => x.UsuarioAprovouDeferiuSubID);
            HasOptional(x => x.UsuarioCancelamento).WithMany().HasForeignKey(x => x.UsuarioCancelamentoID);
            HasOptional(t => t.ArtSubstituicao).WithRequired(t => t.Art);
            HasOptional(t => t.FaixaCriterioCobranca).WithMany().HasForeignKey(t => t.FaixaCriterioCobrancaID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.UsuarioBaixaSaldoRA).WithMany().HasForeignKey(t => t.UsuarioBaixaSaldoRAID);

            //Colunas não Mapeadas
            Ignore(t => t.NumeroRegistroVistoProfissional);
            Ignore(t => t.CpfCnpjContratante);
            Ignore(t => t.EhSubstituicao);
        }
    }
}