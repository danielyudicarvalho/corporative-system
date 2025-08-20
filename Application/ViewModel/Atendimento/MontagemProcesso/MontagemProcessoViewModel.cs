namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Base;
    using Cadastro.Pessoa.Fisica.Visualizar;
    using Cadastro.Pessoa.Juridica.Visualizar;

    public enum EAbaMontagemProcesso
    {
        Informações_Cadastrais = 1,
        Anexos_da_Solicitação = 2,
        Anexos_Opcionais = 3,
        Informações_Complementares = 4,
        Instâncias = 5
    }

    public class MontagemProcessoViewModel : BaseViewModel
    {
        public MontagemProcessoViewModel()
        {
            ModalInformacoesComplementaresTituloViewModel = new ModalInformacoesComplementaresTituloViewModel();
        }

        public Domain.Logic.Entities.Atendimento.Solicitacao Solicitacao { get; set; }
        
        public int AbaAtual { get; set; }
        public int ProcessoID { get; set; }

        public VisualizarPessoaJuridicaViewModel PessoaJuridicaViewModel { get; set; }
        public VisualizarPessoaFisicaViewModel PessoaFisicaViewModel { get; set; }
        public AnexoOpcionalViewModel AnexoOpcionalViewModel { get; set; }
        public MontagemPessoaJuridicaViewModel MontagemPessoaJuridicaViewModel { get; set; }
        public ModalInformacoesComplementaresTituloViewModel ModalInformacoesComplementaresTituloViewModel { get; set; }
        public InstanciasViewModel InstanciasViewModel { get; set; }

        private MontagemPessoaFisicaViewModel montagemPessoaFisicaViewModel; //{ get; set; }
        public MontagemPessoaFisicaViewModel MontagemPessoaFisicaViewModel
        {
            get { return montagemPessoaFisicaViewModel ?? (montagemPessoaFisicaViewModel = new MontagemPessoaFisicaViewModel()); }
            set { montagemPessoaFisicaViewModel = value; }
        }
    }
}