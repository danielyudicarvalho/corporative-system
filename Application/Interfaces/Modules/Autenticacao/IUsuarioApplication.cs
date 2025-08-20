namespace Application.Interfaces.Modules.Autenticacao
{
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Autenticacao.Usuario;
    using ViewModel.Processo.Administrativo.Documento.Ciencia;
    using ViewModel.Processo.AutoInfracao.Manutencao;

    public interface IUsuarioApplication : IBaseApplication<Usuario>
    {
        Usuario AutenticarApp(string cpf, string senha);
        Usuario Autenticar(string cpf, string senha);
        void ConfirmarAutenticacao(string cpf, string senha);
        List<SelectListItem> ObterUsuariosSelectListPorIds(List<int> ids);
        List<SelectListItem> ObterUsuariosLotadosEmAreasAtivas();
        List<SelectListItem> ObterUsuariosColaboradoresAtivos();
        List<SelectListItem> ObterUsuariosLotadosNaAreaSelectList(int areaID);
        List<Select2> ObterUsuariosLotadosNaAreaSelect2(int areaID);
        List<SelectListItem> ObterUsuariosCoordenadorDeCamaraOuAdjuntoOuConselheiroLotadosNaAreaSelectList(int areaID);
        List<SelectListItem> ObterUsuariosComDocumentoPendenteDeAssinaturaNoProcessoAISelectList();
        List<SelectListItem> ObterUsuariosQueClassificaramTarefa();
        List<SelectListItem> ObterUsuariosQueAnotaramTarefa();
        IEnumerable<VisualizarUsuarioViewModel> ObterUsuariosLotadosNaArea(int areaID);
        IEnumerable<VisualizarUsuarioViewModel> ObterUsuariosAtivosDaEmpresaGrupoAcesso(int pessoaJuridicaID);
        List<SelectListItem> ObterUsuariosAtivosDaEmpresaGrupoAcessoSelectList(int pessoaJuridicaID);
        IEnumerable<Select2> ObterUsuariosAtivosPorNomeCpfEmailSelect2(Select2Query nomeCpfEmail);
        List<UsuarioSolicitarCienciaViewModel> ObterUsuariosLotadosEmAreasAtivasParaSolicitarCiencia();
        IEnumerable<Select2> ObterUsuariosLotadosEmAreasAtivasPorNomeCpfEmailSelect2(Select2Query nomeCpfEmail);
        UsuarioViewModel ObterPorID(int usuarioID);
        IList<SelectListItem> ObterUsuariosQueCadastraramDocumentoDoProcessoAdmQueEstaoNoControleDePostagem();
        IList<Select2> ObterParaGerarRelatorioPostagemPorAreaSelect2(int areaCadastroID);
        VisualizarUsuarioViewModel ObterParaVisualizar(UsuarioLogado usuarioLogado);
        ConfiguracaoNotificacaoViewModel ObterParaConfigurarNotificacao(UsuarioLogado usuarioLogado);
        ConfiguracaoNotificacaoViewModel InserirConfiguracaoNotificacao(ConfiguracaoNotificacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        void AdicionarHistoricoLogin(AdicionarUsuarioHistoricoLoginViewModel viewModel);
        AlterarFotoViewModel SalvarAvatar(AlterarFotoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        UsuarioSenhaViewModel AlterarSenha(UsuarioSenhaViewModel viewModel, UsuarioLogado usuarioLogado);
        UsuarioSenhaViewModel AlterarSenhaExterno(UsuarioSenhaViewModel viewModel);
        RecuperarSenhaViewModel SolicitarRecuperacaoDeSenha(RecuperarSenhaViewModel viewModel);
        VisualizarUsuarioViewModel ValidarAcesso(int grupoAcessoPerfilID, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterUsuarioAssinadoresPorTipoDocumentoProcessoAutoInfracaoSelect2(ETipoDocumentoProcessoAutoInfracao tipoDocumento);
    }
}