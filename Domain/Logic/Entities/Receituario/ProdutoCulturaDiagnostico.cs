using System;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Receituario
{
    public class ProdutoCulturaDiagnostico : Auditor
    {
        public int CodigoProdutoIagroID { get; set; }
        public int CodigoDiagnosticoIagroID { get; set; }
        public int CodigoCulturaIagroID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ProdutoComercial  ProdutoComercial { get; set; }
        public virtual Cultura Cultura { get; set; }
        public virtual Diagnostico Diagnostico { get; set; }
    }
}
