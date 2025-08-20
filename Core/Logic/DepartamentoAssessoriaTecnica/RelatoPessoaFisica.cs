namespace Core.Logic.DepartamentoAssessoriaTecnica
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class RelatoPessoaFisica
    {
        public RelatoPessoaFisica()
        {
            Itens = new List<RelatoPessoaFisicaItem>();
        }

        public int RelatoID { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public bool PossuiGeorreferenciamento { get; set; }
        public string Restricao { get; set; }
        public ETipoRegistroPessoaFisica? TipoRegistroPessoaFisicaValorID { get; set; }
        public string Atribuicao { get; set; }

        public virtual Relato Relato { get; set; }
        public virtual ICollection<RelatoPessoaFisicaItem> Itens { get; set; }
    }
}
