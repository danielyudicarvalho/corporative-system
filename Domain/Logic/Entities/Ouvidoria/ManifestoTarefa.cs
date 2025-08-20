namespace Domain.Logic.Entities.Ouvidoria
{
    using Autenticacao;
    using ConstantTypes;
    using System;

    public class ManifestoTarefa
    {
        public int ManifestoTarefaID { get; set; }
        public int ManifestoID { get; set; }
        public int TarefaID { get; set; }
        public ESituacaoManifestoTarefa SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Manifesto Manifesto { get; set; }
        public virtual Tarefa.Tarefa Tarefa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
    }
}