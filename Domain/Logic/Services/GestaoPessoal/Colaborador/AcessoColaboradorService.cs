namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;
    partial class ColaboradorService
    {

        public Colaborador ConcederAcesso(ColaboradorAcessoForaExpediente acesso, UsuarioLogado usuarioLogado) 
        {
            var colaborador = ObterPorID(acesso.ColaboradorID);

            if(!colaborador.EhValido) return colaborador;

            colaborador.ConcederAcesso(acesso.DataInicio,acesso.DataFinal,usuarioLogado.UsuarioID);

            if (!colaborador.EhValido) return colaborador;

            if (_repository.Atualizar(colaborador))
                colaborador.AdicionarMensagemDeSucesso("Acesso cadastrado com sucesso!");
            else
                colaborador.AdicionarQuebraDeRegra("Não foi possível cadastrar o acesso!");

            return colaborador;
        }       

        public Colaborador CancelarAcesso(int colaboradorID, int colaboradorAcessoForaExpedienteID, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);

            if (!colaborador.EhValido) return colaborador;

            colaborador.CancelarAcesso(colaboradorAcessoForaExpedienteID, usuarioLogado.UsuarioID);

            if (!colaborador.EhValido) return colaborador;

            if (_repository.Atualizar(colaborador))
                colaborador.AdicionarMensagemDeSucesso("Acesso cancelado com sucesso!");
            else
                colaborador.AdicionarQuebraDeRegra("Não foi possível cancelar o acesso!");

            return colaborador;
        }

    }
}
