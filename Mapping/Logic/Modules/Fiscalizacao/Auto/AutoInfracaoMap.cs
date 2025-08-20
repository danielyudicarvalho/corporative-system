namespace Mapping.Logic.Modules.Fiscalizacao.Auto
{
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AutoInfracaoMap : EntityTypeConfiguration<AutoInfracao>
    {
        public AutoInfracaoMap()
        {
            HasKey(t => t.AutoInfracaoID);

            Property(t => t.NomeAutuado).HasMaxLength(150);
            Property(t => t.CpfCnpj).HasMaxLength(14);
            Property(t => t.Email).HasMaxLength(150);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoPostagemValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ModalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AutoInfracao", "dbo");

            HasMany(t => t.AreasModalidade).WithMany().Map(m =>
            {
                m.ToTable("AreaAutoInfracao");
                m.MapLeftKey("AutoInfracaoID");
                m.MapRightKey("AreaID");
            });
            HasRequired(x => x.IrregularidadeAtividadeResponsavelFichaVisita).WithMany(t => t.AutosDeInfracao).HasForeignKey(x => x.IrregularidadeAtividadeID);
            HasRequired(x => x.Protocolo).WithMany(t => t.AutosDeInfracao).HasForeignKey(x => x.ProtocoloID);
            HasRequired(x => x.Fiscal).WithMany().HasForeignKey(x => x.FiscalPessoaID);
            HasRequired(x => x.EnderecoAutuado).WithMany().HasForeignKey(x => x.EnderecoAutuadoFiscalizacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasRequired(x => x.CriterioCobranca).WithMany().HasForeignKey(x => x.CriterioCobrancaID);
            HasOptional(x => x.EnderecoObra).WithMany().HasForeignKey(x => x.EnderecoObraServicoFiscalizacaoID);
            HasOptional(x => x.PessoaAutuada).WithMany().HasForeignKey(x => x.PessoaAutuadoID);
            HasOptional(x => x.AutoInfracaoPai).WithMany(x => x.AutoInfracaoFilhos).HasForeignKey(x => x.AutoInfracaoPaiID);
            HasOptional(x => x.UltimoControlePostagem).WithMany().HasForeignKey(x => x.ControlePostagemAutoInfracaoID);
            HasOptional(x => x.ComunicadoFiscalizacao).WithMany(x => x.AutosInfracao).HasForeignKey(x => x.ComunicadoFiscalizacaoID);
            HasOptional(x => x.TituloFinanceiro).WithMany(x => x.AutosInfracao).HasForeignKey(x => x.TituloID);
            HasOptional(x => x.PublicacaoDiarioOficial).WithMany(x => x.AutosDeInfracao).HasForeignKey(x => x.PublicacaoDiarioOficialID);
            HasOptional(x => x.UsuarioLeituraECrea).WithMany().HasForeignKey(x => x.UsuarioLeituraECreaID);
            HasOptional(x => x.MotivoFiscalizacao).WithMany().HasForeignKey(x => x.MotivoFiscalizacaoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            Ignore(x => x.Anexo);
        }
    }
}