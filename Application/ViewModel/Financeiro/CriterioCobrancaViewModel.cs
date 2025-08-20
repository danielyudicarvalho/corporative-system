using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModel.Financeiro
{
    public class CriterioCobrancaViewModel
    {
        public int CriterioCobrancaID { get; set; }
        public int? NaturezaFinanceiraID { get; set; } // se estiver null, sua natureza estará na faixa criterio cobranca
        public int TipoCriterioCobrancaID { get; set; }
        public ECobranca? CobrancaValorID { get; set; }
        public decimal? Valor { get; set; }
        public decimal? ValorComDesconto { get; set; }
        public int QuantidadeMaximaParcelamento { get; set; }
        public decimal ValorMinimoParcela { get; set; }
        public string TabelaFaixaReferencia { get; set; }
        public string CampoRetornoFaixaReferencia { get; set; }
        public string CampoPrimaryKeyFaixaReferencia { get; set; }
        public int AnoReferencia { get; set; }
        public int QuantidadeDiasAVencer { get; set; }
        public bool ValorMutavel { get; set; }
        public bool PermiteBoletoManual { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public List<FaixaCriterioCobrancaViewModel> Faixas { get; set; } = new List<FaixaCriterioCobrancaViewModel>();
    }
}
