namespace Application.Logic.Cadastro.Postagem
{
    using Architecture;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Postagem;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Postagem;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Postagem;

    public class ConsultaRelatorioPostagemApplication : BasePaginacaoPredicadoApplication<ConsultaRelatorioPostagemViewModel, RelatorioPostagem>, IConsultaRelatorioPostagemApplication
    {
        private string UrlRelatorio => "Cadastro/Postagem/ControlePostagem";
        private string UrlRelatorioAR => "Cadastro/Postagem/AR";
        private readonly IRelatorioPostagemRepository _repository;

        public ConsultaRelatorioPostagemApplication(IRelatorioPostagemRepository repository)
        {
            _repository = repository;
        }

        public EmissorDeRelatorio EmitirRelatorio(int relatorioPostagemID)
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("relatorioID", relatorioPostagemID.ToString());
            relatorio.Arquivo = UrlRelatorio;
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioAR(int relatorioPostagemID, string enderecoAplicacao)
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("relatorioPostagemID", relatorioPostagemID.ToString());
            relatorio.AdicionarParametro("EnderecoAplicacao", enderecoAplicacao);
            relatorio.Arquivo = UrlRelatorioAR;
            return relatorio;
        }

        public IList<int> ObterAutosIDs(int relatorioPostagemID)
        {
            return _repository.ObterPorID(relatorioPostagemID).Postagens.Select(x => x.AutoInfracaoID ?? 0).ToList();
        }

        public new ConsultaRelatorioPostagemViewModel ConsultarPaginacao(ConsultaRelatorioPostagemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Relatorios = Mapper.Map<List<ResultadoConsultaRelatorioPostagemViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.RelatorioPostagemID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaRelatorioPostagemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            PreparaOrigem(viewModel);

            // PERIODO DATA CADASTRO
            if (viewModel.DataInicialCadastro.HasValue)
                Predicado = Predicado.And(x => viewModel.DataInicialCadastro <= x.DataPostagem);

            if (viewModel.DataFinalCadastro.HasValue)
                Predicado = Predicado.And(x => x.DataPostagem <= viewModel.DataFinalCadastro);

            // PERIODO DATA POSTAGEM
            if (viewModel.DataInicialPostagem.HasValue)
                Predicado = Predicado.And(x => viewModel.DataInicialPostagem <= x.DataPostagem);

            if (viewModel.DataFinalPostagem.HasValue)
                Predicado = Predicado.And(x => x.DataPostagem <= viewModel.DataFinalPostagem);

            if (viewModel.RelatorioPostagemID.HasValue)
                Predicado = Predicado.And(x => x.RelatorioPostagemID == viewModel.RelatorioPostagemID.Value);

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                // como essa consulta é generica, cada tipo tem que verificar o protocolo da sua entidade
                if (viewModel.Origem == EConsultaRelatorioPostagemOrigem.Auto_Infração)
                {
                    viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                    var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                    Predicado = Predicado.And(x => x.Postagens.Any(p => p.AutoInfracaoID.HasValue && p.AutoInfracao.Protocolo.NumeroProtocolo == viewModel.NumeroProtocolo || p.AutoInfracao.Protocolo.NumeroProtocolo == soNumeros));
                }

                if (viewModel.Origem == EConsultaRelatorioPostagemOrigem.Processo_Administrativo)
                {
                    var numeroProtocoloSemMascara = viewModel.NumeroProtocolo.RemoveMascara();
                    var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                    Predicado = Predicado.And(x => x.Postagens.Any(p => p.ProcessoAdmPostagemID.HasValue && p.ProcessoAdmPostagem.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || p.ProcessoAdmPostagem.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros) || p.ProcessoAdmPostagem.ProcessoAdministrativo.NumeroProtocolo.Equals(numeroProtocoloSemMascara)));
                }
            }

            viewModel.NumeroAR = viewModel.NumeroAR.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroAR))
                Predicado = Predicado.And(x => x.Postagens.Any(p => p.NumeroAR == viewModel.NumeroAR));

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(x => x.Postagens.Any(p => p.ProcessoAdmPostagemID.HasValue && p.ProcessoAdmPostagem.AreaCadastroID == viewModel.AreaID));
        }

        private void PreparaOrigem(ConsultaRelatorioPostagemViewModel viewModel)
        {
            if (!viewModel.Origem.HasValue) return;

            switch (viewModel.Origem)
            {
                case EConsultaRelatorioPostagemOrigem.Auto_Infração:
                    Predicado = Predicado.And(x => x.Postagens.Any(p => p.AutoInfracaoID.HasValue));
                    break;
                case EConsultaRelatorioPostagemOrigem.Processo_Administrativo:
                    Predicado = Predicado.And(x => x.Postagens.Any(p => p.ProcessoAdmPostagemID.HasValue));
                    break;
            }
        }
    }
}