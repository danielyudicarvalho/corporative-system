namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class RelatoPessoaFisica
    {
        public int RelatoID { get; set; }
        public DateTime? DataInicioDesconto { get; set; }
        public bool PossuiGeorreferenciamento { get; set; }
        public string Restricao { get; set; }
        public ETipoRegistroPessoaFisica? TipoRegistroPessoaFisicaValorID { get; set; }
        public string Atribuicao { get; set; }

        public virtual Relato Relato { get; set; }
        public virtual ICollection<RelatoPessoaFisicaItem> Itens { get; set; } = new List<RelatoPessoaFisicaItem>();

        public IEnumerable<RelatoPessoaFisicaItem> ItensDeferidos => Itens.Where(x => x.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.DEFERIR);
        public IEnumerable<RelatoPessoaFisicaItem> ItensIndeferidos => Itens.Where(x => x.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.INDEFERIR);
    }
}