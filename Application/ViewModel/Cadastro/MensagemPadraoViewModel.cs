namespace Application.ViewModel.Cadastro
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;

    public class MensagemPadraoViewModel : BaseViewModel
    {
        public int MensagemPadraoID { get; set; }
        public string Mensagem { get; set; }
        public int QuantidadeDeArgumentos { get; set; }
        public ETipoMensagemPadrao TipoMensagemPadraoValorID { get; set; }
        public bool EhHtml { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string Titulo { get; set; }
        public string MensagemFormatada { get; set; }
    }
}