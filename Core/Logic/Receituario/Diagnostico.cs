using System;
using Core.Architecture;
using Core.Logic.ConstantTypes;
using System.Collections.Generic;
using Core.Logic.Autenticacao;

namespace Core.Logic.Receituario
{
    public class Diagnostico : Auditor
    {
        public int CodigoDiagnosticoIagroID { get; set; }
        public string Nome { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ProdutoCulturaDiagnostico> ProdutoCulturaDiagnosticos { get; set; }

    }
}
