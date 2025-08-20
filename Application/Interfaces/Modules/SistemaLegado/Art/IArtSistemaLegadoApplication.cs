namespace Application.Interfaces.Modules.SistemaLegado.Art
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Galera;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Atendimento.Certidao.PF;
    using ViewModel.SistemaLegado.Art;
    using ViewModel.SistemaLegado.Art.Visualizar;

    public interface IArtSistemaLegadoApplication : IBaseApplication<ArtSistemaLegado>
    {
        void ObterPorNumeroECpfProfissional(string numero, string cpf);
        void ObterPorNumero(string numero);
        VisualizarArtSistemaLegadoViewModel ObterPorID(long artID);
        VisualizarArtSistemaLegadoViewModel ObterParaVisualizarPorProfissional(long artID, UsuarioLogado usuarioLogado);
        EditarInserirArtSistemaLegadoViewModel ObterParaEditar(long artID);
        EditarInserirArtSistemaLegadoViewModel Alterar(EditarInserirArtSistemaLegadoViewModel viewModel, UsuarioLogado usuarioLogado);
        EditarInserirArtSistemaLegadoViewModel Inserir(EditarInserirArtSistemaLegadoViewModel viewModel, UsuarioLogado usuarioLogado);
        List<NovaCertidaoCatArtViewModel> ObterArtsBaixadasParaEmissaoCatPorCpfDoProfissional(string cpf);
        List<SelectListItem> ObterUnidadeMedidasSelectListItem();
        List<SelectListItem> ObterNiveisSelectListItem();
        List<SelectListItem> ObterClassificacoesSelectListItem();
        List<SelectListItem> ObterAtividadesSelectListItem();
        EmissorDeRelatorio EmitirRelatorio(int artID, string urlConsultaPublica);
    }
}