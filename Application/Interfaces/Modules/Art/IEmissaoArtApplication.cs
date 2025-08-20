namespace Application.Interfaces.Modules.Art
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.Art;
    using ViewModel.Art.CargoFuncao;
    using ViewModel.Art.Emissao;
    using ViewModel.Art.Emissao.AtividadeTecnica;
    using ViewModel.Art.Multipla;
    using ViewModel.Art.ObraServico;
    using ViewModel.Art.Visualizar;
    using ViewModel.SistemaLegado;

    public interface IEmissaoArtApplication : IBaseApplication<Art>
    {
        CabecalhoArtViewModel ObterCabecalhoArt(int artID);
        EmissaoArtMenuViewModel ObterPassosParaMenu(int artID);
        BaseArtViewModel EmitirArt(ETipoArt tipoArt, UsuarioLogado usuarioLogado);
        BaseArtViewModel EmitirSubstituicaoArtLegado(string numeroArtLegado, UsuarioLogado usuarioLogado);
        ArtLegadoViewModel ObterArtLegadoParaSubstituir(string numero, UsuarioLogado usuarioLogado);
        AprovacaoSubstituicaoArtLegadoViewModel DeferirIndeferirSubstituicaoLegado(AprovacaoSubstituicaoArtLegadoViewModel viewModel, UsuarioLogado usuarioLogado);
        ArtObraServicoTipoParticipacaoTecnicaViewModel ObterParaInformarTipoParticipacaoTecnicaObraServico(int artID, UsuarioLogado usuarioLogado);
        ArtObraServicoTipoParticipacaoTecnicaViewModel InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaViewModel viewModel, UsuarioLogado usuarioLogado);
        EmpresaContratadaArtViewModel ObterParaInformarEmpresaContratada(int artID, UsuarioLogado usuarioLogado);
        EmpresaContratadaArtViewModel InformarEmpresaContratada(EmpresaContratadaArtViewModel viewModel, UsuarioLogado usuarioLogado);
        ContratanteArtViewModel ObterParaInformarDadosContratante(int artID, UsuarioLogado usuarioLogado);
        ContratanteArtViewModel InformarDadosContratante(ContratanteArtViewModel viewModel, UsuarioLogado usuarioLogado);
        ArtObraServicoDadosViewModel ObterParaInformarDadosDaObraServico(int artID, UsuarioLogado usuarioLogado);
        ArtObraServicoDadosViewModel InformarDadosObraServico(ArtObraServicoDadosViewModel viewModel, UsuarioLogado usuarioLogado);
        NovaAtividadeTecnicaArtViewModel ObterParaInformarAtividadeTecnica(int artID, UsuarioLogado usuarioLogado);
        NovaAtividadeTecnicaArtViewModel InserirAtividadeTecnica(NovaAtividadeTecnicaArtViewModel viewModel, UsuarioLogado usuarioLogado);
        NovaAtividadeTecnicaArtViewModel EditarAtividadeTecnica(NovaAtividadeTecnicaArtViewModel viewModel, UsuarioLogado usuarioLogado);
        NovaAtividadeTecnicaArtViewModel ExcluirAtividadeTecnica(int artID, int atividadeTecnicaID, UsuarioLogado usuarioLogado);
        NovaAtividadeTecnicaArtViewModel ValidarAtividadeTecnica(int artID, UsuarioLogado usuarioLogado);
        DeclaracoesEntidadeClasseLeiViewModel ObterParaInformarDeclaracoesEntidadeClasseLei(int artID, UsuarioLogado usuarioLogado);
        DeclaracoesEntidadeClasseLeiViewModel InformarDeclaracoesEntidadeClasseLei(DeclaracoesEntidadeClasseLeiViewModel viewModel, UsuarioLogado usuarioLogado);
        ArtObraServicoDeclaracaoSubempreitadaViewModel ObterParaInformarDeclaracaoSubEmpreitada(int artID, UsuarioLogado usuarioLogado);
        ArtObraServicoDeclaracaoSubempreitadaViewModel InformarDeclaracaoSubEmpreitada(ArtObraServicoDeclaracaoSubempreitadaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarArtViewModel SalvarRascunho(int artID, UsuarioLogado usuarioLogado);
        VinculoContratualViewModel ObterParaInformarVinculoContratualCargoFuncao(int artID, UsuarioLogado usuarioLogado);
        VinculoContratualViewModel InformarVinculoContratualCargoFuncao(VinculoContratualViewModel viewModel, UsuarioLogado usuarioLogado);
        ContratanteArtMultiplaViewModel ObterParaInformarContratanteMultiplaMensal(int artID, UsuarioLogado usuarioLogado);
        ContratanteArtMultiplaViewModel AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaViewModel viewModel, UsuarioLogado usuarioLogado);
        ContratanteArtMultiplaViewModel ObterContratanteMultiplaMensalParaEditar(int artID, int contratanteArtID, UsuarioLogado usuarioLogado);
        ContratanteArtMultiplaViewModel RemoverContratanteMultiplaMensal(int artID, int contratanteArtID, UsuarioLogado usuarioLogado);
        ContratanteArtMultiplaViewModel InformarContratanteMultiplaMensal(int artID, UsuarioLogado usuarioLogado);
        QuantidadeArtMultiplaViewModel ObterParaQuantidadeAtividadeMultiplaMensal(int artID, UsuarioLogado usuarioLogado);
        QuantidadeArtMultiplaViewModel ObterContratanteMultiplaMensalParaAdicionarQuantidadeAtividade(int artID, int contratanteArtID, UsuarioLogado usuarioLogado);
        QuantidadeArtMultiplaViewModel AdicionarQuantidadeAtividadeContratanteMultiplaMensal(QuantidadeArtMultiplaViewModel viewModel, UsuarioLogado usuarioLogado);
        QuantidadeArtMultiplaViewModel InformarQuantidadeAtividadeMultiplaMensal(int artID, UsuarioLogado usuarioLogado);
        EnderecoArtViewModel ValidarEnderecoArt(EnderecoArtViewModel endereco);
        EnderecoArtViewModel ObterEConfigurarEnderecoArtContratante(int artID, UsuarioLogado usuarioLogado);
        EnderecoArtViewModel ObterEnderecoArtContratante(int artID);
        EnderecoArtViewModel ObterEnderecoComercialProfissionalOuEmpresaContratada(int artID, UsuarioLogado usuarioLogado);
        VisualizarArtViewModel ObterParaConfirmacaoEmissao(int artID, UsuarioLogado usuarioLogado);
        VisualizarArtViewModel ConfirmarEmissao(int artID, UsuarioLogado usuarioLogado);
        VisualizarArtViewModel Substituir(int artID, UsuarioLogado usuarioLogado);
        ArtObraServicoComplementarSubstituicaoViewModel ObterParaComplementar(int artID, UsuarioLogado usuarioLogado);
        ArtObraServicoComplementarSubstituicaoViewModel Complementar(int artComplementadaID, ArtObraServicoComplementarSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado);
        ArtObraServicoComplementarSubstituicaoViewModel ObterParaSubstituirArtComplementar(int artID, UsuarioLogado usuarioLogado);
        ArtObraServicoComplementarSubstituicaoViewModel SubstituirArtComplementar(ArtObraServicoComplementarSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado);
        AtividadeTecnicaArtViewModel ValidarAtividadeComplementar(NovaAtividadeTecnicaArtViewModel viewModel);
        EnderecoArtMultiplaViewModel ObterEnderecoDaPessoaParaNaMultiplaMensal(int pessoaID);
        VisualizarArtViewModel Copiar(int artID, UsuarioLogado usuarioLogado);
    }
}