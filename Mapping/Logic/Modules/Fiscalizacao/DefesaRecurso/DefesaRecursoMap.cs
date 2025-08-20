namespace Mapping.Logic.Modules.Fiscalizacao.DefesaRecurso
{
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DefesaRecursoMap : EntityTypeConfiguration<DefesaRecurso>
    {
        public DefesaRecursoMap()
        {
            HasKey(t => t.DefesaRecursoID);

            Property(t => t.Justificativa).IsRequired();
            Property(t => t.Email).HasMaxLength(156).IsOptional();
            Property(t => t.Nome).HasMaxLength(200).IsRequired();
            Property(t => t.CpfCnpj).HasMaxLength(14).IsRequired();
            Property(t => t.NomeAutuadoNotificado).HasMaxLength(200).IsRequired();
            Property(t => t.CpfCnpjAutuadoNotificado).HasMaxLength(14).IsRequired();
            Property(t => t.NumeroRegistro).HasMaxLength(20).IsOptional();
            Property(t => t.TipoRegistroValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UFRegistroID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ProfissionalPessoaID).HasColumnName("ProfissioanalPessoaID");
            Property(t => t.NumeroRegistro).HasColumnName("NumereRegistro");

            ToTable("DefesaRecurso", "dbo");

            HasRequired(x => x.Protocolo).WithMany().HasForeignKey(x => x.ProtocoloID);
            HasOptional(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Profissional).WithMany().HasForeignKey(x => x.ProfissionalPessoaID);
            HasOptional(x => x.Empresa).WithMany().HasForeignKey(x => x.EmpresaPessoaID);

            Ignore(t => t.Anexos);
        }
    }
}