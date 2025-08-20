using System.ComponentModel.DataAnnotations;

namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    public class ProprietarioViewModel
    {
        public ProprietarioViewModel()
        {
            AbasMenuInserirViewModel = new AbasMenuInserirViewModel() { EAbasFichaVisitaAtual = EAbasFichaVisita.DadosProprietario };
            SalvarConcluir = ESalvarConcluir.Salvar;
        }

        public AbasMenuInserirViewModel AbasMenuInserirViewModel { get; set; } // AbasMenuInserirViewModel = new AbasMenuInserirViewModel() { EAbasFichaVisitaAtual = EAbasFichaVisita.Responsavel };
        public int FichaVisitaID { get; set; }
        public ESalvarConcluir SalvarConcluir { get; set; }

        public int? PessoaProprietarioID { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        [StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpjProprietario { get; set; }

        [Display(Name = "Nome/Razão do Proprietário:")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string NomeProprietario { get; set; }

        [Display(Name = "E-mail:")]
        [StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        [EmailAddress(ErrorMessage = "Por favor, insira um e-mail com formato válido!")]
        public string Email { get; set; }

        [Display(Name = "Nº Caixa Postal:")]
        [StringLength(10, ErrorMessage = "Máximo 10 caracteres!")]
        public string CaixaPostalProprietario { get; set; }

        [Display(Name = "CEP Caixa Postal:")]
        [StringLength(9, ErrorMessage = "Máximo 9 caracteres!")]
        public string CepCaixaPostalProprietario { get; set; }

        private TelefoneFichaViewModel telefoneFichaViewModel;
        public TelefoneFichaViewModel TelefoneFichaViewModel
        {
            get { return telefoneFichaViewModel ?? (telefoneFichaViewModel = new TelefoneFichaViewModel()); }
            set { telefoneFichaViewModel = value; }
        }

        private EnderecoFiscalizacaoViewModel enderecoFichaVisitaViewModel;
        public EnderecoFiscalizacaoViewModel EnderecoFiscalizacaoViewModel
        {
            get { return enderecoFichaVisitaViewModel ?? (enderecoFichaVisitaViewModel = new EnderecoFiscalizacaoViewModel()); }
            set { enderecoFichaVisitaViewModel = value; }
        }
    }
}
