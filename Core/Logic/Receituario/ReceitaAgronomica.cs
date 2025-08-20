using Core.Logic.Autenticacao;
using Core.Logic.Cadastro;
using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;

namespace Core.Logic.Receituario
{
    [Serializable]
    public class ReceitaAgronomica 
    {
        public ReceitaAgronomica()
        {
            RecomendacoesTecnicas = new HashSet<ReceitaAgronomicaRecomendacaoTecnica>();
        }

        public int ReceitaAgronomicaID { get; set; }
        public int ProfissionalID { get; set; }
        public int? CodigoCulturaIagroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string NumeroReceita { get; set; }
        public string NumeroReceitaExterno { get; set; }        
        public DateTime DataEmissao { get; set; }
        public int? LocalDescarteEmbalagemID { get; set; }
        public int? CulturaIDIAGRO { get; set; }
        public string CulturaDescricao { get; set; }
        public bool Excluido { get; set; }
        public DateTime? DataExclusao { get; set; }

        public virtual Cultura Cultura { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual ReceitaAgronomicaProdutor ReceitaAgronomicaProdutor { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual LocalDescarteEmbalagem LocalDescarte { get; set; }
        public virtual ICollection<ReceitaAgronomicaRecomendacaoTecnica> RecomendacoesTecnicas { get; set; }
    }
}
