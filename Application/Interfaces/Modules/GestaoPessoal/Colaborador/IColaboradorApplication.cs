namespace Application.Interfaces.Modules.GestaoPessoal.Colaborador
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System.Collections.Generic;
    using ViewModel.DividaAtiva.Executiva.Peticionamento;
    using ViewModel.GestaoPessoal.Colaborador;
    using Application.ViewModel.GestaoPessoal.Colaborador.Visualizar;

    public interface IColaboradorApplication : IBaseApplication<Colaborador>
    {
        KeyValuePair<bool, IEnumerable<Select2>> EnquadramentoFuncionalExigeInfoConselho(int cargoID);
        EditarOuInserirColaboradorViewModel Inserir(EditarOuInserirColaboradorViewModel viewModel, UsuarioLogado usuarioLogado);
        EditarOuInserirColaboradorViewModel ObterParaEditar(int colaboradorID);
        EditarOuInserirColaboradorViewModel Editar(EditarOuInserirColaboradorViewModel viewModel, UsuarioLogado usuarioLogado);
        void Ativar(int colaboradorID, UsuarioLogado usuarioLogado);
        void Inativar(int colaboradorID, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterColaboradoresAtivosQuePossuamUsuarioPorNomeCpfEmailSelect2(Select2Query select2Query);
        ColaboradorViewModel ObterPorID(int colaboradorID);
        List<ColaboradorGerarPeticionamentoDividaAtivaExecutivaViewModel> ObterColaboradoresAtivosParaGeracaoDePeticionamentoDividaAtivaExecutiva();
        VisualizarColaboradorViewModel ObterParaVisualizar(int id);
        LotacaoColaboradorViewModel AtualizarInserirLotacao(LotacaoColaboradorViewModel viewModel, UsuarioLogado usuarioLogado);
        LotacaoColaboradorViewModel FinalizarLotacao(LotacaoColaboradorViewModel viewModel, UsuarioLogado usuarioLogado);
        LotacaoColaboradorViewModel ObterParaParaEditarLotacao(int id, int pessoAreaID);
        RamalColaboradorViewModel InserirRamal(RamalColaboradorViewModel viewModel, UsuarioLogado usuarioLogado);
        RamalColaboradorViewModel CancelarRamal(RamalColaboradorViewModel viewModel, UsuarioLogado usuarioLogado);
        AfastamentoColaboradorViewModel InserirAfastamento(AfastamentoColaboradorViewModel viewModel, UsuarioLogado usuarioLogado);
        AfastamentoColaboradorViewModel FinalizarAfastamento(int colaboradorID, int colaboradorAfastamentoID, UsuarioLogado usuarioLogado);
        AfastamentoColaboradorViewModel CancelarAfastamento(int colaboradorID, int colaboradorAfastamentoID, UsuarioLogado usuarioLogado);
        AcessoColaboradorViewModel ConcederAcesso(AcessoColaboradorViewModel acesso, UsuarioLogado usuarioLogado);
        AcessoColaboradorViewModel CancelarAcesso(int colaboradorID, int colaboradorAcessoForaExpedienteID, UsuarioLogado usuarioLogado);

    }
}