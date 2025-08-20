namespace Application.ViewModel.Processo.AutoInfracao
{
    using Base;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations;

    public class AlterarTipoProcessoAIViewModel : BaseViewModel
    {
        public int ProcessoAutoInfracaoID { get; set; }

        [Display(Name = "Tipo do Processo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }
    }
}