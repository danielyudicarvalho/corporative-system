namespace Application.Logic.Diaria.Solicitacao
{
    using Application.ViewModel.Diaria.Financeiro;
    using Architecture;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Diaria.BloqueioBeneficiario;
    using ViewModel.Diaria.Solicitacao;
    using ViewModel.Diaria.Solicitacao.AguardandoPagamento.Manutencao;
    using ViewModel.Diaria.Solicitacao.Aprovacao;
    using ViewModel.Diaria.Solicitacao.Aprovacao.Manutencao;
    using ViewModel.Diaria.Solicitacao.DisponibilidadeOrcam;
    using ViewModel.Diaria.Solicitacao.Passo;
    using ViewModel.Diaria.Solicitacao.Passo.DemonstrativoDespesa;
    using ViewModel.Diaria.Solicitacao.Visualizar;
    using static System.DateTime;

    public partial class DiariaSolicitacaoApplication : BaseApplication<DiariaSolicitacao>, IDiariaSolicitacaoApplication
    {
        private readonly IDiariaSolicitacaoService _service;
        private readonly IDiariaSolicitacaoRepository _repository;
        private readonly IConfiguracaoModuloRepository _configuracaoModuloRepository;
        private readonly IPessoaFisicaRepository _pessoaFisicaRepository;
        private readonly IAtualizarSituacaoDiariaSolicitacaoService _atualizarSituacaoService;

        public DiariaSolicitacaoApplication(IDiariaSolicitacaoService service, IDiariaSolicitacaoRepository repository, IConfiguracaoModuloRepository configuracaoModuloRepository, IPessoaFisicaRepository pessoaFisicaRepository, IAtualizarSituacaoDiariaSolicitacaoService atualizarSituacaoService)
        {
            _service = service;
            _repository = repository;
            _configuracaoModuloRepository = configuracaoModuloRepository;
            _pessoaFisicaRepository = pessoaFisicaRepository;
            _atualizarSituacaoService = atualizarSituacaoService;
        }

        public VisualizarDiariaSolicitacaoViewModel ObterParaVisualizar(Guid id)
        {
            Entidade = _repository.ObterPorGuid(id);

            var viewModel = Mapper.Map<VisualizarDiariaSolicitacaoViewModel>(Entidade);
            if (viewModel?.SituacaoValorID != ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO) return viewModel;

            foreach (var aprovador in viewModel.AlcadaAprovacao.AprovadoresAtivos)
            {
                aprovador.AprovadorAtual = _pessoaFisicaRepository.ObterPorAreaECargoValido(aprovador.AreaID, aprovador.CargoID)?.Nome;
            }

            return viewModel;
        }

        public DiariaSolicitacaoMenuViewModel ObterPassosParaMenu(int diariaSolicitacaoID)
        {
            return Mapper.Map<DiariaSolicitacaoMenuViewModel>(_repository.ObterPorID(diariaSolicitacaoID)) ?? new DiariaSolicitacaoMenuViewModel { DiariaSolicitacaoID = diariaSolicitacaoID };
        }

        public Passo1DadosBeneficiarioViewModel Copiar(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Copiar(diariaSolicitacaoID, usuarioLogado);

            var viewModel = Mapper.Map<Passo1DadosBeneficiarioViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo1DadosBeneficiarioViewModel ObterParaCorrecao(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SubstituirParaCorrigir(diariaSolicitacaoID, usuarioLogado);

            var viewModel = Mapper.Map<Passo1DadosBeneficiarioViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InformarPagamentoDiariaViewModel InformarPagamento(InformarPagamentoDiariaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarPagamento(Mapper.Map<DiariaSolicitacao>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConsultaDiariaBloqueioBeneficiarioViewModel BloquearBeneficiarioPorDevolucaoValor(ConsultaDiariaBloqueioBeneficiarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.BloquearBeneficiarioPorDevolucaoValor(viewModel.SolicitacoesBloqueio, usuarioLogado);

            viewModel.SolicitacoesBloqueio = Entidade.EhValido ? new List<Guid>() : viewModel.SolicitacoesBloqueio;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaSolicitacaoViewModel DesbloquearBeneficiarioPorDevolucaoValor(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.DesbloquearBeneficiarioPorDevolucaoValor(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarDiariaSolicitacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo1DadosBeneficiarioViewModel ObterParaAlterarDadosBeneficiario(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaAlterar(diariaSolicitacaoID);

            var viewModel = Mapper.Map<Passo1DadosBeneficiarioViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo1DadosBeneficiarioViewModel InformarDadosBeneficiario(Passo1DadosBeneficiarioViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDadosBeneficiario(Mapper.Map<DiariaSolicitacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.DiariaSolicitacaoID = viewModel.EhValido ? Entidade.DiariaSolicitacaoID : viewModel.DiariaSolicitacaoID;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo2TipoParticipacaoViewModel ObterParaInformarTipoParticipacao(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaAlterar(diariaSolicitacaoID);

            var viewModel = Mapper.Map<Passo2TipoParticipacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;

        }

        public Passo2TipoParticipacaoViewModel InformarTipoParticipacao(Passo2TipoParticipacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarTipoParticipacao(Mapper.Map<DiariaSolicitacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo5AlcadaAprovacaoViewModel ObterParaInformarAlcadaDeAprovacao(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaAlterar(diariaSolicitacaoID);

            var viewModel = Mapper.Map<Passo5AlcadaAprovacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo5AlcadaAprovacaoViewModel InformarAlcadaDeAprovacao(Passo5AlcadaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarAlcadaDeAprovacao(Mapper.Map<DiariaSolicitacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo6DemonstrativoDespesaViewModel ObterParaVisualizarDemonstrativoDespesa(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaAlterar(diariaSolicitacaoID);

            var viewModel = Mapper.Map<Passo6DemonstrativoDespesaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo6DemonstrativoDespesaViewModel GerarCalculoRoteiro(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarCalculoRoteiro(diariaSolicitacaoID, usuarioLogado);

            var viewModel = Mapper.Map<Passo6DemonstrativoDespesaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo6DemonstrativoDespesaViewModel InformarDemonstrativoDespesa(Passo6DemonstrativoDespesaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDemonstrativoDespesa(viewModel.DiariaSolicitacaoID, usuarioLogado);

            viewModel = Mapper.Map<Passo6DemonstrativoDespesaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConsultaDiariaAprovacaoViewModel Aprovar(ConsultaDiariaAprovacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            foreach (var solicitacao in _service.Aprovar(viewModel.SolicitacoesAprovacao, usuarioLogado))
            {
                viewModel.AdicionarMensagens(solicitacao.ObterMensagens());
                if (!solicitacao.EhValido) continue;

                //Remove a seleção pois se houver uma próxima aprovação e o usuário logado possa aprovar o registro ficaria marcado sem que ele quisesse aprovar na próxima ordem
                viewModel.SolicitacoesAprovacao = viewModel.SolicitacoesAprovacao.Where(numeroProtocolo => numeroProtocolo != solicitacao?.Protocolo?.ProtocoloFormatado).ToList();
            }

            return viewModel;
        }

        public RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel Rejeitar(RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Rejeitar(Mapper.Map<DiariaSolicitacaoAprovacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel SolicitarCorrecao(RejeitarOuSolicitarCorrecaoDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SolicitarCorrecao(Mapper.Map<DiariaSolicitacaoAprovacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EnviarDisponibilidadeOrcamDiariaViewModel ObterParaEnviarDisponibilidadeOrcamentaria(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaEnviarDisponibilidadeOrcamentaria(diariaSolicitacaoID);

            var viewModel = Mapper.Map<EnviarDisponibilidadeOrcamDiariaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EnviarDisponibilidadeOrcamDiariaViewModel EnviarDisponibilidadeOrcamentaria(EnviarDisponibilidadeOrcamDiariaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var disponibilidadeOrcamentaria = Mapper.Map<DiariaSolicitacaoDisponibilidadeOrcamentaria>(viewModel);
            var documentos = viewModel.Anexos.Select(anexo => new DocumentoPdf { Arquivo = anexo.Arquivo, Data = Now, TipoExtensaoDocumento = (ETipoExtensaoDocumentoMergePdf)anexo.ObterTipoExtensaoDocumento() }).ToList();
            if (documentos.Any())
            {
                disponibilidadeOrcamentaria.SolicitacaoAnexo.Anexo = new Anexo
                {
                    Arquivo = PdfHelper.MergePdfs(documentos),
                    NomeArquivo = "Disponibilidade Orçamentária.pdf"
                };
            }

            Entidade = _service.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentaria, nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarDiariaSolicitacaoViewModel Cancelar(CancelarDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(viewModel.Codigo, viewModel.JustificativaRejeicaoCorrecao, usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarDiariaSolicitacaoViewModel>(Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }
    }
}