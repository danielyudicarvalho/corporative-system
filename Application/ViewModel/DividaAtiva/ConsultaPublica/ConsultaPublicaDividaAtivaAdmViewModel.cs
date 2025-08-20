using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Application.ViewModel.DividaAtiva.Visualizar;
using Commons.Util;

namespace Application.ViewModel.DividaAtiva.ConsultaPublica
{
    public class ConsultaPublicaDividaAtivaAdmViewModel : BaseViewModel
    {

        [Display(Name = "Verificação de segurança:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Número do Protocolo:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "CPF/CNPJ Interessado/Autuado:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string CpfCnpjInteressado { get; set; }

        public VisualizarDividaAtivaViewModel DividaAtiva { get; set; }

        public void EstadoValidoConsulta()
        {
            ValidarCaptcha(ValorCaptcha);
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(NumeroProtocolo.RemoveMascara()))
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>Número do Protocolo</strong>!");
        }

        public void EstadoValidoConsultaDetalhada()
        {
            EstadoValidoConsulta();
            if (!EhValido) return;

            if (string.IsNullOrWhiteSpace(CpfCnpjInteressado.RemoveMascara()))
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>CPF/CNPJ do Autuado</strong>!");
        }

    }
}
