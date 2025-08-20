using System;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.Postagem
{
    public class RelatorioPostagemAutoInfracaoViewModel
    {
        [Display(Name = "Data da Postagem:"), Required(ErrorMessage = "Informe a Data da Postagem!")]
        public DateTime? DataPostagem { get; set; }
    }
}
