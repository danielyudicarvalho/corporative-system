namespace Application.Logic.Diaria.Cotacao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.Cotacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Cotacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Diaria.Cotacao;
    using ViewModel.Diaria.Cotacao.Analisar;
    using ViewModel.Diaria.Cotacao.Situacao;
    using ViewModel.Diaria.Manutencao.Cotacao.AguardandoAutorizacao;

    public class DiariaCotacaoPassagemApplication : BaseApplication<DiariaSolicitacao>, IDiariaCotacaoPassagemApplication
    {
        private readonly IDiariaCotacaoPassagemService _service;

        public DiariaCotacaoPassagemApplication(IDiariaCotacaoPassagemService service)
        {
            _service = service;
        }

        public VisualizarDiariaCotacaoViewModel ObterParaVisualizarCotacao(Guid codigo, int? diariaCotacaoID)
        {
            Entidade = _service.ObterParaVisualizarCotacao(codigo);
            var viewModel = Entidade.EhValido ? Mapper.Map<VisualizarDiariaCotacaoViewModel>(!diariaCotacaoID.HasValue ? Entidade.DiariaCotacaoValida : Entidade.Cotacoes.FirstOrDefault(c => c.DiariaCotacaoID == diariaCotacaoID)) : new VisualizarDiariaCotacaoViewModel { EhValido = false };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaCotacaoDiariaViewModel ObterParaCotarPassagens(Guid id)
        {
            Entidade = _service.ObterParaVisualizarCotacao(id);

            var viewModel = Mapper.Map<NovaCotacaoDiariaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovaCotacaoDiariaViewModel InserirCotacao(NovaCotacaoDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirCotacao(viewModel.Id, viewModel.Descricao, Mapper.Map<List<Anexo>>(viewModel.Anexos), nomeBanco, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public EscolherPassagemViewModel ObterParaEscolherPassagem(Guid id)
        {
            Entidade = _service.ObterParaEscolherPassagem(id);

            var viewModel = Mapper.Map<EscolherPassagemViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EscolherPassagemViewModel EscolherPassagem(EscolherPassagemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EscolherPassagem(viewModel.Codigo, Mapper.Map<DiariaCotacao>(viewModel), usuarioLogado);

            viewModel.Cotacao = Mapper.Map<VisualizarDiariaCotacaoViewModel>(Entidade.DiariaCotacaoValida);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (viewModel.EhValido) return viewModel;

            viewModel.Cotacao = Mapper.Map<VisualizarDiariaCotacaoViewModel>(Entidade.DiariaCotacaoValida);
            return viewModel;
        }

        public AnalisarPassagemViewModel ObterParaAnalisarPassagem(Guid id)
        {
            Entidade = _service.ObterParaAnalisarPassagem(id);

            var viewModel = Mapper.Map<AnalisarPassagemViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AnalisarPassagemViewModel AnalisarPassagem(AnalisarPassagemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AnalisarPassagem(viewModel.Codigo, Mapper.Map<DiariaCotacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (viewModel.EhValido) return viewModel;

            viewModel.NumeroProtocoloFormatado = Entidade.Protocolo?.ProtocoloFormatado;
            viewModel.Opcao = Entidade.DiariaCotacaoValida?.Opcao;
            var passagens = viewModel.Passagens;
            viewModel.Passagens = Mapper.Map<List<AnalisarPassagemRoteiroViewModel>>(Entidade.RoteirosAtivos);
            foreach (var passagem in viewModel.Passagens)
            {
                passagem.Data = passagens.FirstOrDefault(p => p.DiariaSolicitacaoRoteiroID == passagem.DiariaSolicitacaoRoteiroID)?.Data;
                passagem.Hora = passagens.FirstOrDefault(p => p.DiariaSolicitacaoRoteiroID == passagem.DiariaSolicitacaoRoteiroID)?.Hora;
                passagem.ValorPassagem = passagens.FirstOrDefault(p => p.DiariaSolicitacaoRoteiroID == passagem.DiariaSolicitacaoRoteiroID)?.ValorPassagem;
            }

            return viewModel;
        }

        public ConsultaCotacaoAguardandoAutorizacaoViewModel AutorizarEmissaoPassagem(ConsultaCotacaoAguardandoAutorizacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.EstadoValidoAutorizar();
            if (!viewModel.EhValido) return viewModel;

            foreach (var codigo in viewModel.CotacoesAutorizar)
            {
                Entidade = _service.AutorizarEmissaoPassagem(codigo, usuarioLogado);
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            }

            return viewModel;
        }

        public RejeitarEmissaoPassagemDiariaViewModel RejeitarEmissaoPassagem(RejeitarEmissaoPassagemDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.RejeitarEmissaoPassagem(viewModel.Codigo, Mapper.Map<DiariaCotacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AlterarSituacaoCotacaoDiariaViewModel ObterParaAlterarSituacao(Guid id)
        {
            Entidade = _service.ObterParaVisualizarCotacao(id);

            var viewModel = Mapper.Map<AlterarSituacaoCotacaoDiariaViewModel>(Entidade);
            viewModel.AdicionarMensagens(viewModel.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public AlterarSituacaoCotacaoDiariaViewModel AlterarSituacao(AlterarSituacaoCotacaoDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AlterarSituacao(viewModel.Id, Mapper.Map<DiariaCotacao>(viewModel), nomeBanco, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }
    }
}