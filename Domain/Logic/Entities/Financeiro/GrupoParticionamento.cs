namespace Domain.Logic.Entities.Financeiro
{
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class GrupoParticionamento
    {
        public int GrupoParticionamentoID { get; set; }
        public string Nome { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public virtual ICollection<ItemGrupoParticionamento> Itens { get; set; } = new List<ItemGrupoParticionamento>();
        public virtual ICollection<NaturezaFinanceira> Naturezas { get; set; } = new List<NaturezaFinanceira>();
        public virtual ICollection<ContaBancariaConvenio> Convenios { get; set; } = new List<ContaBancariaConvenio>();

        public IEnumerable<ItemGrupoParticionamento> ItensAtivos => Itens.Where(i => i.SituacaoValorID == ESituacao.ATIVO);

        public override string ToString()
        {
            return Nome;
        }
    }
}