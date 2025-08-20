namespace Application.Logic.Diaria.PrestacaoConta
{
    using Application.ViewModel.Diaria.PrestacaoConta.Conferencia;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.PrestacaoConta;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.PrestacaoConta;
    using System;
    using ViewModel.Diaria.PrestacaoConta;
    public class DiariaPrestacaoContaApplication : BaseApplication<DiariaSolicitacao>, IDiariaPrestacaoContaApplication
    {
        private readonly IPrestacaoContaDiariaService _service;

        public DiariaPrestacaoContaApplication(IPrestacaoContaDiariaService service)
        {
            _service = service;
        }

        public AnalisarPrestacaoContaDiariaViewModel ObterParaAnalisarPrestacaoConta(Guid codigo)
        {
            Entidade = _service.ObterParaAnalisarPrestacaoConta(codigo);

            var viewModel = Mapper.Map<AnalisarPrestacaoContaDiariaViewModel>(Entidade);
            viewModel.Codigo = codigo;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AnalisarPrestacaoContaDiariaViewModel Analisar(AnalisarPrestacaoContaDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Analisar(viewModel.Codigo, Mapper.Map<DiariaPrestacaoContaAnalise>(viewModel),Mapper.Map<Anexo>(viewModel.Anexo),nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InserirDiariaPrestacaoContaViewModel ObterParaInserirPrestacaoConta(Guid id)
        {
            Entidade = _service.ObterParaInserirPrestacaoConta(id);

            var viewModel = Mapper.Map<InserirDiariaPrestacaoContaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InserirDiariaPrestacaoContaViewModel Inserir(InserirDiariaPrestacaoContaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(viewModel.Id, Mapper.Map<DiariaPrestacaoConta>(viewModel),nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioDeViagem(int diariaSolicitacaoID)
        {
            var relatorio = new EmissorDeRelatorio { Formato = EFormatoImpressao.PDF, Arquivo = "Diaria/PrestacaoConta/RelatorioViagem" };

            relatorio.AdicionarParametro("diariaSolicitacaoID", diariaSolicitacaoID.ToString());

            return relatorio;
        }

        public ConferirPrestacaoContaDiariaViewModel Confirmar(ConferirPrestacaoContaDiariaViewModel ViewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Confirmar(ViewModel.ObterIdsSelecionados(), usuarioLogado);

            ViewModel.EhValido = Entidade.EhValido;
            ViewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return ViewModel;
        }

        public ConfirmarRefazerPrestacaoContaDiariaViewModel ConfirmarRefazer(ConfirmarRefazerPrestacaoContaDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = viewModel.Conferencia == EConferenciaPrestacaoContaDiaria.Confirmar
                ? _service.Confirmar(viewModel.Id, viewModel.Observacao, usuarioLogado)
                : _service.Refazer(viewModel.Id, viewModel.Observacao, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}