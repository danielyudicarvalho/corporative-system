namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using Commons.Util;
    using Domain.Logic.Entities.Administracao;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal.Colaborador;
    public partial class ColaboradorService
    {
        public Colaborador AtualizarInserirLotacao(int colaboradorID, PessoaArea pessoaArea, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);
            if (!colaborador.EhValido) return colaborador;

            colaborador.AtualizarInserirLotacao(pessoaArea,usuarioLogado.UsuarioID);
           
            if (!colaborador.EhValido) return colaborador;

            colaborador = VerificaSeRamaisJaEstaoEmUsoNasAreas(colaborador);

            if (!colaborador.EhValido) return colaborador;

            colaborador.AdicionarMensagem("Lotação cadastrada/alterada com sucesso!",ETipoMensagem.SUCESSO);

            return  Atulizar(colaborador);
        }

        public Colaborador FinalizarLotacao(int colaboradorID, int pessoaAreaID, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);
            if (!colaborador.EhValido) return colaborador;

            colaborador.FinalizarLotacao(pessoaAreaID, usuarioLogado.UsuarioID);

            if (!colaborador.EhValido) return colaborador;

            colaborador.AdicionarMensagem("Lotação finalizada com sucesso!", ETipoMensagem.SUCESSO);

            return Atulizar(colaborador);
        }

    }
}