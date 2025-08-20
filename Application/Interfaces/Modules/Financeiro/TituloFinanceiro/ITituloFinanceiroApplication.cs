namespace Application.Interfaces.Modules.Financeiro.TituloFinanceiro
{
    using Architecture;
    using Domain.Logic.Entities.Financeiro;
    using System.Linq;
    using System.Collections.Generic;
    using Application.ViewModel.Financeiro.TitulosReceber.Visualizar;
    using Application.ViewModel.Financeiro.TitulosReceber;
    using Domain.Logic.Entities.Autenticacao;

    public interface ITituloFinanceiroApplication : IBaseApplication<Titulo>
    {
        void ObterPorID(int tituloID);
        IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null);
        IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null);
        bool InserirEmLote(IList<Titulo> titulos);
        VisualizarTituloFinanceiroViewModel ObterParaVisualizar(int tituloID);
        TituloManualViewModel MontarTituloManual(TituloManualViewModel viewModel, UsuarioLogado usuarioLogado);
        TituloManualViewModel Inserir(TituloManualViewModel viewModel, UsuarioLogado usuarioLogado);

    }
}