using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Financeiro
{
    using Application.ViewModel.Base;

    public class TipoCriterioCobrancaViewModel : BaseViewModel
    {
        public int TipoCriterioCobrancaID { get; set; }
        public string Descricao { get; set; }
        public ETipoPessoa TipoPessoaValorID { get; set; }
        public ETipoFormacaoCriterio? TipoFormacaoCriterioValorID { get; set; }
    }
}