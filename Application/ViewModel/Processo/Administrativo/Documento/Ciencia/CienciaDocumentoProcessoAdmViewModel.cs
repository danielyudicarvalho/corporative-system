namespace Application.ViewModel.Processo.Administrativo.Documento.Ciencia
{
    using Base;
    using Manutencao.Documento;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class CienciaDocumentoProcessoAdmViewModel : BaseViewModel
    {
        public ConsultaDocumentoCienciaViewModel ConsultaCienciaJaRealizada { get; set; }

        [Display(Name = "Senha:"), Required(ErrorMessage = "Obrigatório informar a senha!")]
        public string Senha { get; set; }

        public List<int> CienciasPorUsuario { get; set; } = new List<int>();
        public List<int> CienciasPorAreas { get; set; } = new List<int>();
        public List<ProcessoAdmDocumentoCienciaViewModel> Ciencias { get; set; } = new List<ProcessoAdmDocumentoCienciaViewModel>();

        public void EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Senha))
                AdicionarQuebraDeRegra("Obrigatório informar a Senha!");

            if (!CienciasPorUsuario.Any() && !CienciasPorAreas.Any())
                AdicionarQuebraDeRegra("Informe ao menos um Documento!");
        }
    }
}