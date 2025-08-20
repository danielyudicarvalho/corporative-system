namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal.Colaborador;

    public partial class ColaboradorService
    {
        public Colaborador Ativar(int colaboradorID, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);
            if (!colaborador.EhValido) return colaborador;

            colaborador.Ativar(usuarioLogado.UsuarioID);
            if (!colaborador.EhValido) return colaborador;

            colaborador.EhValido = _repository.Atualizar(colaborador);
            colaborador.AdicionarMensagem(colaborador.EhValido ? $"Colaborador {colaborador.PessoaFisica.Nome} ativado com sucesso!" : $"Não foi possível ativar o colaborador {colaborador.PessoaFisica.Nome}!", colaborador.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return colaborador;
        }
    }
}