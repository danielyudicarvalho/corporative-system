namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Base;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System;
    using System.ComponentModel.DataAnnotations;

    [Serializable]
    public class ResponsavelFichaVisitaViewModel : BaseViewModel
    {
        public int FichaVisitaID { get; set; }

        public ResponsavelFichaVisita Responsavel { get; set; }

        public int ResponsavelFichaVisitaID { get; set; }

        [Display(Name = "Observação:"), Required(ErrorMessage = "Campo Obrigatório!"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string ObservacaoEndereco { get; set; }
    }
}