namespace Application.ViewModel.Processo.Administrativo.ConsultaPublica.Documento
{
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class ConsultaPublicaValidarDocumentoProcessoAdmViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Verificação de segurança:")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "Código Verificador:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string CodigoVerificador { get; set; }

        public byte[] Pdf { get; set; }

        public void EstadoValidoValidarDocumento()
        {
            ValidarCaptcha(ValorCaptcha);
            if (string.IsNullOrWhiteSpace(CodigoVerificador))
                AdicionarQuebraDeRegra("Informe o código verificador!");
        }
    }
}