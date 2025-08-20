namespace Application.Logic.Diaria
{
    using Architecture;
    using global::AutoMapper;
    using System.Collections.Generic;
    using Application.Interfaces.Modules.Diaria;
    using Application.ViewModel.Diaria.Documento;    
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    public class DiariaDocumentoApplication : BaseApplication<DiariaSolicitacao>, IDiariaDocumentoApplication
    {
        private readonly IDiariaDocumentoService service;

        public DiariaDocumentoApplication(IDiariaDocumentoService service)
        {
            this.service = service;
        }

        public EmpenhoDiariaViewModel ObterParaInformarEmpenho(int diariaSolicitacaoID)
        {
            Entidade = service.ObterParaInformarEmpenho(diariaSolicitacaoID);

            var viewModel = Mapper.Map<EmpenhoDiariaViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmpenhoDiariaViewModel InformarEmpenho(EmpenhoDiariaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = service.InformarEmpenho(viewModel.DiariaSolicitacaoID, viewModel.UsuarioIds, Mapper.Map<List<Anexo>>(viewModel.Anexos), viewModel.TipoAssinaturaValorID ?? 0, nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AutorizacaoParaPagamentoDiariaViewModel ObterParaInformarAutorizacaoParaPagamentoDiaria(int diariaSolicitacaoID)
        {
            var documento = service.ObterTextoPadraoAutorizacaoParaPagamento(diariaSolicitacaoID);
            var viewModel = Mapper.Map<AutorizacaoParaPagamentoDiariaViewModel>(documento);
            viewModel.EhValido = documento.EhValido;
            viewModel.AdicionarMensagens(documento.ObterMensagens());
            return viewModel;
        }

        public AutorizacaoParaPagamentoDiariaViewModel InformarAutorizacaoParaPagamento(AutorizacaoParaPagamentoDiariaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.InformarAutorizacaoParaPagamento(viewModel.DiariaSolicitacaoID, viewModel.Descricao, viewModel.PrimeiroUsuarioID ??0, viewModel.SegundoUsuarioID?? 0, viewModel.TipoAssinaturaValorID??0, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}
