namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using System;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Poco.DividaAtiva.TermoConfissao;
    using ConstantTypes.DividaAtiva;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.MemoriaCalculo;
    using Entities.DividaAtiva.TermoConfissao;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Repository.Modules.Financeiro.Boleto;
    using Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using Interfaces.Service.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using ConstantTypes;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System.Collections.Generic;
    using System.Linq;
    public partial class DividaAtivaTermoConfissaoService : BaseDividaAtivaTermoConfissaoService, IDividaAtivaTermoConfissaoService
    {
        private readonly IDividaAtivaRepository dividaAtivaRepository;
        private readonly IBoletoRepository boletoRepository;
        private readonly IBoletoSistemaLegadoRepository boletoSistemaLegadoRepository;
        private readonly IGerarTituloDividaAtivaTermoConfissaoService gerarTituloDividaAtivaTermoConfissaoService;
        private readonly IDividaAtivaMemoriaCalculoService memoriaCalculoService;
        private readonly INovoProcessoAdministrativoService novoProcessoAdministrativoService;
        private readonly ICalendarioRepository calendarioRepository;

        public DividaAtivaTermoConfissaoService(IDividaAtivaRepository dividaAtivaRepository, IDividaAtivaTermoConfissaoRepository repository, IBoletoRepository boletoRepository,
            IBoletoSistemaLegadoRepository boletoSistemaLegadoRepository, IGerarTituloDividaAtivaTermoConfissaoService gerarTituloDividaAtivaTermoConfissaoService, IDividaAtivaMemoriaCalculoService memoriaCalculoService,
            INovoProcessoAdministrativoService novoProcessoAdministrativoService, ICalendarioRepository calendarioRepository) : base(repository)
        {
            this.dividaAtivaRepository = dividaAtivaRepository;
            this.boletoRepository = boletoRepository;
            this.boletoSistemaLegadoRepository = boletoSistemaLegadoRepository;
            this.gerarTituloDividaAtivaTermoConfissaoService = gerarTituloDividaAtivaTermoConfissaoService;
            this.memoriaCalculoService = memoriaCalculoService;
            this.novoProcessoAdministrativoService = novoProcessoAdministrativoService;
            this.calendarioRepository = calendarioRepository;
        }

        public DividaAtivaTermoConfissao ObterParaVisualizar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = ObterPorID(dividaAtivaTermoConfissaoID);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.VerificaSePodeAcessarInformacao(usuarioLogado, termoConfissao.PessoaInteressadoID);
            return termoConfissao;
        }

        public DividaAtivaTermoConfissao CalcularParcelamentoConfissaoDivida(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado)
        {
            dividasIDs = dividasIDs ?? new List<int>();
            var dividas = ObterDividas(dividasIDs);
            var dividaAtivaTermoConfissao = new DividaAtivaTermoConfissao();

            dividaAtivaTermoConfissao.VerificaSeDividasPodemGerarTermoConfissaoDigital(dividas);
            if (!dividaAtivaTermoConfissao.EhValido) return dividaAtivaTermoConfissao;

            var memorias = GerarMemoriasDeCalculo(dividaAtivaTermoConfissao, dividas, usuarioLogado);
            if (!dividaAtivaTermoConfissao.EhValido) return dividaAtivaTermoConfissao;

            return CalcularParcelamentoConfissaoDivida(quantidadeDeParcelas,dataVencimentoPrimeiraParcela, dividas, memorias, dividaAtivaTermoConfissao, usuarioLogado);
        }

        public DividaAtivaTermoConfissao CalcularParcelamentoConfissaoDividaRecuperacaoCredito(List<int> dividasIDs, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, UsuarioLogado usuarioLogado)
        {

            dividasIDs = dividasIDs ?? new List<int>();
            var dividas = ObterDividas(dividasIDs);
            var dividaAtivaTermoConfissao = new DividaAtivaTermoConfissao();

            dividaAtivaTermoConfissao.VerificaSeDividasPodemGerarTermoConfissaoDeRecuperacaoCredito(dividas, calendarioRepository.ObterValidoPorTipo(ETipoCalendario.Recuperação_de_Crédito));
            if (!dividaAtivaTermoConfissao.EhValido) return dividaAtivaTermoConfissao;

            var memorias = GerarMemoriasDeCalculoRecuperacaoDeCredito(dividaAtivaTermoConfissao, dividas, usuarioLogado);
            if (!dividaAtivaTermoConfissao.EhValido) return dividaAtivaTermoConfissao;

            return CalcularParcelamentoConfissaoDividaRecuperacaoDeCredito(quantidadeDeParcelas,dataVencimentoPrimeiraParcela, dividas, memorias, dividaAtivaTermoConfissao, usuarioLogado);
        }

        public List<ResumoValorRecuperacaoCreidito> ObterResumoValorRecuperacaoCredito(List<int> dividasIDs, UsuarioLogado usuarioLogado)
        {
            dividasIDs = dividasIDs ?? new List<int>();
            var dividas = ObterDividas(dividasIDs);
            var dividaAtivaTermoConfissao = new DividaAtivaTermoConfissao();

            dividaAtivaTermoConfissao.VerificaSeDividasPodemGerarTermoConfissaoDeRecuperacaoCredito(dividas, calendarioRepository.ObterValidoPorTipo(ETipoCalendario.Recuperação_de_Crédito));
            if (!dividaAtivaTermoConfissao.EhValido) return null;

            var memorias = GerarMemoriasDeCalculoRecuperacaoDeCredito(dividaAtivaTermoConfissao, dividas, usuarioLogado);
            if (!dividaAtivaTermoConfissao.EhValido) return null;

            var valorTotal = memorias.Sum(x => x.ValorAtualizado);
            var valorJuros = memorias.Sum(x => x.AcrescimosPorTipo(EAcrescimoDecrescimo.Juros).Sum(a => a.Valor));

            var lista = new List<ResumoValorRecuperacaoCreidito>();

            foreach (int valor in Enum.GetValues(typeof(EPercentualDescontoRecuperacaoCredito)))
            {
                var elemento = (EPercentualDescontoRecuperacaoCredito) valor;

                var resumo = new ResumoValorRecuperacaoCreidito {Valor = valorTotal, PorcentagemDesconto = valor, ValorJuros = valorJuros,FormaPagamento = elemento.Descricao()};

                resumo.ValorDesconto = gerarTituloDividaAtivaTermoConfissaoService.CalcularValorDescontoRecuperacaoDeCreditoPorPercentual(resumo.ValorJuros, elemento);

                resumo.ValorDevido = valorTotal - resumo.ValorDesconto;

                lista.Add(resumo);
            }

            return lista;

        }

        public int ObterQuantidadeMaximaDeParcelas(List<int> dividasIDs)
        {
            dividasIDs = dividasIDs ?? new List<int>();
            var dividas = ObterDividas(dividasIDs);
            if (!dividas.Any()) return 0;

            var divida = dividas.First();

            var criterio = gerarTituloDividaAtivaTermoConfissaoService.ObterEValidarCriterioPorFaseTipoProcessoETipoPessoa(divida.FaseValorID, divida.ObterTipoProcessoParaCalculoTermoConfissao(), divida.ObterInteressado().TipoPessoa);
            return criterio.QuantidadeMaximaParcelamento;
        }

        private List<DividaAtiva> ObterDividas(List<int> dividasIDs)
        {
            dividasIDs = dividasIDs ?? new List<int>();
            var dividas = dividasIDs.Any() ? dividaAtivaRepository.ObterPorIds(dividasIDs).ToList() : new List<DividaAtiva>();
            if (dividas.All(d => d.FaseValorID != EFaseDividaAtiva.Executiva)) return dividas;

            foreach (var certidao in dividas.First(f => f.FaseValorID == EFaseDividaAtiva.Executiva).DividaAtivaCobrancaValida.ExecucaoFiscal.CertidoesDividaAtiva)
            {
                dividas.Add(certidao.Cobrancas.First().Dividas.First());
            }

            return dividas;
        }
        private DividaAtivaTermoConfissao CalcularParcelamentoConfissaoDivida(int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela, List<DividaAtiva> dividas, List<DividaAtivaMemoriaCalculo> memorias, DividaAtivaTermoConfissao termoConfissao, UsuarioLogado usuarioLogado)
        {
            var divida = dividas.First();
            var titulo = gerarTituloDividaAtivaTermoConfissaoService.Gerar(memorias.Sum(x => x.ValorAtualizado), quantidadeDeParcelas,dataVencimentoPrimeiraParcela, divida.FaseValorID, divida.ObterTipoProcessoParaCalculoTermoConfissao(), divida.ObterInteressado().Pessoa, usuarioLogado);

            if (titulo.EhValido)
                termoConfissao = new DividaAtivaTermoConfissao(termoConfissao.ProcessoAdministrativo, titulo, divida.ObterInteressado().Pessoa, usuarioLogado.UsuarioID);
            else
                termoConfissao.AdicionarQuebrasDeRegra(titulo.ObterMensagens());

            return termoConfissao;
        }

        private DividaAtivaTermoConfissao CalcularParcelamentoConfissaoDividaRecuperacaoDeCredito(int quantidadeDeParcelas,DateTime  dataVencimentoPrimeiraParcela, List<DividaAtiva> dividas, List<DividaAtivaMemoriaCalculo> memorias, DividaAtivaTermoConfissao termoConfissao, UsuarioLogado usuarioLogado)
        {
            var divida = dividas.First();

            var titulo = gerarTituloDividaAtivaTermoConfissaoService.GerarRecuperacaoCredito(memorias,dataVencimentoPrimeiraParcela,quantidadeDeParcelas, divida.FaseValorID, divida.ObterTipoProcessoParaCalculoTermoConfissao(), divida.ObterInteressado().Pessoa, usuarioLogado);

            if (titulo.EhValido)
                termoConfissao = new DividaAtivaTermoConfissao(termoConfissao.ProcessoAdministrativo, titulo, divida.ObterInteressado().Pessoa,termoConfissao.CalendarioRecuperacaoCredito,gerarTituloDividaAtivaTermoConfissaoService.ObterPorcentagemDescontoPorParcela(quantidadeDeParcelas), usuarioLogado.UsuarioID);
            else
                termoConfissao.AdicionarQuebrasDeRegra(titulo.ObterMensagens());

            return termoConfissao;
        }

        private List<DividaAtivaMemoriaCalculo> GerarMemoriasDeCalculo(DividaAtivaTermoConfissao termoConfissao, List<DividaAtiva> dividas, UsuarioLogado usuarioLogado)
        {
            var lista = new List<DividaAtivaMemoriaCalculo>();

            if (dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva))
            {
                var dividaAtiva = dividas.First();
                dividaAtiva.VerificaSePossuiMemoriaDeCalculoParaPagamentoDaDataAtualParaFaseExecutiva();
                if (!dividaAtiva.EhValido)
                {
                    termoConfissao.AdicionarQuebrasDeRegra(dividaAtiva.ObterMensagens());
                    return lista;
                }

                if (dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.EhValido)
                {
                    dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.DividaAtiva = dividaAtiva;
                    lista.Add(dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal);
                    return lista;
                }

                termoConfissao.AdicionarQuebrasDeRegra(dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.ObterMensagens());
                return lista;
            }

            foreach (var dividaAtiva in dividas)
            {
                var memoriaCobranca = memoriaCalculoService.GerarMemoriaCalculoParaPagamento(dividaAtiva, usuarioLogado);
                if (memoriaCobranca.EhValido)
                {
                    memoriaCobranca.DividaAtiva = dividaAtiva;
                    lista.Add(memoriaCobranca);
                    continue;
                }

                termoConfissao.AdicionarQuebrasDeRegra(memoriaCobranca.ObterMensagens());
                return lista;
            }

            return lista;
        }


        private List<DividaAtivaMemoriaCalculo> GerarMemoriasDeCalculoRecuperacaoDeCredito(DividaAtivaTermoConfissao termoConfissao, List<DividaAtiva> dividas, UsuarioLogado usuarioLogado)
        {
            var lista = new List<DividaAtivaMemoriaCalculo>();

            if (dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva))
            {
                var dividaAtiva = dividas.First();
                dividaAtiva.VerificaSePossuiMemoriaDeCalculoParaPagamentoDaDataAtualParaFaseExecutiva();
                if (!dividaAtiva.EhValido)
                {
                    termoConfissao.AdicionarQuebrasDeRegra(dividaAtiva.ObterMensagens());
                    return lista;
                }

                if (dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.EhValido)
                {
                    dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.DividaAtiva = dividaAtiva;
                    lista.Add(dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal);
                    return lista;
                }

                termoConfissao.AdicionarQuebrasDeRegra(dividaAtiva.DividaAtivaCobrancaValida.ExecucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal.ObterMensagens());
                return lista;
            }

            foreach (var dividaAtiva in dividas)
            {
                var memoriaCobranca = memoriaCalculoService.GerarMemoriaCalculoParaRecuperacaoDeCredito(dividaAtiva, usuarioLogado);
                if (memoriaCobranca.EhValido)
                {
                    memoriaCobranca.DividaAtiva = dividaAtiva;
                    lista.Add(memoriaCobranca);
                    continue;
                }

                termoConfissao.AdicionarQuebrasDeRegra(memoriaCobranca.ObterMensagens());
                return lista;
            }

            return lista;
        }
    }
}