using Core.Architecture;
using Core.Logic.ConstantTypes;
using System;

namespace Core.Logic.Receituario
{
    public class ModalidadeAplicacao : Auditor
    {
        public int ModalidadeAplicacaoID { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        
    }
}
