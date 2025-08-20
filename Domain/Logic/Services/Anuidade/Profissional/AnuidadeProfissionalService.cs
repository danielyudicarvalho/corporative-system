namespace Domain.Logic.Services.Anuidade.Profissional
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using Entities.Galera.Financeiro;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Anuidade.Profissional;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class AnuidadeProfissionalService : BaseService<AnuidadeProfissional>, IAnuidadeProfissionalService
    {
        private readonly IAnuidadeProfissionalRepository repository;
        private readonly ITituloFinanceiroRepository tituloFinanceiroRepository;
        private readonly IFeriadoRepository feriadoRepository;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        private readonly IAnuidadeProfissionalParcelaRepository anuidadeProfissionalParcelaRepository;
        private readonly IConfiguracaoModuloRepository configuracaoModuloRepository;
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;

        public AnuidadeProfissionalService(IAnuidadeProfissionalRepository repository, ITituloFinanceiroRepository tituloFinanceiroRepository, IFeriadoRepository feriadoRepository,
            ICriterioCobrancaRepository criterioCobrancaRepository, IAnuidadeProfissionalParcelaRepository anuidadeProfissionalParcelaRepository, IConfiguracaoModuloRepository configuracaoModuloRepository, IProfissionalSistemaRepository profissionalSistemaRepository) : base(repository)
        {
            this.repository = repository;
            this.tituloFinanceiroRepository = tituloFinanceiroRepository;
            this.feriadoRepository = feriadoRepository;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
            this.anuidadeProfissionalParcelaRepository = anuidadeProfissionalParcelaRepository;
            this.configuracaoModuloRepository = configuracaoModuloRepository;
            this.profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public AnuidadeProfissional ObterPorID(int anuidadeProfissionalID)
        {
            return repository.ObterPorID(anuidadeProfissionalID);
        }

        public AnuidadeProfissional AtualizarAnuidadeEnviadaAoConfea(int anuidadeProfissionalID, ESituacaoPagamento situacaoPagamentoValorID, string mensagem, UsuarioLogado usuarioLogado)
        {
            var anuidade = ObterValidandoPorID(anuidadeProfissionalID);

            if (!anuidade.EhValido) return anuidade;

            anuidade.AtualizarAnuidadeEnviadaAoConfea(mensagem, situacaoPagamentoValorID, usuarioLogado.UsuarioID);
            if (!anuidade.EhValido) return anuidade;

            if (repository.Atualizar(anuidade))
                anuidade.AdicionarMensagemDeSucesso($"Anuidade de {anuidade.Ano} do profissional {anuidade.ProfissionalSistema.Nome} atualizada com sucesso!");
            else
                anuidade.AdicionarQuebraDeRegra($"Não foi possível atualizar a anuidade de {anuidade.Ano} do profissional {anuidade.ProfissionalSistema.Nome}!");

            return anuidade;
        }

        public bool InserirAnuidadeQuitadaRecebidaDoConfea(List<AnuidadeProfissional> anuidadesDoConfea, ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado)
        {
            //somente inserir anuidades diferente do crea-ms
            anuidadesDoConfea = anuidadesDoConfea.Where(a => a.CodigoCreaPagamento != EConselhoRegional.CREA___MS).ToList();

            if (!anuidadesDoConfea.Any())
            {
                profissionalSistema.AdicionarMensagem($"Não existe anuidade recebida do confea para o profissional {profissionalSistema.Nome}!", ETipoMensagem.INFORMATIVO);
                return false;
            }

            foreach (var anuidadeProfissional in anuidadesDoConfea)
            {
                if (!anuidadeProfissional.SituacaoPagamentoValorID.HasValue)
                {
                    profissionalSistema.AdicionarQuebraDeRegra($"A situação do pagamento da anuidade do ano {anuidadeProfissional.Ano} não foi informada!");
                    continue;
                }

                if (anuidadeProfissional.SituacaoPagamentoValorID != ESituacaoPagamento.Quite)
                {
                    profissionalSistema.AdicionarQuebraDeRegra($"A situação do pagamento da anuidade do ano {anuidadeProfissional.Ano} está {anuidadeProfissional.SituacaoPagamentoValorID.Descricao()} no CONFEA!");
                    continue;
                }

                if (profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.Ano == anuidadeProfissional.Ano && a.ParcelasValidas.Any(p => p.ParcelaEstaPaga)))
                {
                    if (profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida && a.Ano == anuidadeProfissional.Ano && a.ParcelasValidas.Any(p => p.ParcelaEstaPaga)))
                    {
                        profissionalSistema.AdicionarMensagem($"Já existe uma anuidade recebida do confea para o ano {anuidadeProfissional.Ano} do profissional {profissionalSistema.Nome}!", ETipoMensagem.INFORMATIVO);
                    }

                    if (profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.SituacaoEnvioRecebimentoValorID == ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade && a.Ano == anuidadeProfissional.Ano && a.ParcelasValidas.Any(p => p.ParcelaEstaPaga)))
                    {
                        profissionalSistema.AdicionarMensagem($"Já existe uma anuidade recebida por solicitação de baixa de anuidade para o ano {anuidadeProfissional.Ano} do profissional {profissionalSistema.Nome}!", ETipoMensagem.INFORMATIVO);
                    }

                    if (profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.Ano == anuidadeProfissional.Ano && a.ParcelasValidas.Any(p => p.ParcelaEstaPaga && p.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO)))
                    {
                        profissionalSistema.AdicionarMensagem($"Existe uma anuidade com pagamento para o ano {anuidadeProfissional.Ano} do profissional {profissionalSistema.Nome}!", ETipoMensagem.INFORMATIVO);
                    }
                }
                else
                {
                    var valorAnuidade = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio((ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade, anuidadeProfissional.Ano)?.Valor;
                    if (!valorAnuidade.HasValue || valorAnuidade == 0)
                        profissionalSistema.AdicionarQuebraDeRegra("Não foi possível obter o valor da anuidade!");
                    else
                    {
                        anuidadeProfissional.TipoAnuidadeValorID = ETipoAnuidade.Integral;
                        anuidadeProfissional.Parcelas.Add(new AnuidadeProfissionalParcela().MontarParcelaDoConfea(valorAnuidade.Value));
                        anuidadeProfissional.SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Recebida;
                        anuidadeProfissional.DataCadastro = Now;
                        anuidadeProfissional.DataEnvioRecebimento = anuidadeProfissional.DataCadastro;
                        anuidadeProfissional.AtualizarCamposDependentesDasParcelas();
                        anuidadeProfissional.UsuarioCadastroID = usuarioLogado.UsuarioID;
                        anuidadeProfissional.SituacaoValorID = ESituacaoAnuidade.ATIVA;
                        anuidadeProfissional.TipoCriterioCobrancaID = (ETipoCriterioCobrancaAnuidadeProfissional)profissionalSistema.TipoCriterioCobrancaAnuidade;

                        if (!anuidadeProfissional.EstadoValido()) profissionalSistema.AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
                        else
                        {
                            using (var transacao = new TransactionScope())
                            {
                                anuidadeProfissional.EhValido = repository.Inserir(anuidadeProfissional);
                                if (anuidadeProfissional.EhValido)
                                {
                                    profissionalSistema.AdicionarMensagemDeSucesso($"Anuidade de {anuidadeProfissional.Ano} do profissional {profissionalSistema.Nome} recebida com sucesso!");

                                    var anuidadeCancelamento = repository.ObterAnuidadeGeradaNoEcreaParaCancelamento(profissionalSistema.PessoaID, anuidadeProfissional.Ano);
                                    if (anuidadeCancelamento != null)
                                    {
                                        anuidadeCancelamento = Cancelar(anuidadeCancelamento.AnuidadeProfissionalID, usuarioLogado);
                                        if (!anuidadeCancelamento.EhValido) profissionalSistema.AdicionarQuebrasDeRegra(anuidadeCancelamento.ObterMensagens());
                                    }
                                }
                                else
                                    profissionalSistema.AdicionarQuebraDeRegra($"Não foi possível inserir a anuidade de {anuidadeProfissional.Ano} recebida confea, do profissional {profissionalSistema.Nome}!");

                                if (profissionalSistema.EhValido) transacao.Complete();
                            }
                        }
                    }
                }
            }

            return profissionalSistema.EhValido;
        }

        public List<AnuidadeProfissional> MontarAnuidadesSolicitacaoBaixaAnuidade(SolicitacaoBaixaAnuidade solicitacaoBaixaAnuidade, UsuarioLogado usuarioLogado)
        {
            var anuidades = new List<AnuidadeProfissional>();

            foreach (var ano in solicitacaoBaixaAnuidade.Anos)
            {
                var anuidadeProfissional = new AnuidadeProfissional(solicitacaoBaixaAnuidade.ProfissionalSistemaID, ano.Ano, (ETipoCriterioCobrancaAnuidadeProfissional)solicitacaoBaixaAnuidade.ProfissionalSistema.TipoCriterioCobrancaAnuidade, ETipoAnuidade.Integral, ESituacaoEnvioRecebimento.Recebida_por_Solicitação_de_Baixa_de_Anuidade, usuarioLogado.UsuarioID, new AnuidadeProfissionalParcela().MontarParcelasPorSolicitacaoDeBaixaDeAnuidade(solicitacaoBaixaAnuidade)) { CodigoCreaPagamento = solicitacaoBaixaAnuidade.ConselhoRegionalID };
                anuidadeProfissional.ParcelasValidas.ToList().ForEach(p => p.AnuidadeProfissional = anuidadeProfissional);
                anuidadeProfissional.AtualizarCamposDependentesDasParcelas();

                if (anuidadeProfissional.EstadoValido()) anuidades.Add(anuidadeProfissional);
            }

            //Não deve gerar anuidades se o total de anuidades for diferente dos anos informados
            if (solicitacaoBaixaAnuidade.Anos.Count != anuidades.Count) anuidades = new List<AnuidadeProfissional>();

            return anuidades;
        }

        public void AtualizarAnuidadeEParcelas(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = (ProfissionalSistema)titulo.Pessoa;
            var anuidade = titulo.AnuidadesProfissionalAtivas.FirstOrDefault(x => x.TituloID == titulo.TituloID);

            if (anuidade == null)
            {
                InserirPorTitulo(titulo, tipoAnuidade, usuarioLogado);
                return;
            }

            if (new[] { ETipoAnuidade.Proporcional_de_Interrupção, ETipoAnuidade.Complementar }.Contains(tipoAnuidade) && anuidade.EhParcelamento && anuidade.ParcelasValidas.Any(p=>p.ParcelaEstaPaga)) 
            {
                foreach (var item in anuidade.ParcelasValidas.Where(t=> !t.ParcelaEstaPaga))
                {
                    if(!item.GuiasAtivas.Any())
                        anuidade.CancelarParcela(item,usuarioLogado.UsuarioID);
                }
            }

            foreach (var boleto in titulo.Guias.Where(x => x.Boleto != null).Select(x => x.Boleto).Distinct())
            {
                if (boleto.SituacaoValorID == ESituacaoBoleto.CANCELADO)
                {
                    var ap = anuidade.Parcelas.FirstOrDefault(x => x.BoletoID == boleto.BoletoID);
                    if (ap != null) anuidade.CancelarParcela(ap, usuarioLogado.UsuarioID);
                }

                if (boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE && !profissionalSistema.AnuidadesProfissionalValidas.Any(a => a.ParcelasValidas.Any(p => p.BoletoID == boleto.BoletoID)))
                {
                    var guia = boleto.Guias.First();
                    anuidade.AdicionarParcela(new AnuidadeProfissionalParcela(guia.DataVencimento, 0, boleto.BoletoID, guia.NumeroParcela));
                }
            }


            foreach (var guia in titulo.GuiasAtivas.Where(x => x.Boleto == null).GroupBy(x => x.NumeroParcela))
            {
                if (anuidade.ParcelasValidas.Any(x => x.NumeroParcela == guia.Key && x.DataVencimento == guia.First().DataVencimento)) continue;

                anuidade.AdicionarParcela(new AnuidadeProfissionalParcela(titulo.ObterGuiasAtivasPorExercicioEParcela(anuidade.Ano, guia.Key).Where(x => x.Boleto == null).ToList()));
            }

            anuidade.TipoAnuidadeValorID = tipoAnuidade;
            anuidade.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioLogado.UsuarioID);
            if (anuidade.EhValido) anuidade.EhValido = repository.Atualizar(anuidade);

            if (anuidade.EhValido)
                titulo.AdicionarMensagemDeSucesso($"Anuidade do exercício de {anuidade.Ano} e suas parcelas foram atualizadas com sucesso!");
            else
            {
                titulo.AdicionarQuebraDeRegra($"Não foi possível atualizar a anuidade do exercício de {anuidade.Ano}!");
                titulo.AdicionarMensagens(anuidade.ObterMensagens());
            }
        }

        public AnuidadeProfissional BaixarManual(int tituloID, int numeroParcela, DateTime dataPagamento, decimal valorPago, UsuarioLogado usuarioLogado)
        {
            var anuidade = new AnuidadeProfissional();
            var anuidades = repository.ObterAnuidadesAtivaPorTituloID(tituloID).ToList();

            if (!anuidades.Any())
            {
                anuidade = new AnuidadeProfissional();
                anuidade.AdicionarQuebraDeRegra("Anuidade do profissional não encontrada!");
                return anuidade;
            }

            foreach (var anuidadeBD in anuidades)
            {
                var parcela = anuidadeBD.ParcelasValidas.First(x => x.NumeroParcela == numeroParcela);
                anuidadeBD.BaixarManual(parcela, usuarioLogado.UsuarioID, dataPagamento, valorPago);
                if (anuidadeBD.EhValido)
                {
                    if (anuidadeBD.ProfissionalSistema.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.ATIVO ||
                        !((!anuidadeBD.Titulo.EhRenegociacao && anuidadeBD.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()) || (anuidadeBD.Titulo.EhRenegociacao && anuidadeBD.Titulo.TitulosOrigem.Any(to => to.AnuidadesProfissional.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()))))) continue;

                    anuidadeBD.ProfissionalSistema.AtivarProfissionalPorPagamentoAnuidade(anuidadeBD.TipoAnuidadeValorID, usuarioLogado.UsuarioID);
                    if (anuidadeBD.ProfissionalSistema.EhValido) continue;

                    anuidade.AdicionarQuebrasDeRegra(anuidadeBD.ProfissionalSistema.ObterMensagens());
                    break;
                }

                anuidade.AdicionarQuebrasDeRegra(anuidadeBD.ObterMensagens());
                break;
            }

            if (!anuidade.EhValido) return anuidade;

            var anos = string.Join(",", anuidades.Select(a => a.Ano));

            if (repository.AtualizarTodos(anuidades))
                anuidade.AdicionarMensagem($"Parcela nº {numeroParcela} do(s) Exercício(s) {anos} baixada(s) com sucesso!", ETipoMensagem.SUCESSO);
            else
                anuidade.AdicionarMensagem($"Não foi possível Baixar a Parcela nº {numeroParcela} do(s) Exercício(s) de {anos}!", ETipoMensagem.ERRO);

            return anuidade;
        }

        public AnuidadeProfissional Cancelar(int anuidadeProfissionalID, UsuarioLogado usuarioLogado)
        {
            var anuidade = ObterValidandoPorID(anuidadeProfissionalID);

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

            anuidade.EhValido = repository.Atualizar(anuidade);
            if (anuidade.EhValido)
                anuidade.AdicionarMensagemDeSucesso($"Anuidade do exercício {anuidade.Ano} cancelada com sucesso!");
            else
                anuidade.AdicionarQuebraDeRegra($"Não foi possível cancelar a anuidade do exercício {anuidade.Ano}!");

            return anuidade;
        }

        public void InserirAnuidadeEmAbertoSistemaLegado(Titulo titulo, int ano, List<BoletoGaleraPoco> boletos, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = titulo.Pessoa as ProfissionalSistema;
            if (titulo.TituloID == 0 ? profissionalSistema.PossuiAnuidade(ESituacaoAnuidade.ATIVA, ano, ETipoAnuidade.Integral) : profissionalSistema.PossuiAnuidade(ESituacaoAnuidade.ATIVA, ano, ETipoAnuidade.Integral, titulo.TituloID)) return;

            var anuidadeProfissional = new AnuidadeProfissional(titulo.PessoaID, ano, TipoCriterioCobranca.ObterTipoCriterioCobrancaAnuidadePessoaFisica(titulo.EnumTipoCriterioCobrancaID), ETipoAnuidade.Integral, ESituacaoEnvioRecebimento.Pendente, usuarioLogado.UsuarioID, boletos.Select(b => new AnuidadeProfissionalParcela().MontaParcelaSistemaLegado(b)).ToList()) { TituloID = titulo.TituloID };
            anuidadeProfissional.AtualizarCamposDependentesDasParcelas();

            if (anuidadeProfissional.EstadoValido())
                titulo.EhValido = repository.Inserir(anuidadeProfissional);
            else
                titulo.AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
        }

        public DateTime? ObterDataDePagamentoParaRenovacaoDoTerco(ProfissionalSistema profissionalSistema, int exercicio)
        {
            var dataLimite = feriadoRepository.ObterDiaUtilMaisProximo(new DateTime(exercicio, 12, 31).AddDays(1));
            return profissionalSistema.AnuidadesProfissionalValidas.FirstOrDefault(a => a.QuitouTodasAsParcelas && a.Ano == exercicio && a.DataPagamento <= dataLimite)?.DataPagamento;
        }

        public void AtualizarParaNovoBoleto(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado)
        {
            var novoBoleto = anuidadeProfissionalParcela.Boleto.Guias.FirstOrDefault()?.BoletoSubstituto ?? anuidadeProfissionalParcela.Boleto.BoletoOrigemResidual;
            if (novoBoleto == null)
            {
                anuidadeProfissionalParcela.AdicionarQuebraDeRegra($"Não foi possível localizar o boleto pendente para a parcela Nº {anuidadeProfissionalParcela.NumeroParcela} da anuidade de {anuidadeProfissionalParcela.AnuidadeProfissional.Ano} do profissional {anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.Nome}!");
                return;
            }

            anuidadeProfissionalParcela.BoletoID = novoBoleto.BoletoID;
            anuidadeProfissionalParcela.UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            anuidadeProfissionalParcela.DataAtualizacao = Now;
            anuidadeProfissionalParcela.EhValido = anuidadeProfissionalParcelaRepository.Atualizar(anuidadeProfissionalParcela);

            if (anuidadeProfissionalParcela.EhValido)
                anuidadeProfissionalParcela.AdicionarMensagemDeSucesso($"Parcela Nº {anuidadeProfissionalParcela.NumeroParcela} da anuidade de {anuidadeProfissionalParcela.AnuidadeProfissional.Ano} do profissional {anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.Nome} atualizada com sucesso!");
            else
                anuidadeProfissionalParcela.AdicionarQuebraDeRegra($"Não foi possível atualizar a parcela Nº {anuidadeProfissionalParcela.NumeroParcela} da anuidade de {anuidadeProfissionalParcela.AnuidadeProfissional.Ano} do profissional {anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.Nome}!");
        }

        public void InserirParcelasDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado)
        {
            foreach (var anuidadeProfissional in titulo.AnuidadesProfissionalAtivas)
            {
                foreach (var parcela in anuidadeProfissional.ParcelasValidas) parcela.Cancelar(usuarioLogado.UsuarioID);

                anuidadeProfissional.GerarParcelas(titulo);
                if (!anuidadeProfissional.EhValido)
                {
                    titulo.AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
                    return;
                }

                anuidadeProfissional.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioLogado.UsuarioID);
            }
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeProfissionalParcela anuidadeProfissionalParcela, UsuarioLogado usuarioLogado)
        {
            anuidadeProfissionalParcela.BaixarPorRetornoAutomatico(usuarioLogado.UsuarioID);
            if (!anuidadeProfissionalParcela.EhValido) return;

            if (anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.SituacaoProfissionalValorID != ESituacaoProfissionalSistema.ATIVO
                && ((!anuidadeProfissionalParcela.AnuidadeProfissional.Titulo.EhRenegociacao && anuidadeProfissionalParcela.AnuidadeProfissional.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao()) || (anuidadeProfissionalParcela.AnuidadeProfissional.Titulo.EhRenegociacao && anuidadeProfissionalParcela.AnuidadeProfissional.Titulo.TitulosOrigem.Any(to => to.AnuidadesProfissional.Any(a => a.TipoAnuidadeEhPrimeiraAnuidadeOuProporcionalReabilitacao())))))
            {
                anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.AtivarProfissionalPorPagamentoAnuidade(anuidadeProfissionalParcela.AnuidadeProfissional.TipoAnuidadeValorID, usuarioLogado.UsuarioID);
                if (!anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.EhValido)
                {
                    anuidadeProfissionalParcela.AdicionarQuebrasDeRegra(anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.ObterMensagens());
                    return;
                }
            }

            anuidadeProfissionalParcela.AnuidadeProfissional.AtualizarCamposDependentesDasParcelasComUsuarioDeAtualizacao(usuarioLogado.UsuarioID);

            if (anuidadeProfissionalParcelaRepository.Atualizar(anuidadeProfissionalParcela))
                anuidadeProfissionalParcela.AdicionarMensagemDeSucesso($"Parcela Nº {anuidadeProfissionalParcela.NumeroParcela} da anuidade de {anuidadeProfissionalParcela.AnuidadeProfissional.Ano} do profissional {anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.Nome} atualizada com sucesso!");
            else
                anuidadeProfissionalParcela.AdicionarQuebraDeRegra($"Não foi possível atualizar a parcela Nº {anuidadeProfissionalParcela.NumeroParcela} da anuidade de {anuidadeProfissionalParcela.AnuidadeProfissional.Ano} do profissional {anuidadeProfissionalParcela.AnuidadeProfissional.ProfissionalSistema.Nome}!");
        }

        public AnuidadeProfissionalParcela AtualizarParcelaEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            var parcela = ObterParcelaPorID(anuidadeProfissionalParcelaID);
            if (!parcela.EhValido) return parcela;

            parcela.VerificaSePodeEnviarParcelaAoConfea();
            if (!parcela.EhValido) return parcela;

            parcela.LogsTransmissaoConfea.Add(new AnuidadeProfissionalLogTransmissaoConfea(parcela, mensagem, true));
            parcela.SituacaoEnvioRecebimentoValorID = ESituacaoEnvioRecebimento.Enviada;
            parcela.DataEnvioRecebimento = Now;
            parcela.DataAtualizacao = Now;
            parcela.UsuarioAtualizacaoID = usuarioLogado.UsuarioID;

            if (anuidadeProfissionalParcelaRepository.Atualizar(parcela))
                parcela.AdicionarMensagemDeSucesso($"Parcela Nº {parcela.NumeroParcela} da anuidade de {parcela.AnuidadeProfissional.Ano} do profissional {parcela.AnuidadeProfissional.ProfissionalSistema.Nome} atualizada com sucesso!");
            else
                parcela.AdicionarQuebraDeRegra($"Não foi possível atualizar a parcela Nº {parcela.NumeroParcela} da anuidade de {parcela.AnuidadeProfissional.Ano} do profissional {parcela.AnuidadeProfissional.ProfissionalSistema.Nome}!");

            return parcela;
        }


        public AnuidadeProfissional AtualizarAnuidadeParcelaBaixadaAutomatica(int profissionalSistemaID, UsuarioLogado usuarioLogado)
        {
            var anuidadeProfissional = new AnuidadeProfissional();

            var profissionalSistema = profissionalSistemaRepository.ObterPorID(profissionalSistemaID);
            if (profissionalSistema == null)
            {
                anuidadeProfissional.AdicionarQuebraDeRegra("Profissional não encontrado!");
                return anuidadeProfissional;
            }

            profissionalSistema.VerificaSeAnuidadePossuiParcelasBaixadasAutomaticasSemDataDePagamento();
            if (!profissionalSistema.EhValido)
            {
                anuidadeProfissional.AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return anuidadeProfissional;
            }

            foreach (var anuidade in profissionalSistema.AnuidadesProfissionalValidas.Where(a => a.ParcelasValidas.Any(p => p.PodeSerBaixadaPorRetornoBancario)))
            {
                foreach (var parcela in anuidade.ParcelasValidas.Where(p => p.PodeSerBaixadaPorRetornoBancario))
                {
                    AtualizarAnuidadeParcelaBaixadaAutomatica(parcela, usuarioLogado);

                    if (parcela.EhValido)
                        anuidadeProfissional.AdicionarMensagens(parcela.ObterMensagens());
                    else
                        anuidadeProfissional.AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                }
            }

            return anuidadeProfissional;
        }

        public void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaProfissional, UsuarioLogado usuarioLogado)
        {
            var parcelas = anuidadeProfissionalParcelaRepository.ObterParcelasSemPagamentoAutomaticoQueJaForamBaixadas().OrderBy(p => p.AnuidadeProfissional.ProfissionalSistema.Nome);
            foreach (var parcela in parcelas)
            {
                AtualizarAnuidadeParcelaBaixadaAutomatica(parcela, usuarioLogado);
                processamentoAnuidadeParcelaProfissional(parcela.AnuidadeProfissionalParcelaID, parcela.EhValido, parcela.ObterMensagensPorExtenso());
            }
        }

        public AnuidadeProfissional InserirLogTransmissaoAnuidadeNaoEnviadaAoConfea(int anuidadeProfissionalID, string mensagem, UsuarioLogado usuarioLogado)
        {
            var anuidade = ObterPorID(anuidadeProfissionalID);
            if (!anuidade.EhValido) return anuidade;

            anuidade.LogsTransmissaoConfea.Add(new AnuidadeProfissionalLogTransmissaoConfea(anuidade, mensagem, false));

            if (repository.Atualizar(anuidade))
                anuidade.AdicionarMensagemDeSucesso($"Anuidade de {anuidade.Ano} do profissional {anuidade.ProfissionalSistema.Nome} atualizada com sucesso!");
            else
                anuidade.AdicionarQuebraDeRegra($"Não foi possível atualizar a anuidade de {anuidade.Ano} do profissional {anuidade.ProfissionalSistema.Nome}!");

            return anuidade;
        }

        public AnuidadeProfissionalParcela InserirLogTransmissaoAnuidadeParcelaNaoEnviadaAoConfea(int anuidadeProfissionalParcelaID, string mensagem, UsuarioLogado usuarioLogado)
        {
            var parcela = ObterParcelaPorID(anuidadeProfissionalParcelaID);
            if (!parcela.EhValido) return parcela;

            parcela.LogsTransmissaoConfea.Add(new AnuidadeProfissionalLogTransmissaoConfea(parcela, mensagem, false));

            if (anuidadeProfissionalParcelaRepository.Atualizar(parcela))
                parcela.AdicionarMensagemDeSucesso($"Parcela Nº {parcela.NumeroParcela} da anuidade de {parcela.AnuidadeProfissional.Ano} do profissional {parcela.AnuidadeProfissional.ProfissionalSistema.Nome} atualizada com sucesso!");
            else
                parcela.AdicionarQuebraDeRegra($"Não foi possível atualizar a parcela Nº {parcela.NumeroParcela} da anuidade de {parcela.AnuidadeProfissional.Ano} do profissional {parcela.AnuidadeProfissional.ProfissionalSistema.Nome}!");

            return parcela;
        }

        private AnuidadeProfissionalParcela ObterParcelaPorID(int anuidadeProfissionalParcelaID)
        {
            var parcela = anuidadeProfissionalParcelaRepository.ObterPorID(anuidadeProfissionalParcelaID);
            if (parcela != null) return parcela;

            parcela = new AnuidadeProfissionalParcela();
            parcela.AdicionarQuebraDeRegra("Não foi possível obter a parcela!");
            return parcela;
        }
        private AnuidadeProfissional VerificaSeExisteAnuidadeQueImpossibilitaGeracaoDeUmaNova(AnuidadeProfissional anuidadeProfissional)
        {
            var situacoes = new[] { ESituacaoAnuidade.ATIVA, ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA, ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO };
            situacoes.ToList().ForEach(situacao =>
            {
                if (!(anuidadeProfissional.Titulo.TituloID == 0 ? anuidadeProfissional.ProfissionalSistema.PossuiAnuidade(situacao, anuidadeProfissional.Ano, anuidadeProfissional.TipoAnuidadeValorID) : anuidadeProfissional.ProfissionalSistema.PossuiAnuidade(situacao, anuidadeProfissional.Ano, anuidadeProfissional.TipoAnuidadeValorID, anuidadeProfissional.Titulo.TituloID))) return;

                var mensagem = $"A anuidade do ano {anuidadeProfissional.Ano} do tipo {anuidadeProfissional.TipoAnuidadeValorID.Descricao()} para o profissional {anuidadeProfissional.ProfissionalSistema.Nome}";
                switch (situacao)
                {
                    case ESituacaoAnuidade.ATIVA:
                        anuidadeProfissional.AdicionarMensagem($"{mensagem}, já foi cadastrada!", ETipoMensagem.INFORMATIVO);
                        break;
                    case ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA:
                        anuidadeProfissional.AdicionarMensagem($"{mensagem}, foi cancelada pela cobrança da dívida ativa!", ETipoMensagem.INFORMATIVO);
                        break;
                    case ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO:
                        anuidadeProfissional.AdicionarMensagem($"{mensagem}, está em recuperação de crédito!", ETipoMensagem.INFORMATIVO);
                        break;
                }

                anuidadeProfissional.EhValido = false;
            });

            return anuidadeProfissional;
        }

        public AnuidadeProfissional Prescrever(int anuidadeProfissionalID, UsuarioLogado usuarioLogado)
        {
            var anuidade = ObterValidandoPorID(anuidadeProfissionalID);

            if (!anuidade.EhValido) return anuidade;

            anuidade.AtribuirSituacaoPrescritaCreditoCancelandoTituloFinanceiro(usuarioLogado.UsuarioID);

            if (!anuidade.EhValido) return anuidade;            

            if (repository.Atualizar(anuidade))
                anuidade.AdicionarMensagemDeSucesso($"Anuidade do exercício {anuidade.Ano} prescrita com sucesso!");
            else
                anuidade.AdicionarQuebraDeRegra($"Não foi possível prescrever a anuidade do exercício {anuidade.Ano}!");

            return anuidade;
        }


        private AnuidadeProfissional ObterValidandoPorID(int  anuidadeProfissionalID)
        {
            var anuidade = repository.ObterPorID(anuidadeProfissionalID);

            if (anuidade == null)
            {
                anuidade = new AnuidadeProfissional();
                anuidade.AdicionarQuebraDeRegra("Anuidade do Profissional não encontrada!");                
            }

            return anuidade;
        }
    }
}