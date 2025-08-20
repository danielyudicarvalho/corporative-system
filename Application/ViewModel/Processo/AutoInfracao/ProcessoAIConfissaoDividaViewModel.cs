namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administrativo.Documento;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ProcessoAIConfissaoDividaViewModel
    {
        public ProcessoAIConfissaoDividaViewModel()
        {
            Parcelas = new List<ProcessoAIConfissaoDividaParcelaViewModel>();
        }

        public int ProcessoAIConfissaoDividaID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int ProcessoAdmDocumentoID { get; set; }
        public int QuantidadeParcela { get; set; }
        public int TotalParcelaPaga { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataGeracao { get; set; }
        public ESituacaoProcessoAIConfissaoDivida SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        //public ProcessoAutoInfracaoViewModel ProcessoAutoInfracao { get; set; }
        public ProcessoAdmDocumentoViewModel ProcessoAdmDocumento { get; set; }

        public List<ProcessoAIConfissaoDividaParcelaViewModel> Parcelas { get; set; }

        public List<ProcessoAIConfissaoDividaParcelaViewModel> ParcelasComSituacao(ESituacaoProcessoAIConfissaoDivida situacao) => Parcelas.Where(x => x.SituacaoValorID == situacao).ToList();
    }
}