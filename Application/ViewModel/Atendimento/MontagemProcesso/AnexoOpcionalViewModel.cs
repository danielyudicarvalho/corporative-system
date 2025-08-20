using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Atendimento;

namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    public class AnexoOpcionalViewModel
    {
        public AnexoOpcionalViewModel()
        {
            Anexos = new List<AnexoProcesso>();
        }

        [Display(Name = "Descrição do Anexo:")]
        [StringLength(2000, ErrorMessage = "Máximo 2000 caracteres!")]
        public string DescricaoAnexoOpcional { get; set; }

        public List<AnexoProcesso> Anexos { get; set; }
    }
}