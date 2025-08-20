namespace Domain.Logic.Services.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Cadastro.PF.Profissional;
    using Interfaces.Repository.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class SolicitacaoBaixaAnuidadeService : BaseService<SolicitacaoBaixaAnuidade>, ISolicitacaoBaixaAnuidadeService
    {
        private new readonly ISolicitacaoBaixaAnuidadeRepository _repository;
        private readonly IFeriadoRepository _feriadoRepository;
        private readonly IProtocoloService _protocoloService;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IAnexoService _anexoService;

        public SolicitacaoBaixaAnuidadeService(ISolicitacaoBaixaAnuidadeRepository repository, IFeriadoRepository feriadoRepository, IProtocoloService protocoloService,
             IProfissionalSistemaRepository profissionalSistemaRepository, ICriterioCobrancaRepository criterioCobrancaRepository, IAnexoService anexoService) : base(repository)
        {
            _repository = repository;
            _feriadoRepository = feriadoRepository;
            _protocoloService = protocoloService;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _anexoService = anexoService;
        }

        public List<SolicitacaoBaixaAnuidadeParcela> MontarParcelas(int quantidadeDeParcelas, DateTime dataDoPrimeiroVencimento, UsuarioLogado usuarioLogado)
        {
            var parcelas = new List<SolicitacaoBaixaAnuidadeParcela>();
            var dataVencimento = dataDoPrimeiroVencimento;

            for (var i = 1; i <= quantidadeDeParcelas; i++)
            {
                var parcela = new SolicitacaoBaixaAnuidadeParcela
                {
                    NumeroParcela = i,
                    DataVencimento = dataVencimento,
                    SituacaoValorID = ESituacaoSolicitacaoBaixaAnuidadeParcela.ATIVA,
                    UsuarioLogado = usuarioLogado
                };
                parcelas.Add(parcela);

                if (i < quantidadeDeParcelas) dataVencimento = _feriadoRepository.ObterDiaUtilMaisProximo(dataVencimento.AddDays(30));
            }

            return parcelas;
        }

        public SolicitacaoBaixaAnuidade Obter(int solicitacaoBaixaAnuidadeID)
        {
            return _repository.ObterPorID(solicitacaoBaixaAnuidadeID);
        }

        public SolicitacaoBaixaAnuidade PodeRealizarSolicitacao(ProfissionalSistema profissionalSistema)
        {
            var solicitacaoBaixaAnuidade = new SolicitacaoBaixaAnuidade();
            if (profissionalSistema == null)
                solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra("Obrigatório informar o profissional do sistema!");
            else
            {
                //profissionalSistema.ProfissionalEsta(ESituacaoProfissionalSistema.ATIVO);
                profissionalSistema.VerificaSePossuiSolicitacaoBaixaAnuidadeComParcelamentoEmAberto();
                if (!profissionalSistema.EhValido)
                {
                    solicitacaoBaixaAnuidade.EhValido = false;
                    solicitacaoBaixaAnuidade.AdicionarMensagens(profissionalSistema.ObterMensagens());
                    return solicitacaoBaixaAnuidade;
                }

                var anosExibicao = profissionalSistema.ObterExerciciosParaBaixaDeAnuidadePagaEmOutroCrea();
                if (anosExibicao.Any()) return solicitacaoBaixaAnuidade;

                solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra($"O profissional {profissionalSistema.Nome} não possui anuidades para informar pagamento!");
            }

            return solicitacaoBaixaAnuidade;
        }

        public int ObterQuantidadeMaximaDeParcelas(ETipoCriterioCobrancaAnuidade tipoCriterioCobrancaAnuidade)
        {
            var criterio = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)tipoCriterioCobrancaAnuidade, Today.Year);
            return criterio?.QuantidadeMaximaParcelamento ?? 0;
        }

        public SolicitacaoBaixaAnuidade Inserir(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (!solicitacaoBaixaAnuidade.EstadoValido()) return solicitacaoBaixaAnuidade;

            var retorno = PodeRealizarSolicitacao(_profissionalSistemaRepository.ObterPorID(solicitacaoBaixaAnuidade.ProfissionalSistemaID));
            if (!retorno.EhValido)
            {
                solicitacaoBaixaAnuidade.EhValido = false;
                solicitacaoBaixaAnuidade.AdicionarMensagens(retorno.ObterMensagens());
                return solicitacaoBaixaAnuidade;
            }

            var totalParcelas = solicitacaoBaixaAnuidade.TotalParcelas ?? 1;
            var dataVencimento = solicitacaoBaixaAnuidade.DataDoPrimeiroVencimento ?? solicitacaoBaixaAnuidade.DataDoPagamento;

            if (totalParcelas == 1) solicitacaoBaixaAnuidade.ParcelasJaPagas = new List<int> { 1 };

            solicitacaoBaixaAnuidade.Parcelas = MontarParcelas(totalParcelas, dataVencimento.Value, usuarioLogado);

            foreach (var parcela in solicitacaoBaixaAnuidade.Parcelas)
            {
                parcela.GerarHistorico();
                if (solicitacaoBaixaAnuidade.ParcelasJaPagas.All(pp => pp != parcela.NumeroParcela)) continue;
                parcela.AguardarAprovacao();

                if (parcela.EhValido) continue;

                solicitacaoBaixaAnuidade.EhValido = false;
                solicitacaoBaixaAnuidade.AdicionarMensagens(parcela.ObterMensagens());
            }

            if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;

            solicitacaoBaixaAnuidade.TotalParcelas = totalParcelas;
            solicitacaoBaixaAnuidade.TotalParcelasPagas = 0;
            solicitacaoBaixaAnuidade.SituacaoValorID = ESituacaoSolicitacaoBaixaAnuidade.ATIVA;
            solicitacaoBaixaAnuidade.DataCadastro = Now;
            solicitacaoBaixaAnuidade.UsuarioCadastroID = usuarioLogado.UsuarioID;

            using (var ts = new TransactionScope())
            {
                var protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.Baixa_Anuidade);
                if (!protocolo.EhValido)
                {
                    solicitacaoBaixaAnuidade.EhValido = false;
                    solicitacaoBaixaAnuidade.AdicionarMensagens(protocolo.ObterMensagens());
                    return solicitacaoBaixaAnuidade;
                }

                solicitacaoBaixaAnuidade.Protocolo = protocolo;
                solicitacaoBaixaAnuidade.EhValido = _repository.Inserir(solicitacaoBaixaAnuidade);

                if (solicitacaoBaixaAnuidade.EhValido) SalvarAnexos(solicitacaoBaixaAnuidade, solicitacaoBaixaAnuidade.Anexos, nomeDoBancoArquivoAtivo, usuarioLogado);

                if (solicitacaoBaixaAnuidade.EhValido) ts.Complete();
            }

            solicitacaoBaixaAnuidade.AdicionarMensagem(solicitacaoBaixaAnuidade.EhValido ? $"Solicitação realizada com sucesso, número do protocolo {solicitacaoBaixaAnuidade.Protocolo.ProtocoloFormatado}!" : "Não foi possível realizar a solicitação!", solicitacaoBaixaAnuidade.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return solicitacaoBaixaAnuidade;
        }

        public SolicitacaoBaixaAnuidade PodeInformarPagamentoParcela(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            if (solicitacaoBaixaAnuidade == null)
            {
                solicitacaoBaixaAnuidade = new SolicitacaoBaixaAnuidade { EhValido = false };
                solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra("Informe a solicitação!");
            }
            else
            {
                solicitacaoBaixaAnuidade.VerificaSeEstaComSituacao(ESituacaoSolicitacaoBaixaAnuidade.ATIVA);
                solicitacaoBaixaAnuidade.VerificaSePodeInformarPagamentoDeParcelas();
            }

            return solicitacaoBaixaAnuidade;
        }

        public SolicitacaoBaixaAnuidade InformarPagamentoParcela(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidadeTela, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var solicitacaoBaixaAnuidade = Obter(solicitacaoBaixaAnuidadeTela.SolicitacaoBaixaAnuidadeID);
            PodeInformarPagamentoParcela(solicitacaoBaixaAnuidade);
            if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;

            solicitacaoBaixaAnuidade = EstadoValidoInformarPagamentoParcela(solicitacaoBaixaAnuidadeTela, solicitacaoBaixaAnuidade);
            if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;

            solicitacaoBaixaAnuidade = AtualizarParcelasJaPagas(solicitacaoBaixaAnuidadeTela, solicitacaoBaixaAnuidade, usuarioLogado);
            if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;

            using (var ts = new TransactionScope())
            {
                solicitacaoBaixaAnuidade.EhValido = _repository.Atualizar(solicitacaoBaixaAnuidade);
                if (solicitacaoBaixaAnuidade.EhValido) SalvarAnexos(solicitacaoBaixaAnuidade, solicitacaoBaixaAnuidadeTela.Anexos, nomeDoBancoArquivoAtivo, usuarioLogado);

                if (solicitacaoBaixaAnuidade.EhValido) ts.Complete();
            }

            solicitacaoBaixaAnuidade.AdicionarMensagem(solicitacaoBaixaAnuidade.EhValido ? $"Parcela(s) atualizada(s) com sucesso, a(s) parcela(s) {string.Join(",", solicitacaoBaixaAnuidadeTela.ParcelasJaPagas)} está {ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO.Descricao()}!" : "Não foi possível atualizar o parcelamento!", solicitacaoBaixaAnuidade.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return solicitacaoBaixaAnuidade;
        }

        private SolicitacaoBaixaAnuidade EstadoValidoInformarPagamentoParcela(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidadeTela, SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade)
        {
            if (!solicitacaoBaixaAnuidadeTela.ParcelasJaPagas.Any()) solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra("Obrigatório informar as parcelas!");

            if (solicitacaoBaixaAnuidadeTela.Anexos.Any()) return solicitacaoBaixaAnuidade;

            solicitacaoBaixaAnuidade.AdicionarQuebraDeRegra("Obrigatório informar os anexos!");
            return solicitacaoBaixaAnuidade;
        }
        private void SalvarAnexos(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, IEnumerable<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            foreach (var anexo in anexos)
            {
                anexo.UsuarioLogado = usuarioLogado;
                anexo.EhValido = true;
                anexo.NomeTabela = typeof(SolicitacaoBaixaAnuidade).FullName;
                anexo.ChavePrimariaTabela = solicitacaoBaixaAnuidade.SolicitacaoBaixaAnuidadeID;
                _anexoService.Inserir(anexo, nomeBanco, usuarioLogado);

                if (anexo.EhValido) continue;

                solicitacaoBaixaAnuidade.AdicionarMensagens(anexo.ObterMensagens());
                solicitacaoBaixaAnuidade.EhValido = false;
            }
        }
        private SolicitacaoBaixaAnuidade AtualizarParcelasJaPagas(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidadeTela, SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado)
        {
            foreach (var parcela in solicitacaoBaixaAnuidade.Parcelas.Where(p => solicitacaoBaixaAnuidadeTela.ParcelasJaPagas.Any(x => x == p.NumeroParcela)))
            {
                parcela.UsuarioLogado = usuarioLogado;
                parcela.AguardarAprovacao();

                if (parcela.EhValido) continue;

                solicitacaoBaixaAnuidade.EhValido = false;
                solicitacaoBaixaAnuidade.AdicionarMensagens(parcela.ObterMensagens());
            }
            if (!solicitacaoBaixaAnuidade.EhValido) return solicitacaoBaixaAnuidade;

            solicitacaoBaixaAnuidade.VerificaSeParcelasEstaoComSituacaoDeAprovacao(solicitacaoBaixaAnuidadeTela.ParcelasJaPagas, ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO);
            return solicitacaoBaixaAnuidade;
        }
    }
}