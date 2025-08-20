namespace Application.ViewModel.Fiscalizacao.Denuncia
{
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;

    public class ConsultaPublicaDenunciaFiscalizacaoViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Informe o número da figura acima!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Cpf do Denunciante:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CPFDenunciante { get; set; }

        public DenunciaFiscalizacao Denuncia { get; set; }
        public bool HistoricoTemFiscal => Denuncia != null && Denuncia.Historico.Any(h => h.FiscalPessoaID.HasValue);
        public bool HistoricoTemSituacaoArquivado => Denuncia != null && Denuncia.Historico.Any(h => h.SituacaoValorID == ESituacaoDenuncia.ARQUIVADO);
    }
}