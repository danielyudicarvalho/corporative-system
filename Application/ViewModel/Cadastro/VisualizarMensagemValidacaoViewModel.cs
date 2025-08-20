namespace Application.ViewModel.Cadastro
{
    using Domain.Logic.Entities.Cadastro;

    public class VisualizarMensagemValidacaoViewModel
    {
        public int MensagemValidacaoID { get; set; }
        public string Mensagem { get; set; }
        public EGrupoMensagemValidacao GrupoMensagemValorID { get; set; }
    }
}