using System;
using System.Collections.Generic;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;

namespace Domain.Logic.Entities.Receituario
{
    public class ProdutoComercial : Auditor
    {
        public ProdutoComercial()
        {
            ReceitaAgronomicaRecomendacaoTecnica = new HashSet<ReceitaAgronomicaRecomendacaoTecnica>();
            ClasseAgronomicas= new List<ClasseAgronomica>();
            Unidades = new List<UnidadeMedidaAgrotoxico>();
        }
      
        public int CodigoProdutoIagroID { get; set; }
        public int CodigoClasseToxicologicaIagroID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroRegistro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ClasseToxicologica ClasseToxicologica { get; set; }

        public virtual ICollection<ClasseAgronomica> ClasseAgronomicas { get; set; }
        public virtual ICollection<UnidadeMedidaAgrotoxico> Unidades { get; set; }
        public virtual ICollection<ReceitaAgronomicaRecomendacaoTecnica> ReceitaAgronomicaRecomendacaoTecnica { get; set; }
        public virtual ICollection<ProdutoCulturaDiagnostico> ProdutoCulturaDiagnosticos { get; set; }

    }
}
