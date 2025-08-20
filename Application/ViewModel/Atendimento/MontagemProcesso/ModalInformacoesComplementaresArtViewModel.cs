namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Domain.Logic.ConstantTypes.Atendimento;
    using System.Linq;

    public class ModalInformacoesComplementaresArtViewModel
    {
        public int SolicitacaoID { get; set; }
        public EServicoPF ServicoID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string MetodoPesquisa => new[]
        {
            EServicoPF.Baixa_de_ART,
            EServicoPF.Baixa_de_ART_com_Registro_de_Atestado,
            EServicoPF.Cancelamento_de_ART,
            EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago
        }.Contains(ServicoID) ? "PesquisarArtAtivas" : EServicoPF.Registro_de_Atestado == ServicoID ? "PesquisarArtBaixadas" : "PesquisarArtConcluidasAposteriori";
        public bool EhFuncionarioCrea { get; set; }
    }
}