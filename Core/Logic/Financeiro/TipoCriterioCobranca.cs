using Core.Logic.ConstantTypes;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Financeiro
{
    public class TipoCriterioCobranca
    {
        public int TipoCriterioCobrancaID { get; set; }
        public string Descricao { get; set; }
        public ETipoPessoa TipoPessoaValorID { get; set; }
        public ETipoFormacaoCriterio? TipoFormacaoCriterioValorID { get; set; }
    }
}
