namespace Application.Interfaces.Modules.Cadastro.PessoaFisica
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Cadastro.Pessoa.Fisica;
    using ViewModel.Cadastro.Pessoa.Fisica.Visualizar;

    public interface IPessoaFisicaApplication : IBaseApplication<PessoaFisica>
    {
        AtualizacaoCadastralPessoaFisicaViewModel AtualizarCadastro(AtualizacaoCadastralPessoaFisicaViewModel viewModel, UsuarioLogado usuarioLogado);
        bool VerificaSeDeveAtualizarCadastroParaSolicitarRegistro(int pessoaID);
        PessoaFisicaViewModel Editar(PessoaFisicaViewModel viewModel, UsuarioLogado usuarioLogado);
        AtualizacaoCadastralPessoaFisicaViewModel ObterParaAtualizarCadastro(UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterPorCpfOuNomeSelect2(Select2Query select2Query, int usuarioLogadoID);
        PessoaFisicaViewModel ObterPorID(int pessoaID);
        VisualizarPessoaFisicaViewModel ObterParaVisualizar(int pessoaID);
        List<SelectListItem> ObterPessoasAgentesFiscaisAtivosSelectList();
        List<SelectListItem> ObterFiscaisQuePreencheramFichaDeVisitaSelectList();

        List<SelectListItem> ObterAvaliadoresSelectList();
        List<SelectListItem> ObterAvaliadosSelectList();
        IList<AniversarianteViewModel> ObterAniverssariantesDoMes();
        IList<PessoaFiscalizacaoViewModel> ObterPessoaPorNome(string nome, int qtdRegistros);
        IEnumerable<PessoaFisicaViewModel> ObterPessoasPorNome(string nome);
        IEnumerable<PessoaFisicaViewModel> ObterPessoasPorEmail(string email);
    }
}