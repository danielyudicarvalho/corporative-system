using Application.ViewModel.Cadastro.Arquivo.Anexo;

namespace Application.ViewModel.Fiscalizacao.Denuncia
{
    using System.Linq;
    using Base;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using Domain.Logic.ConstantTypes;

    public class VisualizarDenunciaFiscalizacaoViewModel : BaseViewModel
    {
        public AnexoViewModel AnexoViewModel { get; set; }

        private DenunciaFiscalizacao _denuncia;
        public DenunciaFiscalizacao Denuncia
        {
            get { return _denuncia; }
            set
            {
                _denuncia = value;
                AnexoViewModel = new AnexoViewModel { Anexos = value?.Anexos };
            }
        }

        public bool HistoricoTemFiscal => Denuncia != null && Denuncia.Historico.Any(h => h.FiscalPessoaID.HasValue);
        public bool HistoricoTemSituacaoArquivado => Denuncia != null && Denuncia.Historico.Any(h => h.SituacaoValorID == ESituacaoDenuncia.ARQUIVADO);
    }
}