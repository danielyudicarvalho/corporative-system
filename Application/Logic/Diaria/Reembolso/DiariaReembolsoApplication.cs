namespace Application.Logic.Diaria.Reembolso
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.Reembolso;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::AutoMapper;
    using Interfaces.Modules.Diaria.Reembolso;
    using System;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Diaria.Reembolso;
    using ViewModel.Diaria.Solicitacao.AguardandoPagamento.Manutencao;

    public partial class DiariaReembolsoApplication : BaseApplication<DiariaSolicitacao>, IDiariaReembolsoApplication
    {
        private readonly IDiariaReembolsoService _service;

        public DiariaReembolsoApplication(IDiariaReembolsoService service)
        {
            _service = service;
        }

        public SolicitarReembolsoDiariaViewModel ObterParaSolicitarReembolso(Guid codigo)
        {
            Entidade = _service.ObterParaSolicitarReembolso(codigo);

            var viewModel = Mapper.Map<SolicitarReembolsoDiariaViewModel>(Entidade);
            viewModel.Codigo = codigo;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public SolicitarReembolsoDiariaViewModel SolicitarReembolso(SolicitarReembolsoDiariaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SolicitarReembolso(viewModel.Codigo, Mapper.Map<DiariaReembolso>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AnalisarReembolsoDiariaViewModel ObterParaAnalisarReembolso(Guid codigo, int diariaReembolsoID)
        {
            var reembolso = _service.ObterParaAnalisarReembolso(codigo, diariaReembolsoID);

            var viewModel = Mapper.Map<AnalisarReembolsoDiariaViewModel>(reembolso);
            viewModel.AdicionarMensagens(reembolso.ObterMensagens());
            return viewModel;
        }

        public AnalisarReembolsoDiariaViewModel Analisar(AnalisarReembolsoDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Analisar(viewModel.Codigo, Mapper.Map<DiariaReembolso>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConsultaDiariaAguardandoPagamentoViewModel InformarPagamento(int diariaReembolsoID, NovoAnexoViewModel anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var reembolso = _service.InformarPagamento(new DiariaReembolso { DiariaReembolsoID = diariaReembolsoID, AnexoPag = Mapper.Map<Anexo>(anexo) }, nomeDoBancoArquivoAtivo, usuarioLogado);

            var viewModel = new ConsultaDiariaAguardandoPagamentoViewModel { EhValido = reembolso.EhValido };
            viewModel.AdicionarMensagens(reembolso.ObterMensagens());
            return viewModel;
        }
    }
}