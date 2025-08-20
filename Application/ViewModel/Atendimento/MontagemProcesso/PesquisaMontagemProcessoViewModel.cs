namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Administracao.Servico;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Atendimento;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class PesquisaMontagemProcessoViewModel : BaseViewModel
    {
        [Display(Name = "CPF/CNPJ:"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "Número do Registro:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Serviço:")]
        public int? ServicoID { get; set; }
        public List<ServicoViewModel> Servicos { get; set; } = new List<ServicoViewModel>();

        [Display(Name = "A Solicitação Pertence ao SECAIE?")]
        public EBoleano? EhSecai { get; set; }

        [Display(Name = "Usuário Montagem:")]
        public int? UsuarioMontagemID { get; set; }

        public IQueryable<Solicitacao> Solicitacoes { get; set; }
    }
}