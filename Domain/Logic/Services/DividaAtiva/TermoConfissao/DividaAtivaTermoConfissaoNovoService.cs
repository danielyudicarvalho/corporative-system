namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.DividaAtiva;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.TermoConfissao;
    using Entities.Poco.DividaAtiva;
    using Entities.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using System;
    public partial class DividaAtivaTermoConfissaoService
    {
        public DividaAtivaTermoConfissao ValidarProcessosParaGerarTermoConfissao(List<int> idsProcessos)
        {
            var dividaAtivaTermoConfissao = new DividaAtivaTermoConfissao();
            var dividas = ObterDividas(idsProcessos);

            dividaAtivaTermoConfissao.VerificaSeDividasPodemGerarTermoConfissaoFisico(dividas);
            return dividaAtivaTermoConfissao;
        }

        public DividaAtivaTermoConfissao ValidarProcessosParaGerarTermoConfissaoRecuperacaoCredito(List<int> idsProcessos)
        {
            var dividaAtivaTermoConfissao = new DividaAtivaTermoConfissao();
            var dividas = ObterDividas(idsProcessos);

            dividaAtivaTermoConfissao.VerificaSeDividasPodemGerarTermoConfissaoDeRecuperacaoCredito(dividas, calendarioRepository.ObterValidoPorTipo(ETipoCalendario.Recuperação_de_Crédito));
            return dividaAtivaTermoConfissao;
        }

        public DividaAtivaTermoConfissao Gerar(GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = new DividaAtivaTermoConfissao();
            var dividas = ObterDividas(gerarTermoConfissaoPoco.IdsProcessos);

            termoConfissao = EstadoValidoGerarTermoConfissao(termoConfissao, gerarTermoConfissaoPoco, dividas.FirstOrDefault());
            if (!termoConfissao.EhValido) return termoConfissao;

            if(gerarTermoConfissaoPoco.ParcelamentoJaRealizado)
                termoConfissao.VerificaSeDividasPodemGerarTermoConfissaoFisico(dividas);
            else
                termoConfissao.VerificaSeDividasPodemGerarTermoConfissaoDigital(dividas);

            if (!termoConfissao.EhValido) return termoConfissao;

            using (var transacao = new TransactionScope())
            {
                termoConfissao = GerarProcessoAdministrativo(termoConfissao, dividas.First().ObterInteressado().Pessoa, usuarioLogado);
                if (!termoConfissao.EhValido) return termoConfissao;

                if (gerarTermoConfissaoPoco.ParcelamentoJaRealizado)
                {
                    if (!gerarTermoConfissaoPoco.ParcelamentoRealizadoNoSistemaLegado)
                    {
                        var boleto = boletoRepository.ObterPorNossoNumero(gerarTermoConfissaoPoco.NossoNumero);
                        var boletoHonorarioSucumbencia = boletoRepository.ObterPorID(gerarTermoConfissaoPoco.BoletoHonorarioSucumbenciaID ?? 0);

                        termoConfissao = GerarTermoFisico(termoConfissao, gerarTermoConfissaoPoco, boleto, boletoHonorarioSucumbencia, dividas, usuarioLogado.UsuarioID);
                        if (!termoConfissao.EhValido) return termoConfissao;
                    }
                    else
                    {
                        termoConfissao = GerarTermoFisicoSistemaLegado(termoConfissao, gerarTermoConfissaoPoco, dividas, usuarioLogado.UsuarioID);
                        if (!termoConfissao.EhValido) return termoConfissao;
                    }

                    termoConfissao.AtribuirSituacaoPagamentoParaAsDividas(usuarioLogado.UsuarioID);
                }
                else
                {
                    termoConfissao = GerarTermo(gerarTermoConfissaoPoco.QuantidadeParcelas ?? 0,gerarTermoConfissaoPoco.DataVencimentoPrimeiraParcela ?? DateTime.MinValue, dividas, termoConfissao, usuarioLogado);
                    if (!termoConfissao.EhValido) return termoConfissao;
                }

                if (termoConfissao.EhValido && repository.Inserir(termoConfissao))
                {
                    if (dividas.Any(x => x.FaseValorID == EFaseDividaAtiva.Executiva))
                    {
                        dividas.First().CobrancasAtivas.Last(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Execução_Fiscal).ExecucaoFiscal.InformarTermoDeConfissao(termoConfissao.DividaAtivaTermoConfissaoID);

                        termoConfissao.EhValido = dividaAtivaRepository.AtualizarTodos(dividas);
                    }
                }

                if (termoConfissao.EhValido)
                {
                    termoConfissao.AdicionarMensagemDeSucesso("Termo de Confissão gerado com sucesso!");
                    transacao.Complete();
                }
                else
                    termoConfissao.AdicionarQuebraDeRegra("Não foi possível gerar o Termo de Confissão!");
            }

            return termoConfissao;
        }

        public DividaAtivaTermoConfissao GerarRecuperacaoCredito(GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = new DividaAtivaTermoConfissao();
            var dividas = ObterDividas(gerarTermoConfissaoPoco.IdsProcessos);

            termoConfissao.CalendarioRecuperacaoCredito = calendarioRepository.ObterValidoPorTipo(ETipoCalendario.Recuperação_de_Crédito);
            termoConfissao.VerificaSeDividasPodemGerarTermoConfissaoDeRecuperacaoCredito(dividas, termoConfissao.CalendarioRecuperacaoCredito);
            if (!termoConfissao.EhValido) return termoConfissao;

            using (var transacao = new TransactionScope())
            {
                termoConfissao = GerarProcessoAdministrativo(termoConfissao, dividas.First().ObterInteressado().Pessoa, usuarioLogado);
                if (!termoConfissao.EhValido) return termoConfissao;

                termoConfissao = GerarTermoRecuperacao(gerarTermoConfissaoPoco.QuantidadeParcelas ?? 0,gerarTermoConfissaoPoco.DataVencimentoPrimeiraParcela ?? DateTime.MinValue, dividas, termoConfissao, usuarioLogado);
                if (!termoConfissao.EstadoValido()) return termoConfissao;

                if (repository.Inserir(termoConfissao))
                {
                    if (dividas.Any(x => x.FaseValorID == EFaseDividaAtiva.Executiva))
                    {
                        dividas.First().CobrancasAtivas.Last(x => x.TipoCobrancaValorID == ETipoCobrancaDividaAtiva.Execução_Fiscal).ExecucaoFiscal.InformarTermoDeConfissao(termoConfissao.DividaAtivaTermoConfissaoID);

                        termoConfissao.EhValido = dividaAtivaRepository.AtualizarTodos(dividas);
                    }
                }

                if (termoConfissao.EhValido)
                {
                    termoConfissao.AdicionarMensagemDeSucesso("Termo de Confissão gerado com sucesso!");
                    transacao.Complete();
                }
                else
                    termoConfissao.AdicionarQuebraDeRegra("Não foi possível gerar o Termo de Confissão!");
            }

            return termoConfissao;

        }

        private DividaAtivaTermoConfissao GerarProcessoAdministrativo(DividaAtivaTermoConfissao termoConfissao, Pessoa interessado, UsuarioLogado usuarioLogado)
        {
            var assunto = "Termo Confissão de Dívida Ativa";
            if (termoConfissao.CalendarioRecuperacaoCredito != null)
                assunto += " - Recuperação de Créditos";

            termoConfissao.ProcessoAdministrativo = new ProcessoAdministrativo
            {
                NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Público________Interno,
                Assunto = assunto,
                AreaAtualID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                AreaInteressadaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                AreaOrigemID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                NaturezaProcessoAdministrativo = ENaturezaProcessoAdministrativo.Digital,
                ServicoID = (int)EServico.Cobrança_em_Dívida_Ativa,
                UsuarioRecebimentoAtualID = usuarioLogado.UsuarioID,
                Interessados = new List<ProcessoAdmInteressado>
                {
                    new ProcessoAdmInteressado
                    {
                        CpfCnpj = interessado.CpfCnpj,
                        Nome = interessado.Nome,
                        Email = interessado.Email,
                        PessoaID = interessado.PessoaID
                    }
                }
            };

            termoConfissao.ProcessoAdministrativo = novoProcessoAdministrativoService.Novo(termoConfissao.ProcessoAdministrativo, usuarioLogado);
            if (termoConfissao.ProcessoAdministrativo.EhValido)
            {
                termoConfissao.Numero = termoConfissao.ProcessoAdministrativo.NumeroProtocoloFormatado;
                termoConfissao.ProcessoAdministrativoID = termoConfissao.ProcessoAdministrativo.ProcessoAdministrativoID;
                return termoConfissao;
            }

            termoConfissao.AdicionarQuebrasDeRegra(termoConfissao.ProcessoAdministrativo.ObterMensagens());
            return termoConfissao;
        }
        private DividaAtivaTermoConfissao GerarTermo(int quantidadeParcelas, DateTime dataVencimentoPrimeiraParcela, List<DividaAtiva> dividas, DividaAtivaTermoConfissao termoConfissao, UsuarioLogado usuarioLogado)
        {
            var memorias = GerarMemoriasDeCalculo(termoConfissao, dividas.ToList(), usuarioLogado);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao = CalcularParcelamentoConfissaoDivida(quantidadeParcelas,dataVencimentoPrimeiraParcela, dividas.ToList(), memorias, termoConfissao, usuarioLogado);
            if (!termoConfissao.EhValido) return termoConfissao;

            if (dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva))
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtivaComMemoriaDeCalculo(dividas.First().DividaAtivaCobrancaValida.ExecucaoFiscal, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }
            else
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtivaComMemoriaDeCalculo(memorias, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }

            termoConfissao.AdicionarHistoricoTermoConfissaoGeradoNasDividas(dividas, usuarioLogado.UsuarioID);
            return termoConfissao;
        }

        private DividaAtivaTermoConfissao GerarTermoRecuperacao(int quantidadeParcelas,DateTime  dataVencimentoPrimeiraParcela, List<DividaAtiva> dividas, DividaAtivaTermoConfissao termoConfissao, UsuarioLogado usuarioLogado)
        {
            var memorias = GerarMemoriasDeCalculoRecuperacaoDeCredito(termoConfissao, dividas.ToList(), usuarioLogado);
            if (!termoConfissao.EhValido) return termoConfissao;

            termoConfissao = CalcularParcelamentoConfissaoDividaRecuperacaoDeCredito(quantidadeParcelas,dataVencimentoPrimeiraParcela, dividas.ToList(), memorias, termoConfissao, usuarioLogado);
            if (!termoConfissao.EhValido) return termoConfissao;

            if (dividas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva))
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtivaComMemoriaDeCalculo(dividas.First().DividaAtivaCobrancaValida.ExecucaoFiscal, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }
            else
            {
                termoConfissao.AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtivaComMemoriaDeCalculo(memorias, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;
            }

            termoConfissao.AdicionarHistoricoTermoConfissaoGeradoNasDividas(dividas, usuarioLogado.UsuarioID);
            return termoConfissao;
        }


        private DividaAtivaTermoConfissao EstadoValidoGerarTermoConfissao(DividaAtivaTermoConfissao termoConfissao, GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, DividaAtiva dividaAtiva)
        {
            foreach (var parcela in gerarTermoConfissaoPoco.ParcelasSistemaLegado.Where(p => !string.IsNullOrWhiteSpace(p.NossoNumeroParcela)))
            {
                parcela.DividaAtiva = dividaAtiva;
                parcela.Boleto = boletoRepository.ObterPorNossoNumero(parcela.NossoNumeroParcela);
                if (parcela.Boleto != null) continue;

                parcela.BoletoSistemaLegado = boletoSistemaLegadoRepository.ObterPorNossoNumero(parcela.NossoNumeroParcela);
            }

            gerarTermoConfissaoPoco.EstadoValido();
            if (gerarTermoConfissaoPoco.EhValido) return termoConfissao;

            termoConfissao.AdicionarQuebrasDeRegra(gerarTermoConfissaoPoco.ObterMensagens());
            return termoConfissao;
        }
    }
}