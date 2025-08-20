namespace Mapping.Logic.Modules.Tarefa
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Tarefa;
    public class TarefaMap : EntityTypeConfiguration<Tarefa>
    {
        public TarefaMap()
        {
            HasKey(t => t.TarefaID);

            Property(t => t.Descricao).IsRequired();
            Property(t => t.Contato).HasMaxLength(100);

            ToTable("Tarefa","dbo");

            Ignore(x => x.Anexos);

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasRequired(t => t.AreaOrigem).WithMany(t => t.TarefasOrigem).HasForeignKey(d => d.AreaOrigemID);
            HasRequired(t => t.AreaDestino).WithMany(t => t.TarefasDestino).HasForeignKey(d => d.AreaDestinoID);
            HasOptional(t => t.Pessoa).WithMany(t => t.Tarefas).HasForeignKey(d => d.EmpresaProfissionalPessoaID);
            HasOptional(t => t.UltimoApontamento).WithMany().HasForeignKey(d => d.UltimoApontamentoID);
            HasOptional(t => t.UltimaAnotacao).WithMany().HasForeignKey(d => d.UltimaTarefaAnotacaoID);
            HasOptional(t => t.UltimaClassificacao).WithMany().HasForeignKey(d => d.UltimaTarefaClassificacaoID);
        }
    }
}