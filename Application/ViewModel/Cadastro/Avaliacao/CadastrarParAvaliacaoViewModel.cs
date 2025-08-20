namespace Application.ViewModel.Cadastro.Avaliacao
{
    using Administracao;
    using Base;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Avaliacao;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class CadastrarParAvaliacaoViewModel : BaseViewModel
    {
        public CadastrarParAvaliacaoViewModel()
        {
            Avaliadores = new List<SelectListItem>();
            Usuarios = new List<Usuario>();
            PessoaAvaliadoID = new List<int>();
            Avaliados = new List<AvaliacaoPessoa>();
            Areas = new List<AreaViewModel>();
        }

        public int AvaliacaoID { get; set; }
        public Avaliacao Avaliacao { get; set; }
        public List<int> PessoaAvaliadoID { get; set; }
        public IEnumerable<AvaliacaoPessoa> Avaliados { get; set; }
        public bool EhEdicao { get; set; }

        [Display(Name = "Avaliador:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? PessoaAvaliadorID { get; set; }
        public IEnumerable<SelectListItem> Avaliadores { get; set; }

        [Display(Name = "Cargo:")]
        public ECargo? CargoID { get; set; }

        [Display(Name = "Area:")]
        public int? AreaID { get; set; }
        public List<AreaViewModel> Areas { get; set; }

        [Display(Name = "CPF/Nome/E-mail:")]
        public string CpfNomeEmail { get; set; }

        public IEnumerable<Usuario> Usuarios { get; set; }
    }
}