namespace Domain.Logic.Services.Anuidade.Empresa
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using Entities.Galera.Financeiro;
    using Interfaces.Repository.Modules.Anuidade.Empresa;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class AnuidadeEmpresaService : BaseService<AnuidadeEmpresa>, IAnuidadeEmpresaService
    {
        private new readonly IAnuidadeEmpresaRepository _repository;
        private readonly IAnuidadeEmpresaParcelaRepository _parcelaRepository;
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IEmpresaSistemaRepository _empresaSistemaRepository;
        private readonly ITituloFinanceiroRepository _tituloFinanceiroRepository;

        public AnuidadeEmpresaService(IAnuidadeEmpresaRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IEmpresaSistemaRepository empresaSistemaRepository,
            IAnuidadeEmpresaParcelaRepository parcelaRepository, ITituloFinanceiroRepository tituloFinanceiroRepository) : base(repository)
        {
            _repository = repository;
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _empresaSistemaRepository = empresaSistemaRepository;
            _tituloFinanceiroRepository = tituloFinanceiroRepository;
            _parcelaRepository = parcelaRepository;
        }

        public void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var anuidades = MontarAnuidades(titulo, tipoAnuidade, usuarioLogado);
            if (!anuidades.Any())
            {
                titulo.EhValido = false;
                titulo.AdicionarMensagem($"Não foi possível obter a(s) anuidade(s) da Empresa {titulo.Pessoa.Nome}!", ETipoMensagem.INFORMATIVO);
                return;
            }

            titulo.AnuidadesEmpresa = titulo.AnuidadesEmpresa.Union(anuidades).ToList();
            titulo.EhValido = _tituloFinanceiroRepository.Atualizar(titulo);

            var plural = anuidades.Count > 1 ? "s" : string.Empty;
            var anuidadesString = string.Join(",", anuidades.Select(a => a.Ano));

            if (titulo.EhValido)
                titulo.AdicionarMensagemDeSucesso($"Anuidade{plural} de {anuidadesString} da empresa gerada{plural} com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a{plural} anuidade{plural} de {anuidadesString} da empresa!");
        }

        public AnuidadeEmpresa ObterPorID(int anuidadeEmpresaID)
        {
            return _repository.ObterPorID(anuidadeEmpresaID);
        }

        public AnuidadeEmpresa BaixarManual(int tituloID, int numeroParcela, DateTime dataPagamento, decimal valorPago, UsuarioLogado usuarioLogado)
        {
            var anuidade = new AnuidadeEmpresa();
            var anuidades = _repository.ObterAnuidadesAtivaPorTituloID(tituloID).ToList();

            if (!anuidades.Any())
            {
                anuidade.AdicionarQuebraDeRegra("Anuidade da Empresa não encontrada!");
                return anuidade;
            }

            foreach (var anuidadeBD in anuidades)
            {
                var parcela = anuidadeBD.ParcelasAtivas.First(x => x.NumeroParcela == numeroParcela);
                anuidadeBD.BaixarManual(parcela, usuarioLogado.UsuarioID, dataPagamento, valorPago);
                if (anuidadeBD.EhValido)
                {
                    if (anuidadeBD.EmpresaSistema.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA ||
                        !((!anuidadeBD.Titulo.EhRenegociacao && anuidadeBD.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()) || (anuidadeBD.Titulo.EhRenegociacao && anuidadeBD.Titulo.TitulosOrigem.Any(to => to.AnuidadesEmpresa.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()))))) continue;

                    anuidadeBD.EmpresaSistema.AtivarEmpresaPorPagamentoAnuidade(anuidadeBD.TipoAnuidadeValorID, anuidadeBD.Titulo.Solicitacoes.LastOrDefault()?.SolicitacaoID, usuarioLogado.UsuarioID);
                    if (anuidadeBD.EmpresaSistema.EhValido) continue;

                    anuidade.AdicionarQuebrasDeRegra(anuidadeBD.EmpresaSistema.ObterMensagens());
                    break;
                }

                anuidade.AdicionarQuebrasDeRegra(anuidadeBD.ObterMensagens());
                break;
            }

            if (!anuidade.EhValido) return anuidade;

            var anos = string.Join(",", anuidades.Select(a => a.Ano));

            if (_repository.AtualizarTodos(anuidades))
                anuidade.AdicionarMensagemDeSucesso($"Parcela nº {numeroParcela} do(s) Exercício(s) {anos} baixada(s) com sucesso!");
            else
                anuidade.AdicionarQuebraDeRegra($"Não foi possível Baixar a Parcela nº {numeroParcela} do(s) Exercício(s) de {anos}!");

            return anuidade;
        }

        public AnuidadeEmpresa Cancelar(int anuidadeEmpresaID, UsuarioLogado usuarioLogado)
        {
            var anuidade = ObterValidandoPorID(anuidadeEmpresaID);

            if (!anuidade.EhValido) return anuidade;

            if (anuidade.Titulo != null && anuidade.Titulo.SituacaoValorID != ESituacaoTitulo.CANCELADO)
            {
                if (anuidade.Titulo.EhRenegociacao)
                {
                    anuidade.AdicionarQuebraDeRegra("Esta Anuidade está renegociada, portanto deve ser cancelada pelo cancelamento de renegociação!");
                    return anuidade;
                }

                anuidade.Titulo.Cancelar(usuarioLogado.UsuarioID);
                if (!anuidade.Titulo.EhValido)
                {
                    anuidade.AdicionarQuebrasDeRegra(anuidade.Titulo.ObterMensagens());
                    return anuidade;
                }
            }

            anuidade.Cancelar(usuarioLogado.UsuarioID);
            if (!anuidade.EhValido) return anuidade;

            if (_repository.Atualizar(anuidade))
                anuidade.AdicionarMensagemDeSucesso($"Anuidade do exercício {anuidade.Ano} cancelada com sucesso!");
            else
                anuidade.AdicionarQuebraDeRegra($"Não foi possível cancelar a anuidade do exercício {anuidade.Ano}!");

            return anuidade;
        }

        public AnuidadeEmpresa Prescrever(int anuidadeEmpresaID, UsuarioLogado usuarioLogado)
        {
            var anuidade = ObterValidandoPorID(anuidadeEmpresaID);

            if (!anuidade.EhValido) return anuidade;

            anuidade.AtribuirSituacaoPrescritaCreditoCancelandoTituloFinanceiro(usuarioLogado.UsuarioID);

            if (!anuidade.EhValido) return anuidade;

            anuidade.EhValido = _repository.Atualizar(anuidade);

            if (anuidade.EhValido)
                anuidade.AdicionarMensagemDeSucesso($"Anuidade do exercício {anuidade.Ano} prescrita com sucesso!");
            else
                anuidade.AdicionarQuebraDeRegra($"Não foi possível prescrever a anuidade do exercício {anuidade.Ano}!");

            return anuidade;
        }

        public void InserirAnuidadeEmAbertoSistemaLegado(Titulo titulo, int ano, List<int> anos, List<BoletoGaleraPoco> boletos)
        {
            var empresaSistema = _empresaSistemaRepository.ObterPorID(titulo.PessoaID);
            var anuidadeEmpresa = new AnuidadeEmpresa
            {
                TituloID = titulo.TituloID,
                Ano = ano,
                DataPagamento = boletos.Where(b => b.Retorno != null).Max(b => b.Retorno.DataPagamento),
                EmpresaSistemaID = titulo.PessoaID,
                FaixaCriterioCobrancaID = ObterFaixaCriterioCobranca(ano, anos, empresaSistema).FaixaCriterioCobrancaID,
                TotalParcelas = titulo.TotalParcelas,
                EhParcelamento = titulo.TotalParcelas > 1,
                Parcelas = boletos.Select(b => new AnuidadeEmpresaParcela().MontaParcela(b)).ToList(),
                DataCadastro = Now,
                UsuarioCadastroID = BaseEntity.UsuarioSistemaID,
                TipoAnuidadeValorID = ETipoAnuidade.Integral,
                SituacaoValorID = ESituacaoAnuidade.ATIVA
            };
            anuidadeEmpresa.TotalParcelasPagas = anuidadeEmpresa.Parcelas.Count(p => p.ParcelaEstaPaga);
            anuidadeEmpresa.EstadoValido();

            if (titulo.TituloID == 0 ? empresaSistema.PossuiAnuidade(ESituacaoAnuidade.ATIVA, ano, ETipoAnuidade.Integral) : empresaSistema.PossuiAnuidade(ESituacaoAnuidade.ATIVA, ano, ETipoAnuidade.Integral, titulo.TituloID)) return;

            titulo.EhValido = _repository.Inserir(anuidadeEmpresa);
        }

        public void AtualizarAnuidadeEParcelas(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var anuidade = titulo.AnuidadesEmpresaAtivas.FirstOrDefault(x => x.TituloID == titulo.TituloID);

            if (anuidade == null)
            {
                InserirPorTitulo(titulo, tipoAnuidade, usuarioLogado);
                return;
            }

            anuidade.TotalParcelas = titulo.Guias.Where(x => x.SituacaoValorID == ESituacaoGuia.ATIVO).Max(x => x.NumeroParcela);

            if (new[] { ETipoAnuidade.Proporcional_de_Interrupção, ETipoAnuidade.Complementar }.Contains(tipoAnuidade) && anuidade.EhParcelamento && anuidade.ParcelasAtivas.Any(p => p.ParcelaEstaPaga))
            {
                foreach (var item in anuidade.ParcelasAtivas.Where(t => !t.ParcelaEstaPaga))
                {
                    if (!item.GuiasAtivas.Any())
                        anuidade.CancelarParcela(item, usuarioLogado.UsuarioID);
                }
            }

            foreach (var boleto in titulo.Guias.Where(b => b.BoletoID.HasValue).Select(x => x.Boleto).Distinct())
            {
                if (boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)
                {
                    var ap = anuidade.ParcelasAtivas.FirstOrDefault(x => x.BoletoID == boleto.BoletoID);
                    if (ap != null) anuidade.CancelarParcela(ap, usuarioLogado.UsuarioID);
                }

                if (boleto.SituacaoValorID != ESituacaoBoleto.PENDENTE) continue;

                var guia = boleto.Guias.First();
                anuidade.AdicionarParcela(new AnuidadeEmpresaParcela(guia.DataVencimento, 0, boleto.BoletoID, guia.NumeroParcela));
            }

            foreach (var guia in titulo.GuiasAtivas.Where(x => x.Boleto == null).GroupBy(x => x.NumeroParcela))
            {
                if (anuidade.ParcelasAtivas.Any(x => x.NumeroParcela == guia.Key && x.DataVencimento == guia.First().DataVencimento)) continue;

                anuidade.AdicionarParcela(new AnuidadeEmpresaParcela(titulo.ObterGuiasAtivasPorExercicioEParcela(anuidade.Ano, guia.Key).Where(x => x.Boleto == null).ToList()));
            }

            anuidade.TotalParcelas = anuidade.ParcelasAtivas.Count();
            anuidade.TotalParcelasPagas = anuidade.ParcelasAtivas.Count(x => x.ParcelaEstaPaga);
            anuidade.TipoAnuidadeValorID = tipoAnuidade;

            if (anuidade.EhValido) anuidade.EhValido = _repository.Atualizar(anuidade);

            if (anuidade.EhValido)
                titulo.AdicionarMensagemDeSucesso($"Anuidade do exercício de {anuidade.Ano} e suas parcelas foram atualizadas com sucesso!");
            else
            {
                titulo.AdicionarQuebraDeRegra($"Não foi possível atualizar a anuidade do exercício de {anuidade.Ano}!");
                titulo.AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
            }
        }

        public List<AnuidadeEmpresa> MontarAnuidades(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var anuidades = new List<AnuidadeEmpresa>();

            //Título de renegociação
            if (titulo.TitulosOrigem.Any())
                anuidades.AddRange(titulo.TitulosOrigem.Select(m => MontarAnuidadePorAno(titulo, m.AnuidadesEmpresa?.LastOrDefault()?.Ano ?? m.DataVencimento.Value.Year, m.AnuidadesEmpresa?.LastOrDefault()?.TipoAnuidadeValorID ?? tipoAnuidade, usuarioLogado)));
            else
                anuidades.Add(MontarAnuidadePorCriterioCobrancaID(titulo, titulo.Guias.First().CriterioCobrancaID, tipoAnuidade, usuarioLogado));

            anuidades = anuidades.Where(a => a.EhValido).ToList();
            return anuidades;
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado)
        {
            anuidadeEmpresaParcela.BaixarPorRetornoAutomatico(usuarioLogado.UsuarioID);
            if (!anuidadeEmpresaParcela.EhValido) return;

            if (anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.SituacaoEmpresaSistemaValorID != ESituacaoEmpresaSistema.ATIVA
                && ((!anuidadeEmpresaParcela.AnuidadeEmpresa.Titulo.EhRenegociacao && anuidadeEmpresaParcela.AnuidadeEmpresa.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()) || (anuidadeEmpresaParcela.AnuidadeEmpresa.Titulo.EhRenegociacao && anuidadeEmpresaParcela.AnuidadeEmpresa.Titulo.TitulosOrigem.Any(to => to.AnuidadesEmpresa.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao())))))
            {
                anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.AtivarEmpresaPorPagamentoAnuidade(anuidadeEmpresaParcela.AnuidadeEmpresa.TipoAnuidadeValorID, anuidadeEmpresaParcela.AnuidadeEmpresa.Titulo.Solicitacoes.LastOrDefault()?.SolicitacaoID, usuarioLogado.UsuarioID);
                if (!anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.EhValido)
                {
                    anuidadeEmpresaParcela.AdicionarQuebrasDeRegra(anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.ObterMensagens());
                    return;
                }
            }

            anuidadeEmpresaParcela.AnuidadeEmpresa.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioLogado.UsuarioID);

            if (_parcelaRepository.Atualizar(anuidadeEmpresaParcela))
                anuidadeEmpresaParcela.AdicionarMensagemDeSucesso($"Parcela Nº {anuidadeEmpresaParcela.NumeroParcela} da anuidade de {anuidadeEmpresaParcela.AnuidadeEmpresa.Ano} da empresa {anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.Nome} atualizada com sucesso!");
            else
                anuidadeEmpresaParcela.AdicionarQuebraDeRegra($"Não foi possível atualizar a parcela Nº {anuidadeEmpresaParcela.NumeroParcela} da anuidade de {anuidadeEmpresaParcela.AnuidadeEmpresa.Ano} do profissional {anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.Nome}!");
        }

        public void AtualizarParaNovoBoleto(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado)
        {
            var novoBoleto = anuidadeEmpresaParcela.Boleto.Guias.FirstOrDefault()?.BoletoSubstituto ?? anuidadeEmpresaParcela.Boleto.BoletoOrigemResidual;
            if (novoBoleto == null)
            {
                anuidadeEmpresaParcela.AdicionarQuebraDeRegra($"Não foi possível localizar o boleto pendente para a parcela Nº {anuidadeEmpresaParcela.NumeroParcela} da anuidade de {anuidadeEmpresaParcela.AnuidadeEmpresa.Ano} da empresa {anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.Nome}!");
                return;
            }

            anuidadeEmpresaParcela.BoletoID = novoBoleto.BoletoID;
            anuidadeEmpresaParcela.DataAtualizacao = Now;
            anuidadeEmpresaParcela.UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            anuidadeEmpresaParcela.EhValido = _parcelaRepository.Atualizar(anuidadeEmpresaParcela);

            if (anuidadeEmpresaParcela.EhValido)
                anuidadeEmpresaParcela.AdicionarMensagemDeSucesso($"Parcela Nº {anuidadeEmpresaParcela.NumeroParcela} da anuidade de {anuidadeEmpresaParcela.AnuidadeEmpresa.Ano} da empresa {anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.Nome} atualizada com sucesso!");
            else
                anuidadeEmpresaParcela.AdicionarQuebraDeRegra($"Não foi possível atualizar a parcela Nº {anuidadeEmpresaParcela.NumeroParcela} da anuidade de {anuidadeEmpresaParcela.AnuidadeEmpresa.Ano} da empresa {anuidadeEmpresaParcela.AnuidadeEmpresa.EmpresaSistema.Nome}!");
        }

        public void InserirParcelasDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            foreach (var anuidadeEmpresa in titulo.AnuidadesEmpresaAtivas)
            {
                foreach (var parcela in anuidadeEmpresa.ParcelasAtivas) parcela.Cancelar(usuarioLogado.UsuarioID);

                anuidadeEmpresa.GerarParcelas(titulo);
                if (!anuidadeEmpresa.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
                    return;
                }

                anuidadeEmpresa.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioLogado.UsuarioID);
            }
        }

        public AnuidadeEmpresa AtualizarAnuidadeParcelaBaixadaAutomatica(int empresaSistemaID, UsuarioLogado usuarioLogado)
        {
            var anuidadeEmpresa = new AnuidadeEmpresa();
            var empresa = _empresaSistemaRepository.ObterEmpresaPorID(empresaSistemaID);
            if (empresa == null)
            {
                anuidadeEmpresa.AdicionarQuebraDeRegra("Empresa do sistema não encontrada!");
                return anuidadeEmpresa;
            }

            empresa.VerificaSeAnuidadePossuiParcelasBaixadasAutomaticasSemDataDePagamento();

            if (!empresa.EhValido)
            {
                anuidadeEmpresa.AdicionarQuebrasDeRegra(empresa.ObterMensagens());
                return anuidadeEmpresa;
            }

            foreach (var anuidade in empresa.AnuidadesEmpresaValidas.Where(a => a.ParcelasAtivas.Any(p => p.PodeSerBaixadaPorRetornoBancario)))
            {
                foreach (var parcela in anuidade.ParcelasAtivas.Where(p => p.PodeSerBaixadaPorRetornoBancario))
                {
                    AtualizarAnuidadeParcelaBaixadaAutomatica(parcela, usuarioLogado);
                    if (parcela.EhValido)
                        anuidadeEmpresa.AdicionarMensagens(parcela.ObterMensagens());
                    else
                        anuidadeEmpresa.AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                }
            }

            return anuidadeEmpresa;
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaEmpresa, UsuarioLogado usuarioLogado)
        {
            var parcelas = _parcelaRepository.ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas().OrderBy(p => p.AnuidadeEmpresa.EmpresaSistema.Nome);
            foreach (var parcela in parcelas)
            {
                AtualizarAnuidadeParcelaBaixadaAutomatica(parcela, usuarioLogado);
                processamentoAnuidadeParcelaEmpresa(parcela.AnuidadeEmpresaParcelaID, parcela.EhValido, parcela.ObterMensagensPorExtenso());
            }
        }

        private AnuidadeEmpresa MontarAnuidadePorAno(Titulo titulo, int ano, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.Anuidade_PJ, ano);
            return MontarAnuidade(titulo, criterioCobranca, tipoAnuidade, ano, usuarioLogado);
        }
        private AnuidadeEmpresa MontarAnuidadePorCriterioCobrancaID(Titulo titulo, int criterioCobrancaID, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var criterioCobranca = _criterioCobrancaRepository.ObterPorID(criterioCobrancaID);
            return MontarAnuidade(titulo, criterioCobranca, tipoAnuidade, criterioCobranca.AnoReferencia, usuarioLogado);
        }
        private AnuidadeEmpresa MontarAnuidade(Titulo titulo, CriterioCobranca criterioCobranca, ETipoAnuidade tipoAnuidade, int ano, UsuarioLogado usuarioLogado)
        {
            var empresaSistema = _empresaSistemaRepository.ObterPorID(titulo.PessoaID);
            var anuidadeEmpresa = new AnuidadeEmpresa { EmpresaSistema = empresaSistema, Titulo = titulo, Ano = ano, TipoAnuidadeValorID = tipoAnuidade };

            if (titulo.RecuperacoesCreditos.Any())
            {
                anuidadeEmpresa.AdicionarQuebraDeRegra("Não é permitido montar anuidade de título de recuperação de crédito!");
                return anuidadeEmpresa;
            }

            anuidadeEmpresa = VerificaSeExisteAnuidadeQueImpossibilitaGeracaoDeUmaNova(anuidadeEmpresa);
            if (!anuidadeEmpresa.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
                return anuidadeEmpresa;
            }

            var faixaCriterioCobranca = ObterFaixaCriterioCobranca(criterioCobranca, empresaSistema);
            if (!faixaCriterioCobranca.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(faixaCriterioCobranca.ObterMensagens());
                anuidadeEmpresa.EhValido = false;
                return anuidadeEmpresa;
            }

            anuidadeEmpresa = new AnuidadeEmpresa(ano, faixaCriterioCobranca.FaixaCriterioCobrancaID, tipoAnuidade, titulo, usuarioLogado.UsuarioID);
            anuidadeEmpresa.AtualizarCamposDependentesDasParcelas();
            if (anuidadeEmpresa.EstadoValido()) return anuidadeEmpresa;

            titulo.AdicionarQuebrasDeRegra(anuidadeEmpresa.ObterMensagens());
            return new AnuidadeEmpresa { EhValido = false };
        }
        private FaixaCriterioCobranca ObterFaixaCriterioCobranca(int ano, List<int> anos, EmpresaSistema empresaSistema)
        {
            //Não tem critérios de anos anteriores
            if (ano < 2016) ano = 2016;

            var tipoCriterio = ano == anos.Max() ? ETipoCriterioCobranca.Anuidade_PJ : ETipoCriterioCobranca.Renegociação_Anuidade_PJ;
            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterio, ano);
            return ObterFaixaCriterioCobranca(criterioCobranca, empresaSistema);
        }
        private FaixaCriterioCobranca ObterFaixaCriterioCobranca(CriterioCobranca criterioCobranca, EmpresaSistema empresaSistema)
        {
            if (empresaSistema != null && criterioCobranca != null) return criterioCobranca.ObterFaixaPeloIntervalo(empresaSistema.CapitalSocialAnuidade);

            var faixa = new FaixaCriterioCobranca();
            faixa.AdicionarQuebraDeRegra("Não foi possível obter a faixa!");
            return faixa;
        }
        private AnuidadeEmpresa VerificaSeExisteAnuidadeQueImpossibilitaGeracaoDeUmaNova(AnuidadeEmpresa anuidadeEmpresa)
        {
            var situacoes = new[] { ESituacaoAnuidade.ATIVA, ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA, ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO };
            situacoes.ToList().ForEach(situacao =>
            {
                if (!(anuidadeEmpresa.Titulo.TituloID == 0 ? anuidadeEmpresa.EmpresaSistema.PossuiAnuidade(situacao, anuidadeEmpresa.Ano, anuidadeEmpresa.TipoAnuidadeValorID) : anuidadeEmpresa.EmpresaSistema.PossuiAnuidade(situacao, anuidadeEmpresa.Ano, anuidadeEmpresa.TipoAnuidadeValorID, anuidadeEmpresa.Titulo.TituloID))) return;

                var mensagem = $"A anuidade do ano {anuidadeEmpresa.Ano} do tipo {anuidadeEmpresa.TipoAnuidadeValorID.Descricao()} para a empresa {anuidadeEmpresa.EmpresaSistema.RazaoSocial ?? anuidadeEmpresa.EmpresaSistema.Nome}";
                switch (situacao)
                {
                    case ESituacaoAnuidade.ATIVA:
                        anuidadeEmpresa.AdicionarMensagem($"{mensagem}, já foi cadastrada!", ETipoMensagem.INFORMATIVO);
                        break;
                    case ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA:
                        anuidadeEmpresa.AdicionarMensagem($"{mensagem}, foi cancelada pela cobrança da dívida ativa!", ETipoMensagem.INFORMATIVO);
                        break;
                    case ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO:
                        anuidadeEmpresa.AdicionarMensagem($"{mensagem}, está em recuperação de crédito!", ETipoMensagem.INFORMATIVO);
                        break;
                }

                anuidadeEmpresa.EhValido = false;
            });

            return anuidadeEmpresa;
        }

        private AnuidadeEmpresa ObterValidandoPorID(int anuidadeEmpresaID)
        {
            var anuidade = _repository.ObterPorID(anuidadeEmpresaID);

            if (anuidade == null)
            {
                anuidade = new AnuidadeEmpresa();
                anuidade.AdicionarQuebraDeRegra("Anuidade da Empresa não encontrada!");
                
            }

            return anuidade;
        }       
    }
}