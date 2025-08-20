using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.Entities.Cadastro.Curriculo;

namespace Application.ViewModel.Cadastro.Curriculo.Inserir
{
    public class CurriculoViewModel
    {
        public CurriculoViewModel()
        {
            UrlsCurriculo = new List<UrlCurriculo>();
            CursosCurriculo = new List<CursoCurriculo>();
            IdiomasCurriculo = new List<IdiomaCurriculo>();

            EnderecoIDSelecionados = new List<int>();
            TelefoneIDSelecionados = new List<int>();
        }
        
        [Display(Name = "Profissional do Sistema:")]
        public Domain.Logic.Entities.Cadastro.PF.Profissional.ProfissionalSistema ProfissionalSistema { get; set; }
        
        [Display(Name = "Endereco:")]
        public List<int> EnderecoIDSelecionados { get; set; }

        [Display(Name = "Telefone:")]
        public List<int> TelefoneIDSelecionados { get; set; }

        [Display(Name = "Experiência Profissional:")]
        public string ExperienciaProfissional { get; set; }

        [Display(Name = "Escreva uma apresentação aos possíveis interessados em seu currículo:")]
        public string ApresentacaoPossiveisInteressados { get; set; }
                
        public bool AutorizadoDivulgacao { get; set; }

        public List<UrlCurriculo> UrlsCurriculo { get; set; }
        public List<IdiomaCurriculo> IdiomasCurriculo { get; set; }
        public List<CursoCurriculo> CursosCurriculo { get; set; }
    }
}