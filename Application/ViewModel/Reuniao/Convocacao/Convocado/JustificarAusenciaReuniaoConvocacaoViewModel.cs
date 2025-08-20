namespace Application.ViewModel.Reuniao.Convocacao.Convocado
{
    using System.Web.Mvc;
    using System.ComponentModel.DataAnnotations;
    using System;
    using Cadastro.Arquivo.Anexo;
    using Base;
    public class JustificarAusenciaReuniaoConvocacaoViewModel : BaseViewModel
    {
        public Guid Id { get; set; }

        [AllowHtml]
        [Display(Name = "Justificativa")]
        [Required(ErrorMessage = "Informa a justificativa da ausência!")]
        public string Justificativa { get; set; }
        public NovoAnexoViewModel Anexo { get; set; }
    }
}
