namespace Domain.Logic.Services.GestaoPessoal.Colaborador
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    partial class ColaboradorService
    {

        public Colaborador InserirAfastamento(ColaboradorAfastamento afastamento, UsuarioLogado usuarioLogado) 
        {
            var colaborador = ObterPorID(afastamento.ColaboradorID);

            if(!colaborador.EhValido) return colaborador;

            colaborador.AdicionarAfastamento(new ColaboradorAfastamento(afastamento.TipoAfastamentoColaboradorID,afastamento.DataInicio,afastamento.DataPrevisaoTermino,usuarioLogado.UsuarioID), usuarioLogado.UsuarioID);

            if (!colaborador.EhValido) return colaborador;

            if (_repository.Atualizar(colaborador))
                colaborador.AdicionarMensagemDeSucesso("Afastamento cadastrado com sucesso!");
            else
                colaborador.AdicionarQuebraDeRegra("Não foi possível cadastrar o afastamento!");

            return colaborador;
        }

        public Colaborador FinalizarAfastamento(int colaboradorID, int colaboradorAfastamentoID, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);

            if (!colaborador.EhValido) return colaborador;

            colaborador.FinalizarAfastamento(colaboradorAfastamentoID, usuarioLogado.UsuarioID);

            if (!colaborador.EhValido) return colaborador;

            if (_repository.Atualizar(colaborador))
                colaborador.AdicionarMensagemDeSucesso("Afastamento finalizado com sucesso!");
            else
                colaborador.AdicionarQuebraDeRegra("Não foi possível finalizar o afastamento!");


            return colaborador;
        }

        public Colaborador CancelarAfastamento(int colaboradorID, int colaboradorAfastamentoID, UsuarioLogado usuarioLogado)
        {
            var colaborador = ObterPorID(colaboradorID);

            if (!colaborador.EhValido) return colaborador;

            colaborador.CancelarAfastamento(colaboradorAfastamentoID, usuarioLogado.UsuarioID);

            if (!colaborador.EhValido) return colaborador;

            if (_repository.Atualizar(colaborador))
                colaborador.AdicionarMensagemDeSucesso("Afastamento cancelado com sucesso!");
            else
                colaborador.AdicionarQuebraDeRegra("Não foi possível cancelar o afastamento!");

            return colaborador;
        }

    }
}
