namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal.Colaborador;
    public partial class ColaboradorService
    {
        public Colaborador ObterParaEditar(int colaboradorID)
        {
            var colaborador = ObterPorID(colaboradorID);
            if (!colaborador.EhValido) return colaborador;

            colaborador.VerificaSePodeEditar();
            return colaborador;
        }

        public Colaborador Editar(Colaborador colaboradorTela, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorTela.ColaboradorID);

            if (!colaborador.EhValido) return colaborador;

            colaboradorTela = ObterCargo(colaboradorTela);
            colaborador.Editar(colaboradorTela, usuarioLogado.UsuarioID);
            colaborador.EstadoValidoEdicao();
            if (!colaborador.EhValido) return colaborador;

            colaborador = VerificaSeMatriculaJaFoiUtilizada(colaborador);
            if (!colaborador.EhValido) return colaborador;


            colaborador.AdicionarMensagem($"Colaborador {colaborador.PessoaFisica.Nome} atualizado com sucesso!", ETipoMensagem.SUCESSO);

            return Atulizar(colaborador);
        }

        private Colaborador Atulizar(Colaborador colaborador)
        {
            if (colaborador.EhValido && _repository.Atualizar(colaborador)) return colaborador;

            colaborador.LimparMensagem(ETipoMensagem.SUCESSO);
            colaborador.AdicionarQuebraDeRegra($"Não foi possível atualizar o colaborador {colaborador.PessoaFisica.Nome}!");

            return colaborador;
        }
    }
}