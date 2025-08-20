using System.Collections.Generic;
using Application.ViewModel.Base;
using Application.ViewModel.Cadastro;
using Application.ViewModel.Cadastro.ProfissionalSistema;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Application.ViewModel.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidadeViewModel: BaseViewModel
    {
        public SolicitacaoBaixaAnuidadeViewModel()
        {
            Parcelas = new List<SolicitacaoBaixaAnuidadeParcelaViewModel>();
            Anexos = new List<Anexo>();
            Anos = new List<SolicitacaoBaixaAnuidadeAnoViewModel>();
        }

        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public int? SolicitacaoBaixaAnuidadeOrigemID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidade SituacaoValorID { get; set; }
        public EConselhoRegional? ConselhoRegionalID { get; set; }
        public long? ProtocoloID { get; set; }
        public string Justificativa { get; set; }
        public int? TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public bool PodeInformarPagamentoDeParcela { get; set; }
        public bool PodeDeferirIndeferirPagamentoDeParcela { get; set; }

        public ProfissionalSistemaViewModel ProfissionalSistema { get; set; }
        public SolicitacaoBaixaAnuidadeViewModel SolicitacaoBaixaAnuidadeOrigem { get; set; }
        public ProtocoloViewModel Protocolo { get; set; }

        public List<SolicitacaoBaixaAnuidadeParcelaViewModel> ParcelasValidas { get; set; }
        public List<SolicitacaoBaixaAnuidadeParcelaViewModel> Parcelas { get; set; }
        public List<SolicitacaoBaixaAnuidadeAnoViewModel> Anos { get; set; }
        public List<Anexo> Anexos { get; set; }
    }
}