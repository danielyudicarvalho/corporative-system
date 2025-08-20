namespace Application.ViewModel.Cadastro.ProfissionalSistema
{
    using Domain.Logic.ConstantTypes;
    using Manutencao;
    using System.ComponentModel.DataAnnotations;

    public class InativaProfissionalSistemaViewModel : ConsultaProfissionalSistemaViewModel
    {
        public int ProfissionalSistemaID { get; set; }
        public string ProfissionalNome { get; set; }

        [Display(Name = "Motivo:"), Required(ErrorMessage = "Informe o Motivo!")]
        public EMotivoSituacaoProfissionalSistemaInativacaoManutencao Motivo { get; set; }
    }
}