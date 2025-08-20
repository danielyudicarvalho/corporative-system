namespace Mapping.Logic.Modules.Cadastro.Postagem
{
    using Domain.Logic.Entities.Postagem;
    using System.Data.Entity.ModelConfiguration;

    public class ControlePostagemMap : EntityTypeConfiguration<ControlePostagem>
    {
        public ControlePostagemMap()
        {
            HasKey(t => t.ControlePostagemID);

            Property(t => t.NumeroAR).HasMaxLength(13);
            Property(t => t.Nome).HasMaxLength(200);
            Property(t => t.Logradouro).HasMaxLength(100);
            Property(t => t.Numero).HasMaxLength(20);
            Property(t => t.Cep).HasMaxLength(8);
            Property(t => t.Bairro).HasMaxLength(100);
            Property(t => t.Complemento).HasMaxLength(80);
            Property(t => t.CaixaPostal).HasMaxLength(10);

            ToTable("ControlePostagem", "dbo");

            HasMany(t => t.MotivosDevolucaoAR).WithMany(t => t.Postagens).Map(m =>
            {
                m.ToTable("DevolucaoControlePostagem");
                m.MapLeftKey("ControlePostagemID");
                m.MapRightKey("MotivoDevolucaoARVID");
            });
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroARID);
            HasOptional(x => x.RelatorioPostagem).WithMany(x => x.Postagens).HasForeignKey(x => x.RelatorioPostagemID);
            HasOptional(x => x.Municipio).WithMany().HasForeignKey(x => x.MunicipioID);
            HasOptional(x => x.AutoInfracao).WithMany(x => x.ControlesPostagem).HasForeignKey(x => x.AutoInfracaoID);
            HasOptional(x => x.ProcessoAdmPostagem).WithMany(x => x.ControleDePostagens).HasForeignKey(x => x.ProcessoAdmPostagemID);
            HasOptional(x => x.UsuarioPostagem).WithMany().HasForeignKey(x => x.UsuarioPostagemID);
            HasOptional(x => x.UsuarioRecebimento).WithMany().HasForeignKey(x => x.UsuarioRecebimentoID);
            HasOptional(x => x.UsuarioDevolucao).WithMany().HasForeignKey(x => x.UsuarioDevolucaoID);
            HasOptional(x => x.ProcessoAdmDocumento).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoID);
            HasOptional(x => x.ProcessoAdmDocumentoDevolucaoARRecebido).WithMany().HasForeignKey(x => x.ProcessoAdmDocumentoDevolucaoARRecebidoID);

            Ignore(t => t.Anexos);
        }
    }
}