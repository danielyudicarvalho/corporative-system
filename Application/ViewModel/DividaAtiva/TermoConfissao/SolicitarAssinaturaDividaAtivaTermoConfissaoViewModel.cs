namespace Application.ViewModel.DividaAtiva.TermoConfissao
{
    using Autenticacao.Usuario;
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using GestaoPessoal.Colaborador;
    using System.Web.Mvc;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class SolicitarAssinaturaDividaAtivaTermoConfissaoViewModel : BaseViewModel
    {
        public string Numero { get; set; }
        public bool DevedorEhEmpresa { get; set; }

        [Display(Name = "Visualizar Devedor:")]
        public int PessoaInteressadoID { get; set; }

        [Display(Name = "Termo de Confissão:")]
        public int DividaAtivaTermoConfissaoID { get; set; }

        [Display(Name = "CPF/CNPJ Devedor:")]
        public string CpfCnpjInteressado { get; set; }

        [Display(Name = "Nome Devedor:")]
        public string NomeInteressado { get; set; }

        [Display(Name = "Representante do CREA:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ColaboradorID { get; set; }
        public List<ColaboradorViewModel> Colaboradores { get; set; } = new List<ColaboradorViewModel>();

        [Display(Name = "Representante Legal:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioRepresentanteLegalID { get; set; }
        public List<SelectListItem> Representantes { get; set; } = new List<SelectListItem>();


        [Display(Name = "Identificação do Representante Legal:")]
        [MaxLength(50,ErrorMessage = "Máximo 50 caractéres!")]
        public string IdentificacaoRepresentanteLegal { get; set; }

        [Display(Name = "Próprio devedor vai assinar?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? ProprioDevedorVaiAssinar { get; set; }

        [Display(Name = "Primeira Testemunha:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioPrimeiraTestemunhaID { get; set; }
        public List<UsuarioViewModel> UsuariosPrimeiraTestemunha { get; set; } = new List<UsuarioViewModel>();

        [Display(Name = "Segunda Testemunha:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioSegundaTestemunhaID { get; set; }
        public List<UsuarioViewModel> UsuariosSegundaTestemunha { get; set; } = new List<UsuarioViewModel>();

        public NovoAnexoViewModel Anexo { get; set; }

        public void EstadoValidoGerarTermoPdf()
        {
            if (DividaAtivaTermoConfissaoID > 0 && ColaboradorID.HasValue && UsuarioPrimeiraTestemunhaID.HasValue && UsuarioSegundaTestemunhaID.HasValue && (!DevedorEhEmpresa || UsuarioRepresentanteLegalID.HasValue)) return;

            AdicionarQuebraDeRegra("Para gerar o pdf do Termo de Confissão é necessário que todos os campos sejam preenchidos!");
        }
    }
}