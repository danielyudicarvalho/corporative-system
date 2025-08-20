namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Architecture;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.Poco.DividaAtiva;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class AtualizarSituacaoDividaAtivaAdmService : BaseService<DividaAtiva>, IAtualizarSituacaoDividaAtivaAdmService
    {
        private readonly IDividaAtivaRepository repository;
        public AtualizarSituacaoDividaAtivaAdmService(IDividaAtivaRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public void AtualizarSituacao(Action<DividaAtiva, int, int> atualizacao, Action<string> fimAtualizacao, UsuarioLogado usuarioLogado)
        {
            var dividas = new List<DividaAtiva>();

            dividas.AddRange(repository.ObterDividasAguardandoAssinaturaCDAOuAguardandoPrazoCADIN().ToList());
            dividas.AddRange(repository.ObterDividasComCartaDeCobrancaGeradaParaAtualizarDataVencimentoDaCarta().ToList());
            dividas.AddRange(repository.ObterDividasEmPagamentoComBaixaAutomatica().ToList());
            dividas.AddRange(repository.ObterDividasPagasEmCartorioParaAtualizarAnuidade().ToList());
            dividas.AddRange(repository.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida().ToList());
            dividas.AddRange(repository.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas().ToList());

            var atualizarSituacaoDividaAtivaAdm = new AtualizarSituacaoDividaAtivaAdmPoco { Dividas = dividas };

            foreach (var dividaAtiva in atualizarSituacaoDividaAtivaAdm.Dividas)
            {

                AtualizarDataPrevisaoParaInscricaoEmDivida(atualizarSituacaoDividaAtivaAdm, dividaAtiva,usuarioLogado.UsuarioID);

                if (dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_CARTÓRIO)
                {
                    dividaAtiva.ExecutarRotinaAposQuitacaoAnuidade(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio ?? MinValue, usuarioLogado.UsuarioID);
                    if (dividaAtiva.EhValido && repository.Atualizar(dividaAtiva)) atualizarSituacaoDividaAtivaAdm.AtualizarContadoresAnuidadePagaEmCartorio();
                }
                else
                {
                    var situacaoOriginal = dividaAtiva.SituacaoValorID;
                    var situacaoPagamentoOriginal = dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID;
                    var dataVencimentoOriginalCarta = dividaAtiva.DividaAtivaCobrancaValida.CartaCobranca?.DataVencimento;

                    dividaAtiva.AtualizarSituacaoAutomatica(usuarioLogado.UsuarioID);
                    dividaAtiva.AtualizarSituacaoPagamentoQuitadoPorBaixaAutomatica(usuarioLogado.UsuarioID);
                    if (dividaAtiva.EhValido)
                    {
                        using (var transacao = new TransactionScope())
                        {
                            dividaAtiva.EhValido = repository.Atualizar(dividaAtiva);
                            if (dividaAtiva.EhValido)
                            {
                                if (situacaoOriginal != dividaAtiva.SituacaoValorID)
                                {
                                    switch (dividaAtiva.SituacaoValorID)
                                    {
                                        case ESituacaoDividaAtiva.CDA_GERADA:
                                        case ESituacaoDividaAtiva.CADIN:
                                        case ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO:
                                            atualizarSituacaoDividaAtivaAdm.AtualizarContadoresNovaSituacao(dividaAtiva.SituacaoValorID);
                                            atualizarSituacaoDividaAtivaAdm.AtualizarProcessados();
                                            atualizacao(dividaAtiva, atualizarSituacaoDividaAtivaAdm.Dividas.Count, atualizarSituacaoDividaAtivaAdm.Processados);
                                            transacao.Complete();
                                            continue;
                                    }
                                }

                                if (situacaoPagamentoOriginal != dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID && dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.PAGO)
                                {
                                    dividaAtiva.ExecutarRotinaAposQuitacaoAnuidade(dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido.Pagamento.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? MinValue, usuarioLogado.UsuarioID);
                                    if (dividaAtiva.EhValido)
                                    {
                                        dividaAtiva.EhValido = repository.Atualizar(dividaAtiva);
                                        if (dividaAtiva.EhValido) atualizarSituacaoDividaAtivaAdm.AtualizarContadoresSituacaoPagamentoQuite();
                                    }
                                    else
                                    {
                                        if (situacaoPagamentoOriginal.HasValue)
                                            dividaAtiva.AtribuirSituacaoPagamentoGerandoHistorico(situacaoPagamentoOriginal.Value, usuarioLogado.UsuarioID);
                                        else
                                            dividaAtiva.DividaAtivaCobrancaValida.AtribuirSituacaoPagamento(null, usuarioLogado.UsuarioID);

                                        dividaAtiva.EhValido = repository.Atualizar(dividaAtiva);
                                    }
                                }

                                if (dataVencimentoOriginalCarta != dividaAtiva.DividaAtivaCobrancaValida.CartaCobranca?.DataVencimento)
                                    atualizarSituacaoDividaAtivaAdm.AtualizarContadoresDataVencimentoCartaCobranca();
                            }

                            if (dividaAtiva.EhValido) transacao.Complete();
                        }
                    }
                }
                atualizarSituacaoDividaAtivaAdm.AtualizarProcessados();
                atualizacao(dividaAtiva, atualizarSituacaoDividaAtivaAdm.Dividas.Count, atualizarSituacaoDividaAtivaAdm.Processados);
            }

            AtualizarSituacaoEmPagamentoInadimplente(atualizarSituacaoDividaAtivaAdm, usuarioLogado.UsuarioID);
            AdicionarAnuidadesAposQuitacao(usuarioLogado.UsuarioID);

            //AtualizarSituacaoInadimplentePago(atualizarSituacaoDividaAtivaAdm, usuarioLogado.UsuarioID);

            atualizarSituacaoDividaAtivaAdm.EscreverMensagemRetorno();
            fimAtualizacao(atualizarSituacaoDividaAtivaAdm.MensagemRetorno);
        }

        //private void AtualizarSituacaoInadimplentePago(AtualizarSituacaoDividaAtivaAdmPoco atualizarSituacaoDividaAtivaAdm, int usuarioID)
        //{
        //    var dividas = new List<DividaAtiva>();
        //    dividas.AddRange(repository.ObterDividasInadimplenteComBaixaAutomatica().ToList());

        //    foreach (var divida in dividas)
        //    {
        //        using (var transacao = new TransactionScope())
        //        {
        //            divida.AtribuirSituacaoPagamentoGerandoHistorico(ESituacaoPagamentoDividaAtivaCobranca.PAGO, usuarioID);
        //            divida.EhValido = repository.Atualizar(divida);
        //            if (divida.EhValido)
        //                atualizarSituacaoDividaAtivaAdm.AtualizarContadoresSituacaoPagamentoQuite();
        //            transacao.Complete();
        //        }
        //        atualizarSituacaoDividaAtivaAdm.AtualizarProcessados();
        //    }
        //}

        private void AtualizarSituacaoEmPagamentoInadimplente(AtualizarSituacaoDividaAtivaAdmPoco atualizarSituacaoDividaAtivaAdm, int usuarioID)
        {
            var dividas = new List<DividaAtiva>();
            dividas.AddRange(repository.ObterDividasEmPagamentoComBoletoVencido().ToList());

            foreach (var divida in dividas)
            {
                using (var transacao = new TransactionScope())
                {
                    divida.AtribuirSituacaoPagamentoGerandoHistorico(ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE, usuarioID);
                    divida.EhValido = repository.Atualizar(divida);
                    if (divida.EhValido) transacao.Complete();
                }
                atualizarSituacaoDividaAtivaAdm.AtualizarProcessados();
            }
        }

        private void AtualizarDataPrevisaoParaInscricaoEmDivida(AtualizarSituacaoDividaAtivaAdmPoco atualizar ,DividaAtiva dividaAtiva, int usuarioID)
        {
            if(dividaAtiva.SituacaoValorID != ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA || dividaAtiva.DividaAtivaCobrancaValida?.NotificacaoInscricao?.ProcessoAdmPostagem == null 
                                                                                      || !new []{ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL,ESituacaoPostagem.RECEBIDO_AR }.
                                                                                          Contains(dividaAtiva.DividaAtivaCobrancaValida.NotificacaoInscricao.ProcessoAdmPostagem.SituacaoPostagemValorID)) return;

            dividaAtiva.InformarDataPrevisaoInscricaoEmDivida(usuarioID);
            if (dividaAtiva.EhValido)
            {
                atualizar.AtualizarContadorDataPrevisaoInscricaoDivida();
            }

        }


        private void AdicionarAnuidadesAposQuitacao(int usuarioID)
        {
            var dividas = repository.ObterDividasDeAnuidadeQueEstaoComSituacaoDoPagamentoPagoEAnuidaeEmAberto().ToList();

            foreach (var divida in dividas)
            {
                if(divida.DividaAtivaCobrancaValida?.SituacaoPagamentoValorID != ESituacaoPagamentoDividaAtivaCobranca.PAGO) continue;

                divida.ExecutarRotinaAposQuitacaoAnuidade(divida.DividaAtivaCobrancaValida?.ControlePagamentoValido?.Pagamento?.Titulo.ObterDataPagamento(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) ?? Today,usuarioID);
                if (divida.EhValido)
                {
                    repository.Atualizar(divida);
                }
            }
        }
       
    }
}