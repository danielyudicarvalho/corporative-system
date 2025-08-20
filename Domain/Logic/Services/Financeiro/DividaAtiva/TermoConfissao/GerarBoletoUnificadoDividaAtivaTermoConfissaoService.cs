namespace Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.MemoriaCalculo;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    public partial class Gerar2ViaBoletoDividaAtivaTermoConfissaoService
    {
        public DividaAtivaTermoConfissao GerarUnificado(int dividaAtivaTermoConfissaoID, int mariorNumeroParcela, DateTime dataVencimento, UsuarioLogado usuarioLogado)
        {

            var termoConfissao = ObterValidarTermoConfissao(dividaAtivaTermoConfissaoID);

            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao.VerificaSePodeGerarBoletoUnificado(mariorNumeroParcela);

            if (!termoConfissao.EhValido) return termoConfissao;

            var parcelas = termoConfissao.ObterParcelasAtivasSemPagamentoMenorIgual(mariorNumeroParcela);

            var guias = new List<Guia>();
            var memorias = new List<DividaAtivaMemoriaCalculo>();

            foreach (var parcela in parcelas)
            {
                var novasGuias = parcela.CopiarGuiasParaGerar2Via(usuarioLogado.UsuarioID);

                if (parcela.ParcelaEstaAtrasada)
                {
                    if (!GerarMemoriaDeCalculo(parcela, termoConfissao, out var memoriaCalculo, usuarioLogado)) return termoConfissao;
                    
                    if (!GerarGuiasDeAcrescimo(memoriaCalculo, novasGuias, termoConfissao, usuarioLogado)) return termoConfissao;

                    memorias.Add(memoriaCalculo);                    
                }               
                
                guias.AddRange(novasGuias);
                
            }

            using (var transacao = new TransactionScope())
            {
                if (!GerarBoletoUnificado(dataVencimento, guias, termoConfissao, out var novoBoleto, usuarioLogado)) return termoConfissao;

                termoConfissao.InformarMemoriasDeCalculoEBoletoUnificado(memorias, mariorNumeroParcela, novoBoleto, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;

                if (repository.Atualizar(termoConfissao))
                {
                    termoConfissao.AdicionarMensagem($"Boleto {novoBoleto.NossoNumero} gerada com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                    termoConfissao.AdicionarQuebraDeRegra("Não foi possível gerar o boleto!");
            }

            return termoConfissao;

        }

        private bool GerarBoletoUnificado(DateTime dataVencimento, List<Guia> novasGuias, DividaAtivaTermoConfissao termoConfissao, out Boleto novoBoleto, UsuarioLogado usuarioLogado)
        {
            novoBoleto = boletoService.GerarBoletoBloqueandoSegundaViaManutencao(novasGuias, termoConfissao.PessoaInteressado, dataVencimento, $"TC. Nº{termoConfissao.Numero}", usuarioLogado);

            if (!novoBoleto.EhValido)
                termoConfissao.AdicionarQuebrasDeRegra(novoBoleto.ObterMensagens());

            return novoBoleto.EhValido;
        }
    }
}