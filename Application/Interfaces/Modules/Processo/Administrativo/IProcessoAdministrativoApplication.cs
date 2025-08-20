using System;

namespace Application.Interfaces.Modules.Processo.Administrativo
{
    using System.Web.Mvc;
    using Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using System.Collections.Generic;
    using ViewModel.Administracao;
    using ViewModel.Autenticacao.Usuario;
    using ViewModel.Processo.Administrativo;
    using ViewModel.Processo.Administrativo.Classificacao;
    using ViewModel.Processo.Administrativo.NivelAcesso;
    using ViewModel.Processo.Administrativo.NovoAlterar;
    using ViewModel.Processo.Administrativo.Visualizar;

    public interface IProcessoAdministrativoApplication : IBaseApplication<ProcessoAdministrativo>
    {
        VisualizarProcessoAdministrativoViewModel ObterProcessoParaVisualizacao(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        VisualizarProcessoAdministrativoViewModel ObterProcessoParaVisualizacaoPorGuid(Guid id, UsuarioLogado usuarioLogado);
        MenuDocumentoVisualizarProcessoAdmViewModel ObterDocumentosAtivosPaginado(MenuDocumentoVisualizarProcessoAdmViewModel viewModel);
        MenuDocumentoVisualizarProcessoAdmViewModel ObterDocumentosAtivosPorVolume(MenuDocumentoVisualizarProcessoAdmViewModel viewModel);
        NovoAlterarProcessoAdministrativoViewModel Novo(NovoAlterarProcessoAdministrativoViewModel viewModel, UsuarioLogado usuarioLogado);
        void Tramitar(TramitarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarProcessoAdministrativoViewModel InserirMonitor(NovoProcessoAdmMonitorViewModel viewModel, UsuarioLogado usuarioLogado);
        int? ObterIdPorNumero(string numeroProcessoAdministrativo);
        VisualizarProcessoAdministrativoViewModel ExcluirMonitor(NovoProcessoAdmMonitorViewModel viewModel, UsuarioLogado usuarioLogado);
        void Receber(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        void Atribuir(AtribuirProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void Classificar(ClassificarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        NovoAlterarProcessoAdministrativoViewModel ObterParaAlterar(int processoAdministrativoID, UsuarioLogado usuarioLogado);
        NovoAlterarProcessoAdministrativoViewModel Alterar(NovoAlterarProcessoAdministrativoViewModel viewModel, UsuarioLogado usuarioLogado);
        void AtualizarAndamento(AndamentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void AdicionarUsuario(AdicionarUsuarioNivelAcessoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void ExcluirUsuario(int processoAdministrativoID, int usuarioID, UsuarioLogado usuarioLogado);
        AnexarRelacionarProcessoAdmViewModel AnexarProcesso(AnexarRelacionarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        AnexarRelacionarProcessoAdmViewModel RemoverProcessoAnexo(AnexarRelacionarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void RelacionarProcesso(AnexarRelacionarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        void ExcluirRelacionamento(int processoAdministrativoID, int processoAdmRelacionadoID, UsuarioLogado usuarioLogado);
        List<UsuarioViewModel> ObterUsuariosAtribuicaoPorNomeOuCpf(string nomeOuCpf);
        ImpedimentoProcessoAdmViewModel InterromperRemoverImpedimento(ImpedimentoProcessoAdmViewModel impedimentoProcessoAdmViewModel, UsuarioLogado usuarioLogado);
        ArquivarDesarquivarProcessoAdmViewModel Arquivar(ArquivarDesarquivarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);
        ArquivarDesarquivarProcessoAdmViewModel Desarquivar(ArquivarDesarquivarProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado);        
        NovoProcessoAdmTipoPublicacaoViewModel AssociarTipoPublicacao(NovoProcessoAdmTipoPublicacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        ProcessoAdmTipoPublicacaoViewModel AtivarTipoPublicacao(ProcessoAdmTipoPublicacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        ProcessoAdmTipoPublicacaoViewModel ExcluirTipoPublicacao(ProcessoAdmTipoPublicacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        IEnumerable<Select2> ObterPorNumeroProtocoloCpfNomeInteressadoSelect2Query(Select2Query param);
        IList<SelectListItem> ObterPorIDSelectList(int processoAdministrativoID);
        ProcessoAdministrativo ObterPorID(int processoAdministrativoID);
        void CirarVolumes(UsuarioLogado usuarioLogado);
    }
}