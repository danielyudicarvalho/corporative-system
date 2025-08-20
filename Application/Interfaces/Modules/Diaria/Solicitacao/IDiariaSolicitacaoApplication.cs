namespace Application.Interfaces.Modules.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Financeiro;
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Diaria.BloqueioBeneficiario;
    using ViewModel.Diaria.Solicitacao;
    using ViewModel.Diaria.Solicitacao.AguardandoPagamento.Manutencao;
    using ViewModel.Diaria.Solicitacao.Aprovacao;
    using ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao;
    using ViewModel.Diaria.Solicitacao.Autorizacao;
    using ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam;
    using ViewModel.Diaria.Solicitacao.Passo;
    using ViewModel.Diaria.Solicitacao.Passo.DemonstrativoDespesa;
    using ViewModel.Diaria.Solicitacao.Passo.Roteiro;
    using ViewModel.Diaria.Solicitacao.Visualizar;

    public interface IDiariaSolicitacaoApplication : IBaseApplication<DiariaSolicitacao>
    {
        VisualizarDiariaSolicitacaoViewModel ObterParaVisualizar(Guid id);
        DiariaSolicitacaoMenuViewModel ObterPassosParaMenu(int diariaSolicitacaoID);
        Passo1DadosBeneficiarioViewModel Copiar(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        Passo1DadosBeneficiarioViewModel ObterParaAlterarDadosBeneficiario(int diariaSolicitacaoID);
        Passo1DadosBeneficiarioViewModel InformarDadosBeneficiario(Passo1DadosBeneficiarioViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo2TipoParticipacaoViewModel ObterParaInformarTipoParticipacao(int diariaSolicitacaoID);
        Passo2TipoParticipacaoViewModel InformarTipoParticipacao(Passo2TipoParticipacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo3RoteiroViewModel ObterParaAlterarRoteiro(int diariaSolicitacaoID);
        Passo3RoteiroViewModel InformarRoteiro(Passo3RoteiroViewModel viewModel, UsuarioLogado usuarioLogado);
        AdicionarDiariaSolicitacaoRoteiroViewModel ObterParaAdicionarRoteiro(int diariaSolicitacaoID);
        AdicionarDiariaSolicitacaoRoteiroViewModel ObterRoteiroParaAlterar(int diariaSolicitacaoID, int numero);
        Passo3RoteiroViewModel AdicionarAlterarRoteiro(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo3RoteiroViewModel MarcarRoteiroParaSerCancelado(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo4ComplementoViewModel ObterParaAlterarComplemento(int diariaSolicitacaoID);
        Passo4ComplementoViewModel InformarComplemento(Passo4ComplementoViewModel viewModel, UsuarioLogado usuarioLogado);
        NovoAnexoViewModel AdicionarAnexoComplemento(Passo4ComplementoViewModel viewModel, NovoAnexoViewModel anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        Passo4ComplementoViewModel MarcarAnexoParaSerCancelado(int diariaSolicitacaoID, Guid arquivoID, UsuarioLogado usuarioLogado);
        Passo5AlcadaAprovacaoViewModel ObterParaInformarAlcadaDeAprovacao(int diariaSolicitacaoID);
        Passo5AlcadaAprovacaoViewModel InformarAlcadaDeAprovacao(Passo5AlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        Passo6DemonstrativoDespesaViewModel ObterParaVisualizarDemonstrativoDespesa(int diariaSolicitacaoID);
        Passo6DemonstrativoDespesaViewModel GerarCalculoRoteiro(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        Passo6DemonstrativoDespesaViewModel InformarDemonstrativoDespesa(Passo6DemonstrativoDespesaViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaDiariaAprovacaoViewModel Aprovar(ConsultaDiariaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel Rejeitar(RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel SolicitarCorrecao(RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        EnviarDisponibilidadeOrcamDiariaViewModel ObterParaEnviarDisponibilidadeOrcamentaria(int diariaSolicitacaoID);
        EnviarDisponibilidadeOrcamDiariaViewModel EnviarDisponibilidadeOrcamentaria(EnviarDisponibilidadeOrcamDiariaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        Passo1DadosBeneficiarioViewModel ObterParaCorrecao(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioSolicitacao(int diariaSolicitacaoID, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioSolicitacao(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        AutorizarIndeferirDiariaSolicitacaoViewModel Indeferir(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        AutorizarIndeferirDiariaSolicitacaoViewModel Autorizar(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        AutorizacaoDiariaSolicitacaoViewModel Autorizar(AutorizacaoDiariaSolicitacaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        InformarPagamentoDiariaViewModel InformarPagamento(InformarPagamentoDiariaViewModel pagamentoDiariaViewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        void AtualizarSituacao(Action<int, int> atualizacaoDiaria, Action<string> fimAtualizacaoDiaria, UsuarioLogado usuarioLogado);
        VisualizarDiariaSolicitacaoViewModel AlterarSituacao(AlterarSituacaoDiariaViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaDiariaBloqueioBeneficiarioViewModel BloquearBeneficiarioPorDevolucaoValor(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarDiariaSolicitacaoViewModel DesbloquearBeneficiarioPorDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado);
        VisualizarDiariaSolicitacaoViewModel Cancelar(CancelarDiariaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}