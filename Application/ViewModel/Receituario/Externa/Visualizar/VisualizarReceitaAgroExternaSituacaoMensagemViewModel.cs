namespace Application.ViewModel.Receituario.Externa.Visualizar
{
    using Domain.Logic.Entities.Cadastro;
    public class VisualizarReceitaAgroExternaSituacaoMensagemViewModel
    {
        public int ReceitaAgroExternaSituacaoMensagemID { get; set; }
        public int ReceitaAgroExternaSituacaoID { get; set; }
        public int MensagemValidacaoID { get; set; }
        public int? ReceitaAgroExternaRecomendacaoTecnicaID { get; set; }
        public string Mensagem { get; set; }
        public EGrupoMensagemValidacao GrupoMensagemValorID { get; set; }
    }
}
