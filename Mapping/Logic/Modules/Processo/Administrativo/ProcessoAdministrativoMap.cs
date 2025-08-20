namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.ComponentModel.DataAnnotations.Schema;

    public class ProcessoAdministrativoMap : EntityTypeConfiguration<ProcessoAdministrativo>
    {
        public ProcessoAdministrativoMap()
        {
            HasKey(t => t.ProcessoAdministrativoID);

            ToTable("ProcessoAdministrativo", "dbo");

            Property(t => t.Assunto).IsRequired().HasMaxLength(200);
            Property(t => t.NumeroProtocolo).IsOptional().HasMaxLength(20);
            Property(t => t.AreaInteressadaDescricao).IsRequired().HasMaxLength(255);
            Property(t => t.NivelAcessoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UltimaAcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.AreaInteressada).WithMany(x => x.ProcessoAdministrativosInteressada).HasForeignKey(t => t.AreaInteressadaID);
            HasRequired(t => t.AreaAtual).WithMany(x=>x.ProcessoAdministrativosAtual).HasForeignKey(t => t.AreaAtualID);
            HasRequired(x => x.AreaOrigem).WithMany(x => x.ProcessoAdministrativosOrigem).HasForeignKey(x => x.AreaOrigemID);
            HasRequired(t => t.Servico).WithMany(t => t.ProcessoAdministrativosServicos).HasForeignKey(t => t.ServicoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.ProcessoMotivo).WithMany().HasForeignKey(t => t.ProcessoMotivoID);
            HasOptional(t => t.Protocolo).WithMany(t => t.ProcessosAdministrativos).HasForeignKey(t => t.ProtocoloID);
            HasOptional(t => t.ProcessoAdministrativoAnexado).WithMany(p => p.ProcessosAnexos).HasForeignKey(t => t.ProcessoAdministrativoAnexadoID);
            HasOptional(t => t.UsuarioRecebimentoAtual).WithMany().HasForeignKey(t => t.UsuarioRecebimentoAtualID);
            HasOptional(t => t.UsuarioAtribuicao).WithMany().HasForeignKey(t => t.UsuarioAtribuicaoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);

            Ignore(t => t.NaturezaProcessoAdministrativo);
            Ignore(t => t.EnviarEmail);
            Ignore(t => t.Emails);
            Ignore(t => t.Descricao);
        }
    }
}