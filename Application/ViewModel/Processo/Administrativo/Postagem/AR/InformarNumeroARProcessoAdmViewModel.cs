namespace Application.ViewModel.Processo.Administrativo.Postagem.AR
{
    using Base;
    using Cadastro.Componentes.Endereco;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class InformarNumeroARProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdmPostagemID { get; set; }

        [Display(Name = "Número Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Mão Própria?")]
        public bool MaoPropria { get; set; }

        [Display(Name = "Número AR:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string NumeroAR { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        public List<VisualizarEnderecoViewModel> Enderecos { get; set; } = new List<VisualizarEnderecoViewModel>();

        public EnderecoViewModel Endereco
        {
            get { return endereco ?? (endereco = new EnderecoViewModel()); }
            set { endereco = value; }
        }
        private EnderecoViewModel endereco;
    }
}