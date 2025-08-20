namespace Business.Logic.Fiscalizacao.Postagem
{
    using Application.Interfaces.Modules.Postagem;
    using Application.ViewModel.Fiscalizacao.Postagem;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.Postagem;
    using LinqKit;
    using Logic.Cadastro.Postagem;
    using Repository.Logic.Modules.Fiscalizacao.Auto;
    using Repository.Logic.Modules.IFiscalizacao.Auto;
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Transactions;
    using static System.DateTime;

    public class ControlePostagemAutoInfracaoBusiness : BaseBusiness<AutoInfracao>
    {
        private readonly IAutoInfracaoRepository _repository;
        private Expression<Func<AutoInfracao, bool>> _predicado;
        private RelatorioPostagemBusiness _relatorioPostagemBusiness;

        public ConsultaPostagemAutoInfracao Consulta { get; set; }
        public IQueryable<AutoInfracao> Autos { get; set; }
        public int RelatorioPostagemID { get; protected set; }

        protected RelatorioPostagemBusiness RelatorioPostagemBusiness { get => _relatorioPostagemBusiness ?? (_relatorioPostagemBusiness = new RelatorioPostagemBusiness()); set => _relatorioPostagemBusiness = value; }

        public AutoInfracao Obter(int autoInfracaoID)
        {
            return _repository.Obter(x => x.AutoInfracaoID == autoInfracaoID);
        }

        public ControlePostagemAutoInfracaoBusiness()
        {
            _repository = new AutoInfracaoRepository();
        }

        public IQueryable<AutoInfracao> ObterAutosParaGerarRelatorioPostagem()
        {
            return _repository.ObterSomente(x => x.SituacaoPostagemValorID == ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR && x.ControlePostagemAutoInfracaoID.HasValue && !new[] { ESituacaoAutoInfracao.ARQUIVADO, ESituacaoAutoInfracao.REGULARIZADO, ESituacaoAutoInfracao.SUBSTITUÍDO }.Contains(x.SituacaoValorID));
        }

        public bool ExisteAutosParaGerarRelatorioPostagem()
        {
            EhValido = _repository.Existe(x => x.SituacaoPostagemValorID == ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR && x.ControlePostagemAutoInfracaoID.HasValue && !new[] { ESituacaoAutoInfracao.ARQUIVADO, ESituacaoAutoInfracao.REGULARIZADO, ESituacaoAutoInfracao.SUBSTITUÍDO }.Contains(x.SituacaoValorID));

            if (!EhValido) AdicionarMensagem("Não existe Auto de Infração pendente de postagem!", ETipoMensagem.AVISO);

            return EhValido;
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();
            QtdtItens = ContarPaginacao();
            QtdPaginas = QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA : 0;

            if (QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA > 0) QtdPaginas++;

            if (QtdtItens <= 0) return;

            var inicioPesquisa = PaginaAtual > 0 ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
            Autos = _repository.ObterUtlilizandoPredicadoPaginandoDecrescente(_predicado, r => r.AutoInfracaoID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            _predicado = PredicateBuilder.New<AutoInfracao>();
            _predicado = c => true;

            if (Consulta == null) return;

            Consulta.NumeroProtocolo = Consulta.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(Consulta.NumeroProtocolo))
                _predicado = _predicado.And(c => c.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo || (c.Defesas.Any() && c.Defesas.Any(d => d.DefesaRecurso.Protocolo.NumeroProtocolo == Consulta.NumeroProtocolo)));

            if (!string.IsNullOrEmpty(Consulta.NumeroAR))
                _predicado = _predicado.And(a => a.ControlesPostagem.Any(x => x.NumeroAR.Equals(Consulta.NumeroAR)));

            if (Consulta.DataInicio.HasValue)
                _predicado = _predicado.And(c => c.DataCadastro >= Consulta.DataInicio);

            if (Consulta.DataFinal.HasValue)
            {
                var dataFim = Consulta.DataFinal.Value.AddDays(1);
                _predicado = _predicado.And(c => c.DataCadastro < dataFim);
            }

            if (Consulta.DataInicioPostagem.HasValue)
                _predicado = _predicado.And(c => c.UltimoControlePostagem.DataPostagem >= Consulta.DataInicioPostagem);

            if (Consulta.DataFinalPostagem.HasValue)
            {
                var dataFim = Consulta.DataFinalPostagem.Value.AddDays(1);
                _predicado = _predicado.And(c => c.UltimoControlePostagem.DataPostagem < dataFim);
            }

            if (Consulta.MunicipioID.HasValue)
                _predicado = _predicado.And(c => c.EnderecoAutuado.MunicipioID == Consulta.MunicipioID || (c.UltimoControlePostagem.MunicipioID == Consulta.MunicipioID));

            if (!string.IsNullOrEmpty(Consulta.NomeAutuado))
                _predicado = _predicado.And(x => x.NomeAutuado.Contains(Consulta.NomeAutuado));

            if (!string.IsNullOrEmpty(Consulta.CpfCnpj))
            {
                Consulta.CpfCnpj = Consulta.CpfCnpj.RemoveMascara();
                _predicado = _predicado.And(c => c.CpfCnpj.Equals(Consulta.CpfCnpj));
            }

            if (Consulta.FiscalPessoaID.HasValue)
                _predicado = _predicado.And(c => c.FiscalPessoaID == Consulta.FiscalPessoaID);

            if (Consulta.SituacaoValorID.HasValue)
                _predicado = _predicado.And(c => c.SituacaoValorID == (ESituacaoAutoInfracao)Consulta.SituacaoValorID);

            if (Consulta.SituacaoPostagemValorID.HasValue)
                _predicado = _predicado.And(c => c.SituacaoPostagemValorID == (ESituacaoPostagem)Consulta.SituacaoPostagemValorID);

            if (Consulta.MotivoDevolucaoARID > 0)
                _predicado = _predicado.And(t => t.ControlesPostagem.Any(x => x.MotivosDevolucaoAR.Any(m => m.MotivoDevolucaoARID == Consulta.MotivoDevolucaoARID)));

            if (Consulta.TipoLocalMotivoFiscalizacaoID.HasValue)
                _predicado = _predicado.And(c => c.IrregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.TipoLocalMotivoFiscalizacaoID == Consulta.TipoLocalMotivoFiscalizacaoID);
        }

        protected override int ContarPaginacao()
        {
            return _repository.ContarUtilizandoPredicado(_predicado);
        }

        private bool ValidarGeracaoRelatorioPostagem(DateTime dataPostagem)
        {
            ExisteAutosParaGerarRelatorioPostagem();
            if (dataPostagem != MinValue) return EhValido;

            AdicionarQuebraDeRegra("Informe uma Data de postagem válida!");
            return EhValido;
        }

        public void GerarRelatorioPostagem(DateTime dataPostagem)
        {
            if (!ValidarGeracaoRelatorioPostagem(dataPostagem)) return;

            using (var scope = new TransactionScope())
            {
                var autos = ObterAutosParaGerarRelatorioPostagem();

                RelatorioPostagemBusiness.UsuarioLogado = UsuarioLogado;
                RelatorioPostagemBusiness.Entidade = new RelatorioPostagem { DataPostagem = dataPostagem };
                RelatorioPostagemBusiness.Inserir();
                EhValido = RelatorioPostagemBusiness.EhValido;
                if (!EhValido)
                {
                    AdicionarMensagens(RelatorioPostagemBusiness.ObterMensagens());
                    scope.Dispose();
                    return;
                }

                foreach (var auto in autos)
                {
                    auto.SituacaoPostagemValorID = ESituacaoPostagem.ENVIADO_AOS_CORREIOS;
                    auto.UltimoControlePostagem.DataPostagem = dataPostagem;
                    auto.UltimoControlePostagem.UsuarioPostagemID = UsuarioLogado.UsuarioID;
                    auto.UltimoControlePostagem.RelatorioPostagemID = RelatorioPostagemBusiness.Entidade.RelatorioPostagemID;
                    EhValido = _repository.Atualizar(auto);
                    if (!EhValido) break;
                }

                if (EhValido)
                {
                    RelatorioPostagemID = RelatorioPostagemBusiness.Entidade.RelatorioPostagemID;
                    AdicionarMensagem("Relatório de Postagem do Auto de Infração gerado com sucesso!", ETipoMensagem.SUCESSO);
                    scope.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível gerar o Relatório de Postagem do Auto de Infração!", ETipoMensagem.ERRO);
                    EhValido = false;
                    scope.Dispose();
                }
            }
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public bool PodeInformarNumeroAR(int autoInfracaoID)
        {
            Entidade = Obter(autoInfracaoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Auto de infração não encontrado!");
                return EhValido;
            }

            Entidade.VerificaSePodeInformarNumeroAR();

            if (!Entidade.EhValido)
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());

            return EhValido;
        }

        public void InformarNumeroAR(InformarNumeroARViewModel viewModel, IControlePostagemApplication controlePostagemApp)
        {
            if (!PodeInformarNumeroAR(viewModel.AutoInfracaoID ?? 0)) return;

            using (var transacao = new TransactionScope())
            {
                InformarNumeroAR(controlePostagemApp, viewModel);
                if (!EhValido) return;

                Entidade.ControlePostagemAutoInfracaoID = viewModel.ControlePostagemID;
                Entidade.AtribuirSituacaoPostagem(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR, UsuarioLogado.UsuarioID);
                EhValido = _repository.Atualizar(Entidade);
                if (EhValido) transacao.Complete();
            }

            AdicionarMensagem(EhValido ? $"Número do AR: {viewModel.NumeroAR} informado com sucesso!" : "Não foi possível informar o Número do AR!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        public bool PodeReceberAR(int autoInfracaoID)
        {
            Entidade = Obter(autoInfracaoID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Auto de infração não encontrado!");
                return EhValido;
            }

            if (Entidade.SituacaoPostagemValorID != ESituacaoPostagem.ENVIADO_AOS_CORREIOS)
            {
                AdicionarQuebraDeRegra("Ainda não foi enviado aos correios! Não é possível receber!");
                return EhValido;
            }

            if (Entidade.ControlePostagemAutoInfracaoID.HasValue) return EhValido;

            AdicionarQuebraDeRegra("Ainda não foi informado o AR! Não é possível receber");
            return EhValido;
        }

        public void ReceberAR(ReceberARViewModel viewModel, string nomeDoBancoArquivoAtivo, IControlePostagemApplication controlePostagemApp)
        {
            if (!PodeReceberAR(viewModel.AutoInfracaoID)) return;

            using (var transacao = new TransactionScope())
            {
                ReceberAR(viewModel, Entidade.UltimoControlePostagem.ControlePostagemID, nomeDoBancoArquivoAtivo, controlePostagemApp);
                if (!EhValido) return;

                Entidade.AtribuirSituacaoPostagem(viewModel.RecebeuAR == EBoleano.SIM ? ESituacaoPostagem.RECEBIDO_AR : ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO, UsuarioLogado.UsuarioID);
                EhValido = _repository.Atualizar(Entidade);
                if (EhValido) transacao.Complete();
            }

            AdicionarMensagem(EhValido ? $"AR ({Entidade.UltimoControlePostagem.NumeroARComMascara}) recebida com sucesso!" : $"Erro ao receber o AR! ({Entidade.UltimoControlePostagem.NumeroARComMascara})!", EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
        }

        private void ReceberAR(ReceberARViewModel viewModel, int controlePostagemID, string nomeDoBancoArquivoAtivo, IControlePostagemApplication controlePostagemApp)
        {
            viewModel.ControlePostagemID = controlePostagemID;
            viewModel = viewModel.RecebeuAR == EBoleano.SIM ? controlePostagemApp.ReceberAR(viewModel, nomeDoBancoArquivoAtivo, UsuarioLogado) : controlePostagemApp.ReceberARSemAnexo(viewModel, UsuarioLogado);
            if (viewModel.EhValido) return;

            EhValido = false;
            AdicionarMensagens(viewModel.ObterMensagens());
        }
        private void InformarNumeroAR(IControlePostagemApplication controlePostagemApp, InformarNumeroARViewModel viewModel)
        {
            viewModel.Nome = Entidade.NomeAutuado;
            var informarNumeroARPostagemViewModel = controlePostagemApp.InformarNumeroAR(viewModel, UsuarioLogado);
            if (informarNumeroARPostagemViewModel.EhValido)
            {
                viewModel.ControlePostagemID = informarNumeroARPostagemViewModel.ControlePostagemID;
                return;
            }

            EhValido = false;
            AdicionarMensagens(informarNumeroARPostagemViewModel.ObterMensagens());
        }
    }
}