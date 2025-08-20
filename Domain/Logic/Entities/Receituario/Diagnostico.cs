using System;
using System.Collections.Generic;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Receituario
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
