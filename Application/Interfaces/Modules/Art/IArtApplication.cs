namespace Application.Interfaces.Modules.Art
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Art.SincronizacaoMobile;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using ViewModel.Art;
    using ViewModel.Art.Visualizar;
    using ViewModel.Atendimento.Certidao.PF;
    public interface IArtApplication : IBaseApplication<Art>
    {
        void ObterPorNumeroEProfissionalID(string numero, int profissionalID);
        void ObterPorNumeroECpfProfissional(string numero, string cpf);
        void ObterPorNumero(string numero);
        void Obter(int artID);
        VisualizarArtViewModel ObterVisualizacao(int artID, UsuarioLogado usuarioLogado);
        VisualizarArtViewModel ObterParaGerarNovaFichaVisita(string numero);
        CancelarArtViewModel Cancelar(CancelarArtViewModel viewModel, UsuarioLogado usuarioLogado);
        List<NovaCertidaoCatArtViewModel> ObterArtsBaixadasParaEmissaoCat(int profissionalSistemaID);
        VisualizarArtViewModel Excluir(int artID, UsuarioLogado usuarioLogado);
        ImpressaoDocumentacaoViewModel ValidarImpressaoBoleto(int artID, UsuarioLogado usuarioLogado);
        ImpressaoDocumentacaoViewModel ValidarImpressaoArt(int artID, UsuarioLogado usuarioLogado, IList<int> contratantes = null);
        EmissorDeRelatorio EmitirRelatorioArt(int artID, string enderecoAplicacao, IList<int> contratantes = null);
        EmissorDeRelatorio EmitirRelatorioListaContratantesMultiplaMensal(int artID);
        List<VisualizarArtViewModel> ObterTodasCargoFuncaoPagas(string cpfCnpjContratante = null, string cpfProfissional = null, string param = null);
        PesquisaArtViewModel ObterArtsCargoFuncaoInclusaoResponsavelTecnico(PesquisaArtViewModel viewModel);
        void BaixarArtPorSaldoRA(int artID, UsuarioLogado usuarioLogado);
        List<int> ObterArtsComSaldoRaZeradoOuComSaldoVencido();
        IList<Select2> ObterPorNumeroOuNomeOuCpfProfissionalSelect2(Select2Query param);
        List<ArtJsonSincronizacaoMobile> ObterArtsParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros, int tipoArtValorID);
    }
}