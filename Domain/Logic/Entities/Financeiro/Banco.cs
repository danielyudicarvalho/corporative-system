namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes.Financeiro;
    public class Banco : BaseEntity
    {
        public int BancoID { get; set; }
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public virtual ICollection<ContaBancaria> ContasBancarias { get; set; } = new List<ContaBancaria>();

        public string CodigoNome => $"{Codigo} - {Nome}";

        public EBanco EBanco => (EBanco)BancoID;

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public override string ToString()
        {
            return $"{CodigoNome}";
        }
    }
}