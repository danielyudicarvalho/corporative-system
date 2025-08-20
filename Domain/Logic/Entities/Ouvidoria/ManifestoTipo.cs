namespace Domain.Logic.Entities.Ouvidoria
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;

    public class ManifestoTipo : Auditor
    {
        public int ManifestoTipoID { get; set; }
        public int ServicoIDAssunto { get; set; }
        public string Descricao { get; set; }
        public ESituacaoManifestoTipo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Servico ServicoAssunto { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override string ToString()
        {
            return Descricao;
        }
    }
}