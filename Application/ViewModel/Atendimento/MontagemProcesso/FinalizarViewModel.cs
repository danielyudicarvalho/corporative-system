namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Cadastro.Pessoa.Fisica.Visualizar;
    using Cadastro.Pessoa.Juridica.Visualizar;

    public class FinalizarViewModel 
    {
        public FinalizarViewModel() { }
                        
        public int ProcessoID { get; set; }
        public Domain.Logic.Entities.Atendimento.Solicitacao Solicitacao { get; set; }
        
        // informações cadastrais
        public VisualizarPessoaJuridicaViewModel PessoaJuridicaViewModel { get; set; }
        public VisualizarPessoaFisicaViewModel PessoaFisicaViewModel { get; set; }

        // informacoes complementares
        public MontagemPessoaFisicaViewModel MontagemPessoaFisicaViewModel { get; set; }
        public MontagemPessoaJuridicaViewModel MontagemPessoaJuridicaViewModel { get; set; }        
    }
}