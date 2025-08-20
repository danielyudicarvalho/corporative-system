namespace Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Visualizar;
    using ViewModel.Reuniao.Convocacao;

    public interface IConselheiroProfissionalSistemaApplication : IBaseApplication<ProfissionalSistemaConselheiro>
    {
        VisualizarConselheiroViewModel ObterParaVisualizar(int profissionalSistemaConselheiroID);
        NovoConselheiroViewModel ObterProfissionalValidoParaCadastroConselheiro(string cpf);
        NovoConselheiroViewModel Inserir(NovoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado);
        bool ConselheiroEhSuplente(int profissionalSistemaConselheiroID);
        VisualizarConselheiroViewModel Cancelar(CancelarConselheiroViewModel viewModel, UsuarioLogado usuarioLogado);
        InserirConselheiroSuplenteViewModel InserirSuplente(InserirConselheiroSuplenteViewModel viewModel, UsuarioLogado usuarioLogado);
        EncerrarLicenciarRenunciarMandatoConselheiroViewModel ObterParaEncerrarLicenciarRenunciarMandato(int profissionalSistemaConselheiroID);
        EncerrarLicenciarRenunciarMandatoConselheiroViewModel EncerrarLicenciarRenunciarMandato(EncerrarLicenciarRenunciarMandatoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado);
        EncerrarLicenciarRenunciarMandatoConselheiroViewModel ObterParaProrrogarLicenciamentoMandato(int profissionalSistemaConselheiroID);
        EncerrarLicenciarRenunciarMandatoConselheiroViewModel ProrrogarLicenciamentoMandato(EncerrarLicenciarRenunciarMandatoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarConselheiroViewModel RetornarLicenciamento(RetornarLicenciamentoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado);
        List<AdicionarConvocadoConselheiroViewModel> ObterConselheirosParaConvocacao(int areaID);
        List<SelectListItem> ObterCoordenadoresDeCamara();
        List<SelectListItem> ObterConselheirosQuePossuemRelatosParaValidacao();
    }
}