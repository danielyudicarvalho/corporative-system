namespace Domain.Logic.Entities.DepartamentoAssessoriaTecnica
{
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class RelatoPessoaJuridica
    {
        public int RelatoID { get; set; }
        public EGrauRisco? GrauRiscoValorID { get; set; }
        public int? Pontuacao { get; set; }
        public DateTime? DataValidade { get; set; }
        public string RestricaoPJ { get; set; }

        public virtual Relato Relato { get; set; }

        public virtual ICollection<RelatoPessoaJuridicaItem> Itens { get; set; } = new List<RelatoPessoaJuridicaItem>();

        public IEnumerable<RelatoPessoaJuridicaItem> ItensDeferidos => Itens.Where(x => x.SituacaoValorID == ESituacaoRelatoPessoaJuridicaItem.DEFERIR);
        public IEnumerable<RelatoPessoaJuridicaItem> ItensIndeferidos => Itens.Where(x => x.SituacaoValorID == ESituacaoRelatoPessoaJuridicaItem.INDEFERIR);
    }
}