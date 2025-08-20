using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Anuidade.Profissional;
using Application.ViewModel.Anuidade.Profissional.Visualizar;
using Application.ViewModel.Cadastro.ProfissionalSistema;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Anuidade.Cobranca.Gerar
{
    public class ResultadoConsultaProfissionalViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }
        public EUF UFRegistroID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Cpf:")]
        public string Cpf { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProfissionalSistema SituacaoProfissionalValorID { get; set; }

        public IEnumerable<ProfissionalTituloVisualizacaoViewModel> TitulosValidos { get; set; } = new List<ProfissionalTituloVisualizacaoViewModel>();

        //public List<AnuidadeProfissionalViewModel> AnuidadesProfissionalValidas { get; set; } = new  List<AnuidadeProfissionalViewModel>();
        public List<VisualizarAnuidadeProfissionalViewModel> AnuidadesProfissionalValidas { get; set; } = new List<VisualizarAnuidadeProfissionalViewModel>();
    }
}
