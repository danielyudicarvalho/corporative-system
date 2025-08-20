namespace Domain.Logic.Services.Fiscalizacao.Auto
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    public partial class AutoInfracaoService
    {
        public AutoInfracao ComplementarDefesa(AutoInfracaoComplementacao complementacao, UsuarioLogado usuarioLogado)
        {
            var auto = ObterPorID(complementacao.AutoInfracaoID);

            if (!auto.EhValido) return auto;

            auto.ComplementarDefesa(complementacao, usuarioLogado.UsuarioID);

            if (!auto.EhValido) return auto;

            if (_repository.Atualizar(auto))
                auto.AdicionarMensagemDeSucesso("Complementação informada com sucesso!");
            else
                auto.AdicionarQuebraDeRegra("Não foi possível informar a complementação!");

            return auto;

        }

        public AutoInfracao CancelarComplementacao(int autoInfracaoID, int autoInfracaoComplementacaoID, UsuarioLogado usuarioLogado)
        {
            var auto = ObterPorID(autoInfracaoID);

            if (!auto.EhValido) return auto;

            auto.CancelarComplementacao(autoInfracaoComplementacaoID, usuarioLogado.UsuarioID);

            if (!auto.EhValido) return auto;

            if (_repository.Atualizar(auto))
                auto.AdicionarMensagemDeSucesso("Complementação cancelada com sucesso!");
            else
                auto.AdicionarQuebraDeRegra("Não foi possível cancelar a complementação!");

            return auto;
        }

    }
}
