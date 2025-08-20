namespace Application.ViewModel.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations;
    using Base;

    public class NovoProcessoAdmTipoPublicacaoViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Tipo Publicação:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? TipoPublicacaoProcessoAdmID { get; set; }

        public void EstadoValidoAssociar()
        {
            if (ProcessoAdministrativoID == 0)
                AdicionarQuebraDeRegra("Informe o processo administrativo!");

            if (!TipoPublicacaoProcessoAdmID.HasValue || TipoPublicacaoProcessoAdmID <= 0)
                AdicionarQuebraDeRegra("Informe o tipo da publicação!");
        }
    }
}