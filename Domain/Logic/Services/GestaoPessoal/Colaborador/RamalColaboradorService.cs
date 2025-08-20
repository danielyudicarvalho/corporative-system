namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.GestaoPessoal.Colaborador;
    public partial class ColaboradorService
    {
        public Colaborador InserirRamal(int colaboradorID, ColaboradorAreaLotacaoRamal ramal, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);

            if (!colaborador.EhValido) return colaborador;

            colaborador.AdicionarRamal(ramal,usuarioLogado.UsuarioID);

            VerificaSeRamaisJaEstaoEmUsoNasAreas(colaborador);

            if (!colaborador.EhValido) return colaborador;

            colaborador.AdicionarMensagem($"Ramal {ramal.Ramal} cadastrado com sucesso!",ETipoMensagem.SUCESSO);

            return Atulizar(colaborador);
        }
        public Colaborador CancelarRamal(int colaboradorID, ColaboradorAreaLotacaoRamal ramal, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);

            if (!colaborador.EhValido) return colaborador;

            colaborador.CancelarRamal(ramal.PessoaAreaID??0,ramal.ColaboradorAreaLotacaoRamalID, usuarioLogado.UsuarioID);

            if (!colaborador.EhValido) return colaborador;

            colaborador.AdicionarMensagem("Ramal removido com sucesso!", ETipoMensagem.SUCESSO);

            return Atulizar(colaborador);
        }
    }
}