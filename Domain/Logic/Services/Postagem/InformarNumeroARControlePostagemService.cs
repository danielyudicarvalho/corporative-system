namespace Domain.Logic.Services.Postagem
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Postagem;
    using static System.DateTime;

    public partial class ControlePostagemService
    {
        public ControlePostagem InformarNumeroAR(ControlePostagem controlePostagem, UsuarioLogado usuarioLogado)
        {
            controlePostagem.AtribuirUsuarioEDataCadastroAR(Now, usuarioLogado.UsuarioID);
            controlePostagem.EstadoValido();
            if (!controlePostagem.EhValido) return controlePostagem;

            controlePostagem = VerificaSeNumeroARJaFoiUtilizado(controlePostagem);
            if (!controlePostagem.EhValido) return controlePostagem;

            controlePostagem.EhValido = _repository.Inserir(controlePostagem);
            controlePostagem.AdicionarMensagem(controlePostagem.EhValido ? $"Número do AR: {controlePostagem.NumeroAR} informado com sucesso!" : "Não foi possível informar o Número do AR!", controlePostagem.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return controlePostagem;
        }

        private ControlePostagem VerificaSeNumeroARJaFoiUtilizado(ControlePostagem controlePostagem)
        {
            if (!_repository.NumeroARJaFoiUtilizado(controlePostagem.NumeroAR)) return controlePostagem;

            controlePostagem.AdicionarQuebraDeRegra($"O Número do AR {controlePostagem.Numero} já foi utilizado!");
            return controlePostagem;
        }
    }
}