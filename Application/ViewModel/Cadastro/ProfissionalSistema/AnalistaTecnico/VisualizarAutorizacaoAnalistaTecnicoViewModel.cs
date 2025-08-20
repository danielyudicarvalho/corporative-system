namespace Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico
{
    using System.Collections.Generic;
    using Base;
    using Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarAutorizacaoAnalistaTecnicoViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }
        public string Cpf { get; set; }
        public string Nome { get; set; }
        public string NumeroRegistro { get; set; }
        public string NumeroVisto { get; set; }

        [Display(Name = "RNP")]
        public string RegistroNacionalProfissional { get; set; }
        public EUF UFRegistroID { get; set; }

        [Display(Name = "Situação")]
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }

        [Display(Name = "Motivo")]
        public EMotivoSituacaoProfissionalSistema? MotivoSituacaoValorID { get; set; }

        [Display(Name = "Registro")]
        public string NumeroRegistroFormatado { get; set; }

        [Display(Name = "Profissional")]
        public string CpfNome { get; set; }

        public List<string> TitulosAtivos { get; set; } = new List<string>();
        public List<VisualizarProfissionalSistemaAnalistaTecnicoViewModel> AutorizacoesAnalistaTecnicos { get; set; } = new List<VisualizarProfissionalSistemaAnalistaTecnicoViewModel>();
    }
}
