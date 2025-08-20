namespace Domain.Logic.Services.Anuidade
{
    using System;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Financeiro.Boleto;
    using Interfaces.Service.Modules.Anuidade;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Linq;
    using ConstantTypes;
    public class AtualizarAnuidadeBaixadaPorRetornoOnlineService : IAtualizarAnuidadeBaixadaPorRetornoOnlineService
    {
        private readonly IBoletoService _boletoService;
        private readonly IAnuidadeProfissionalService _anuidadeProfissionalService;
        private readonly IAnuidadeEmpresaService _anuidadeEmpresaService;

        public AtualizarAnuidadeBaixadaPorRetornoOnlineService(IBoletoService boletoService, IAnuidadeProfissionalService anuidadeProfissionalService,
            IAnuidadeEmpresaService anuidadeEmpresaService)
        {
            _boletoService = boletoService;
            _anuidadeProfissionalService = anuidadeProfissionalService;
            _anuidadeEmpresaService = anuidadeEmpresaService;
        }

        public List<Mensagem> Atualizar(UsuarioLogado usuarioLogado)
        {
            var mensagens = new List<Mensagem>();

            var boletos = _boletoService.ObterBoletosBaixadosPorRetornoOnlineParaBaixarParcelaAnuidade().ToList();
            if (!boletos.Any()) return mensagens;

            foreach (var boleto in boletos)
            {
                if (boleto.ParcelasAnuidadeProfissional.Any() || boleto.Guias.First().Titulo.AnuidadesProfissionalAtivas.Any())
                {
                    AtualizarAnuidadeProfissional(boleto, mensagens, usuarioLogado);
                    continue;
                }

                AtualizarAnuidadeEmpresa(boleto, mensagens, usuarioLogado);
            }

            return mensagens;
        }

        private void AtualizarAnuidadeProfissional(Boleto boleto, List<Mensagem> mensagens, UsuarioLogado usuarioLogado)
        {
            foreach (var numero in boleto.ObterNumerosDeParcelas())
            {
                var anuidadeProfissional = _anuidadeProfissionalService.BaixarManual(boleto.Guias.First().TituloID, numero, boleto.GuiasAtivasPorParcela(numero).First().ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE) ?? DateTime.MinValue, boleto.GuiasAtivasPorParcela(numero).Sum(g => g.ValorPagoComArquivoDeRetornoSemDescontoPorSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)), usuarioLogado);
                if (!anuidadeProfissional.EhValido)
                {
                    mensagens.AddRange(anuidadeProfissional.ObterMensagens());
                    break;
                }
            }
        }
        private void AtualizarAnuidadeEmpresa(Boleto boleto, List<Mensagem> mensagens, UsuarioLogado usuarioLogado)
        {

            foreach (var numero in boleto.ObterNumerosDeParcelas())
            {

                var anuidadeEmpresa = _anuidadeEmpresaService.BaixarManual(boleto.Guias.First().TituloID, numero, boleto.GuiasAtivasPorParcela(numero).First().ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE) ?? DateTime.MinValue, boleto.GuiasAtivasPorParcela(numero).Sum(g => g.ValorPagoComArquivoDeRetornoSemDescontoPorSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)), usuarioLogado);
                if (!anuidadeEmpresa.EhValido)
                {
                    mensagens.AddRange(anuidadeEmpresa.ObterMensagens());
                    break;
                }
            }
        }
    }
}