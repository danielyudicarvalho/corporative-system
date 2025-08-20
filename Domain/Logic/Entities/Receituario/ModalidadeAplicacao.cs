namespace Domain.Logic.Entities.Receituario
{
    using System;
    using Architecture;
    using ConstantTypes;
    public class ModalidadeAplicacao : Auditor
    {
        public int ModalidadeAplicacaoID { get; set; }
        public string Descricao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        
    }
}
