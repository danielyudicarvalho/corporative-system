namespace Application.Logic.Fiscalizacao.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using System;
    using Application.ViewModel.Fiscalizacao.Auto.Visualizar;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto;
    using global::AutoMapper;
    using Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Fiscalizacao.Auto;
    using ViewModel.Fiscalizacao.Postagem;
    using ViewModel.Processo.AutoInfracao.Novo;
    using Domain.Architecture;
    public class AutoInfracaoApplication : BaseApplication<AutoInfracao>, IAutoInfracaoApplication
    {
        private readonly IAutoInfracaoRepository repository;
        private readonly IAutoInfracaoService service;

        private string UrlRelatorioInstrucao => "Fiscalizacao/Auto/InstrucaoAutoInfracao";

        public AutoInfracaoApplication(IAutoInfracaoRepository repository, IAutoInfracaoService service)
        {
            this.repository = repository;
            this.service = service;
        }

        public VisualizarAutoInfracaoViewModel ObterPorID(int id)
        {
            return Mapper.Map<VisualizarAutoInfracaoViewModel>(repository.ObterPorID(id));
        }

        public VisualizarAutoInfracaoViewModel ObterPorNumero(Guid numero)
        {
            return Mapper.Map<VisualizarAutoInfracaoViewModel>(repository.ObterPorNumero(numero));
        }

        public InstrucaoAtuoInfracaoViewModel Instruir(InstrucaoAtuoInfracaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = service.Instruir(viewModel.AutoInfracaoID, viewModel.Descricao, Mapper.Map<List<Anexo>>(viewModel.Anexos), nomeBanco, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarAutoInfracaoViewModel CancelarInstrucao(int autoInfracaoID, int autoInfracaoInstrucaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.CancelarInstrucao(autoInfracaoID, autoInfracaoInstrucaoID, usuarioLogado);
            var viewModel = Mapper.Map<VisualizarAutoInfracaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<ResultadoConsultaAIAguardandoAssinaturaViewModel> ObterAutosAguardandoAssinaturaPorFiscalID(int fiscalPessoaID)
        {
            return Mapper.Map<List<ResultadoConsultaAIAguardandoAssinaturaViewModel>>(repository.ObterAutosAguardandoAssinaturaPorFiscalID(fiscalPessoaID));
        }

        public List<AutoInfracaoGerarProcessoViewModel> ObterAutosParaGerarProcesso()
        {
            return Mapper.Map<List<AutoInfracaoGerarProcessoViewModel>>(repository.ObterParaGerarProcesso().ToList());
        }

        public GerarProcessoAutoInfracaoViewModel ObterParaGerarProcesso(int autoInfracaoID)
        {
            var autoInfracao = service.ObterParaGerarProcesso(autoInfracaoID);

            var viewModel = Mapper.Map<GerarProcessoAutoInfracaoViewModel>(autoInfracao);
            viewModel.EhValido = autoInfracao.EhValido;
            viewModel.AdicionarMensagens(autoInfracao.ObterMensagens());
            return viewModel;
        }

        public ConsultaPostagemAutoInfracaoViewModel CancelarNumeroAR(int autoInfracaoID, ConsultaPostagemAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var autoInfracao = service.CancelarNumeroAR(autoInfracaoID, usuarioLogado);

            viewModel.EhValido = autoInfracao.EhValido;
            viewModel.AdicionarMensagens(autoInfracao.ObterMensagens());
            return viewModel;
        }

        public ReceberARViewModel ObterParaInformarDevolucaoARRecebido(int autoInfracaoID)
        {
            Entidade = service.ObterParaInformarDevolucaoARRecebido(autoInfracaoID);

            var viewModel = new ReceberARViewModel
            {
                AutoInfracaoID = Entidade.AutoInfracaoID,
                AutoInfracao = Entidade,
                EhValido = Entidade.EhValido
            };
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ReceberARViewModel InformarDevolucaoARRecebido(ReceberARViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var receberAR = Mapper.Map<ReceberAR>(viewModel);
            receberAR.Anexo = Mapper.Map<Anexo>(viewModel.Anexo);

            Entidade = service.InformarDevolucaoARRecebido(viewModel.AutoInfracaoID, nomeDoBancoArquivoAtivo, receberAR, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.AutoInfracao = Entidade;
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioInstrucaoAutoInfracao(int autoInfracaoInstrucaoID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = UrlRelatorioInstrucao
            };
            relatorio.AdicionarParametro("autoInfracaoInstrucaoID", autoInfracaoInstrucaoID.ToString());

            return relatorio;
        }

        public ComplementarDefesaInstrucaoAIViewModel ComplementarDefesa(ComplementarDefesaInstrucaoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.ComplementarDefesa(Mapper.Map<AutoInfracaoComplementacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ComplementarDefesaInstrucaoAIViewModel ComplementarInstrucao(ComplementarDefesaInstrucaoAIViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = service.ComplementarInstrucao(Mapper.Map<AutoInfracaoComplementacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarAutoInfracaoViewModel CancelarComplementacao(int autoInfracaoID, int autoInfracaoComplementacaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.CancelarComplementacao(autoInfracaoID, autoInfracaoComplementacaoID, usuarioLogado);
            var viewModel = Mapper.Map<VisualizarAutoInfracaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}