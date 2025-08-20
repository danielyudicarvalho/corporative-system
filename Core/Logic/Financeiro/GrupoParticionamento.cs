using Core.Logic.ConstantTypes;
using System;
using System.Collections.Generic;

namespace Core.Logic.Financeiro
{
    public class GrupoParticionamento
    {
        public int GrupoParticionamentoID { get; set; }
        public string Nome { get; set; }
        
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public int CodigoCedente { get; set; }        

        public virtual ICollection<ItemGrupoParticionamento> Itens { get; set; }

        public virtual ICollection<NaturezaFinanceira> Naturezas { get; set; }
    }
}