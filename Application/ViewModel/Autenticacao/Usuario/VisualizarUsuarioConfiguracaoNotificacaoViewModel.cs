namespace Application.ViewModel.Autenticacao.Usuario
{
    using Domain.Logic.ConstantTypes.Administracao;
    using System;

    public class VisualizarUsuarioConfiguracaoNotificacaoViewModel
    {
        public ETipoConfiguracaoNotificacao TipoValorID { get; set; }
        public bool ReceberNotificacaoEmail { get; set; }
        public bool ReceberNotificacaoSistema { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}