namespace Domain.Logic.Services.Financeiro
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Art;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Financeiro;
    using Entities.Art;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PJ;
    using Entities.Financeiro;
    using FluentDateTime;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Art;
    using Interfaces.Service.Modules.Financeiro;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class TituloFinanceiroArtService : BaseService<Titulo>, ITituloFinanceiroArtService
    {
        private readonly ICriterioCobrancaRepository _criterioCobrancaRepository;
        private readonly IFeriadoRepository _feriadoRepository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly IBoletoService _boletoService;
        private readonly IArtService _artService;

        public TituloFinanceiroArtService(ITituloFinanceiroRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IFeriadoRepository feriadoRepository,
            IPessoaRepository pessoaRepository, IBoletoService boletoService, IArtService artService) : base(repository)
        {
            _criterioCobrancaRepository = criterioCobrancaRepository;
            _feriadoRepository = feriadoRepository;
            _pessoaRepository = pessoaRepository;
            _boletoService = boletoService;
            _artService = artService;
        }

        public Art GerarTitulo(Art art, UsuarioLogado usuarioLogado)
        {
            var tituloFinanceiro = GerarTitulo(usuarioLogado, art);
            if (!tituloFinanceiro.EhValido)
            {
                art.AdicionarQuebrasDeRegra(tituloFinanceiro.ObterMensagens());
                return art;
            }

            art.TituloFinanceiro = tituloFinanceiro;
            return art;
        }

        public Art GerarTituloArtAposteriore(Art art, UsuarioLogado usuarioLogado)
        {
            var tituloFinanceiro = GerarTitulo(usuarioLogado, art);
            if (!tituloFinanceiro.EhValido)
            {
                art.AdicionarQuebrasDeRegra(tituloFinanceiro.ObterMensagens());
                return art;
            }

            art.TituloFinanceiro = tituloFinanceiro;
            art = _artService.ConfigurarFaixaPagamentoArt(art, art.TituloFinanceiro.Guias.First().CriterioCobrancaID, art.TituloFinanceiro.Valor);
            if (!art.EhValido) return art;

            art.TituloFinanceiro.GuiasAtivas.Where(g=> g.Boleto != null).ToList().ForEach(guia => guia.Boleto.PagadorPessoa = null);
            if (_repository.Inserir(art.TituloFinanceiro)) return art;

            art.AdicionarQuebraDeRegra("Não foi possível inserir o título!");
            return art;
        }

        public Art GerarTituloCalculandoDiferencaValor(Art art, UsuarioLogado usuarioLogado)
        {
            var tituloFinanceiro = GerarTitulo(usuarioLogado, art);
            if (!tituloFinanceiro.EhValido)
            {
                art.AdicionarQuebrasDeRegra(tituloFinanceiro.ObterMensagens());
                return art;
            }

            if (tituloFinanceiro.Saldo <= 0) return art;

            art = _artService.ConfigurarFaixaPagamentoArt(art, tituloFinanceiro.Guias.First().CriterioCobrancaID, tituloFinanceiro.Valor);
            if (!art.EhValido) return art;

            var valorArt = art.ObterValorTotalArt(art);
            if (!art.DeveCalcularDiferenca() || tituloFinanceiro.Valor <= valorArt)
            {
                art.TituloFinanceiroID = null;
                art.TituloFinanceiro = null;
                art.FaixaPagamento = null;
                return art;
            }

            var diferenca = tituloFinanceiro.Valor - valorArt;
            tituloFinanceiro.Valor = diferenca;
            tituloFinanceiro.Saldo = diferenca;
            tituloFinanceiro.Guias.First().Valor = diferenca;
            tituloFinanceiro.Guias.First().Boleto.Valor = diferenca;
            art.TituloFinanceiro = tituloFinanceiro;
            return art;
        }

        public Art GerarSegundaViaBoleto(Art art, UsuarioLogado usuarioLogado)
        {
            var boleto = art.TituloFinanceiro.ObterBoletoPorParcela(1);
            boleto.VerificaSePodeGerarSegundaVia();
            if (!boleto.EhValido)
            {
                art.AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                return art;
            }

            var tituloFinanceiro = art.TituloFinanceiro;

            art = GerarTitulo(art, usuarioLogado);
            if (!art.EhValido) return art;

            var guiaAntiga = boleto.Guias.First(x => x.EhGuiaPrincipal);
            var guiaNova = art.TituloFinanceiro.Guias.First();

            tituloFinanceiro.Guias.Add(guiaNova);
            guiaNova.GuiaSubstituida = guiaAntiga;
            guiaNova.GuiaSubstituidaID = guiaAntiga.GuiaID;
            guiaNova.Titulo = tituloFinanceiro;
            guiaNova.Boleto.DataVencimento = _feriadoRepository.ObterDiaUtilMaisProximo(Today.LastDayOfMonth());
            guiaNova.DataVencimento = guiaAntiga.DataVencimento;

            boleto.Substituir(guiaNova.Boleto, usuarioLogado.UsuarioID);
            if (!boleto.EhValido)
            {
                art.AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                return art;
            }

            tituloFinanceiro.AtribuirUsuarioDataDeAtualizacao(usuarioLogado.UsuarioID);
            art.TituloFinanceiro = tituloFinanceiro;
            if (_repository.Atualizar(tituloFinanceiro))
                art.AdicionarMensagemDeSucesso("2ª via do boleto gerado com sucesso!");
            else
                art.AdicionarQuebraDeRegra("Não foi possível gerar a 2ª via do boleto!");

            return art;
        }

        public Titulo GerarTituloParaGravarValorArtLegado(Art art, UsuarioLogado usuarioLogado)
        {
            var tituloFinanceiro = GerarTitulo(usuarioLogado, art);
            if (tituloFinanceiro.EhValido) return tituloFinanceiro;

            art.AdicionarQuebrasDeRegra(tituloFinanceiro.ObterMensagens());
            return tituloFinanceiro;
        }

        private Titulo GerarTitulo(UsuarioLogado usuarioLogado, Art art)
        {
            var tituloFinanceiro = new Titulo();

            var tipoCriterioCobrancaID = art.ObterTipoCriterioParaGerarFinanceiro();
            if (!tipoCriterioCobrancaID.HasValue)
            {
                tituloFinanceiro.AdicionarQuebraDeRegra("Erro ao configurar o critério de cobrança!");
                return tituloFinanceiro;
            }

            var criterioCobranca = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobrancaID.Value, Today.Year);
            if (criterioCobranca == null)
            {
                tituloFinanceiro.AdicionarQuebraDeRegra($"Critério de cobrança do tipo {tipoCriterioCobrancaID.Descricao().ToLower()} não encontrado!");
                return tituloFinanceiro;
            }

            var criterioParaUtilizarConvenio = _criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.ART_Obra_ou_Serviço_de_Rotina_Por_Contrato, Today.Year);
            if (criterioParaUtilizarConvenio == null)
            {
                tituloFinanceiro.AdicionarQuebraDeRegra($"Critério de cobrança do tipo {ETipoCriterioCobranca.ART_Obra_ou_Serviço_de_Rotina_Por_Contrato.Descricao().ToLower()} não encontrado!");
                return tituloFinanceiro;
            }

            var criterioArtTaxaMinima = _criterioCobrancaRepository.ObterCriterioArtTaxaMinimaAtual();
            if (criterioArtTaxaMinima == null)
            {
                tituloFinanceiro.AdicionarQuebraDeRegra("Critério de cobrança taxa miníma não encontrado!");
                return tituloFinanceiro;
            }

            decimal valorTotal = 0;
            NaturezaFinanceira naturezaFinanceira = null;
            var valoresIndividuais = new List<ValorIndividual>();

            foreach (var contratante in art.Contratantes)
            {
                var contratanteArtID = art.TipoCriterioParaGerarFinanceiroGeraPelaFaixa() ? contratante.ContratanteArtID : (int?)null;
                var valorPorCriterio = ObterValorPorCriterio(tituloFinanceiro, criterioCobranca, contratanteArtID);
                if (!tituloFinanceiro.EhValido) return tituloFinanceiro;

                var valorIndividual = new ValorIndividual(contratanteArtID ?? 0, valorPorCriterio ?? 0);
                naturezaFinanceira = criterioCobranca.NaturezaFinanceira ?? criterioCobranca.ObterFaixaPeloIntervalo(valorPorCriterio ?? 0).NaturezaFinanceira;

                //Regra taxa minima convênio.
                if (contratante.PossuiConvenio())
                {
                    if (contratante.PossuiConvenioParaEmpresaContratada())
                    {
                        var valorConvenio = criterioParaUtilizarConvenio.ObterValorPelaFaixa(contratante.ObterValorReferenciaContratoConvenio() ?? valorIndividual.Valor);
                        if (valorConvenio > 0 && valorIndividual.Valor > valorConvenio)
                            valorIndividual.Valor = valorConvenio;
                    }
                    else if (valorIndividual.Valor > criterioArtTaxaMinima.Valor)
                        valorIndividual.Valor = criterioArtTaxaMinima.Valor ?? 0;
                }

                //Taxa minima pericia judicial
                if (contratante.ObraServicoArt?.EhPericiaJudicial ?? false) valorIndividual.Valor = criterioArtTaxaMinima.Valor ?? 0;

                valoresIndividuais.Add(valorIndividual);
                valorTotal += valorIndividual.Valor;

                if (valorIndividual.Valor > 0 && (naturezaFinanceira == null || naturezaFinanceira.NaturezaFinanceiraID <= 0))
                {
                    tituloFinanceiro.AdicionarQuebraDeRegra("Natureza financeira não está configurada corretamente!");
                    return tituloFinanceiro;
                }
            }

            if (art.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL)
            {
                if (!criterioArtTaxaMinima.Valor.HasValue)
                {
                    tituloFinanceiro.AdicionarQuebraDeRegra("Configuração de critério taxa mínima não encontrada!");
                    return tituloFinanceiro;
                }

                if (art.Contratantes.Any(x => x.PossuiConvenioParaEmpresaContratada()))
                {
                    var valorConvenio = criterioParaUtilizarConvenio.ObterValorPelaFaixa(art.Contratantes.First().ObterValorReferenciaContratoConvenio() ?? 0);
                    valorTotal = valorConvenio > 0 && valorTotal < valorConvenio ? valorConvenio : valorTotal;
                }
                else if (valorTotal < criterioArtTaxaMinima.Valor)
                    valorTotal = (decimal)criterioArtTaxaMinima.Valor;
            }

            //Taxa minima orgão governamental
            var pessoaJuridicaContratante = art.Contratantes.Any() ? _pessoaRepository.ObterPorCpfCnpj(art.Contratantes.First().CpfCnpjContratante) as PessoaJuridica : null;
            if (!art.Contratantes.Any(x => x.PossuiConvenioParaEmpresaContratada()) && art.EmpresaContratadaEhOrgaoGovernamental(pessoaJuridicaContratante) && valorTotal > criterioArtTaxaMinima.Valor)
                valorTotal = criterioArtTaxaMinima.Valor ?? 0;

            //Se for complementar, cobra-se taxa minima.
            if (art.ArtComplementarID.HasValue && art.ArtComplementar != null)
            {
                if (art.Contratantes.Any(x => x.PossuiConvenioParaEmpresaContratada()))
                {
                    var valorConvenio = criterioParaUtilizarConvenio.ObterValorPelaFaixa(art.Contratantes.First().ObterValorReferenciaContratoConvenio() ?? 0);
                    valorTotal = valorConvenio > 0 ? valorConvenio : valorTotal;
                }
                else
                    valorTotal = criterioArtTaxaMinima.Valor ?? 0;
            }

            //Se o vinculo for com órgão governamental, o prazo é de 30 dias.
            var dataVencimento = art.EmpresaContratadaEhOrgaoGovernamental(pessoaJuridicaContratante) ? _feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.AddDays(Art.QtdDiasVencimentoOrgaoGovernamental)).Date : _feriadoRepository.ObterDiaUtilMaisProximo(DataInicioOperacao.AddDays(criterioCobranca.QuantidadeDiasAVencer)).Date;
            var pessoaPagador = art.ObterPagador(_pessoaRepository.ObterPorCpfCnpj(art.Contratantes.First().CpfCnpjContratante) as PessoaJuridica);
            if (!art.EhValido)
            {
                tituloFinanceiro.AdicionarQuebrasDeRegra(art.ObterMensagens());
                return tituloFinanceiro;
            }

            tituloFinanceiro = new Titulo(ETipoTitulo.À_Receber, tipoCriterioCobrancaID.Value, pessoaPagador.PessoaID, valorTotal, dataVencimento, naturezaFinanceira.NaturezaFinanceiraID, usuarioLogado.UsuarioID)
            {
                RestricaoID = ObterRestricao(art)
            };

            const int numeroParcela = 1;
            var guia = new Guia(usuarioLogado.UsuarioID, valorTotal, criterioCobranca.AnoReferencia, criterioCobranca, naturezaFinanceira, dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário);
            tituloFinanceiro.AdicionarGuia(guia);
            if (!tituloFinanceiro.EhValido) return tituloFinanceiro;

            if (!tituloFinanceiro.RestricaoID.HasValue)
            {
                var boleto = _boletoService.GerarBoleto(tituloFinanceiro.Guias.ToList(), pessoaPagador, dataVencimento, $"Identificação para pagamento ART: {art.ArtID}", null, usuarioLogado);
                if (!boleto.EhValido)
                {
                    tituloFinanceiro.AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                    return tituloFinanceiro;
                }

                boleto.PessoaCorresponsavelID = art.ProfissionalID;
                tituloFinanceiro.Guias.ToList().ForEach(g => g.Boleto = boleto);
            }
            else
            {
                tituloFinanceiro.Saldo = 0;
                tituloFinanceiro.TotalParcelas = 0;
                valoresIndividuais.ForEach(x => x.Valor = 0);
            }

            if (art.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL)
                art.AtribuirValorArtIndividualNaMultiplaMensal(valoresIndividuais);

            return tituloFinanceiro;
        }
        private int? ObterRestricao(Art art)
        {
            Pessoa pessoaContratante = null;
            switch (art.TipoArtValorID)
            {
                case ETipoArt.OBRA_SERVIÇO:
                case ETipoArt.MULTIPLA_MENSAL:
                    pessoaContratante = art.EmpresaContratada;
                    break;
                case ETipoArt.CARGO__FUNÇÃO:
                    pessoaContratante = _pessoaRepository.ObterPorCpfCnpj(art.Contratantes.First().CpfCnpjContratante);
                    break;
            }

            var restricaoPorProfissional = art.Profissional.ObterRestricaoPorTipo(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART);
            if (restricaoPorProfissional != null) return restricaoPorProfissional.RestricaoID;

            var restricaoPorProfissionalComTitulo = art.Profissional.TitulosValidos.FirstOrDefault(titulo => titulo.TituloProfissional.PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART))?.TituloProfissional?.ObterRestricaoPorTipo(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART);
            if (restricaoPorProfissionalComTitulo != null) return restricaoPorProfissionalComTitulo.RestricaoID;

            var restricaoPorContratante = pessoaContratante?.ObterRestricaoPorTipo(ETipoRestricao.Decisão_Judicial________Impede_cobrança_ART);
            return restricaoPorContratante?.RestricaoID;
        }
        private decimal? ObterValorPorCriterio(Titulo tituloFinanceiro, CriterioCobranca criterio, long? faixaReferenciaPrimaryKeyID)
        {
            if (criterio.Valor.HasValue) return criterio.Valor;

            if (!faixaReferenciaPrimaryKeyID.HasValue || faixaReferenciaPrimaryKeyID <= 0)
            {
                tituloFinanceiro.AdicionarQuebraDeRegra("Chave referência não informada para cálculo do valor!");
                return null;
            }

            if (string.IsNullOrEmpty(criterio.TabelaFaixaReferencia) || string.IsNullOrEmpty(criterio.CampoRetornoFaixaReferencia) || string.IsNullOrEmpty(criterio.CampoPrimaryKeyFaixaReferencia))
            {
                tituloFinanceiro.AdicionarQuebraDeRegra($"O critério {criterio.TipoCriterioCobranca.Descricao} não está configurado corretamente!");
                return null;
            }

            var valorReferencia = _criterioCobrancaRepository.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(criterio.TabelaFaixaReferencia, criterio.CampoRetornoFaixaReferencia, criterio.CampoPrimaryKeyFaixaReferencia, faixaReferenciaPrimaryKeyID.Value);
            if (!valorReferencia.EhValido)
            {
                tituloFinanceiro.AdicionarQuebrasDeRegra(valorReferencia.ObterMensagens());
                return null;
            }

            var faixaCriterioCobranca = criterio.ObterFaixaPeloIntervalo(valorReferencia.Valor ?? 0);
            if (faixaCriterioCobranca != null) return faixaCriterioCobranca.Valor;

            tituloFinanceiro.AdicionarQuebraDeRegra($"O critério {criterio.TipoCriterioCobranca.Descricao} não está configurado corretamente!");
            return null;
        }
    }
}