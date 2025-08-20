namespace Domain.Logic.Services.Anuidade.Cobranca
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Processo;
    using Entities.Anuidade.Cobranca;
    using Entities.Anuidade.Poco.Cobranca;
    using Entities.Autenticacao;
    using Entities.Poco.Processo.Administrativo;
    using System;
    using System.Linq;
    using System.Transactions;
    public partial class AnuidadeCobrancaService
    {
        public void AtualizarAndamento(Action<AnuidadeCobranca, int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado)
        {
            var atualizarAndamentoAnuidadeCobranca = new AtualizarAndamentoAnuidadeCobrancaPoco { Cobrancas = _repository.ObterCobrancasParaAtualizarAndamento().ToList() };

            foreach (var anuidadeCobranca in atualizarAndamentoAnuidadeCobranca.Cobrancas)
            {
                var situacaoOriginal = anuidadeCobranca.SituacaoValorID;
                var novaAcaoOriginal = anuidadeCobranca.NovaAcaoValorID;

                anuidadeCobranca.AtualizarNovaAcao(usuarioLogado.UsuarioID);
                anuidadeCobranca.AtualizarAndamento(usuarioLogado.UsuarioID);

                if (anuidadeCobranca.EhValido)
                {
                    if (situacaoOriginal != anuidadeCobranca.SituacaoValorID)
                    {
                        switch (anuidadeCobranca.SituacaoValorID)
                        {
                            case ESituacaoAnuidadeCobranca.ENCERRADA:
                                AtualizarSituacaoEncerrar(usuarioLogado, anuidadeCobranca);
                                if (anuidadeCobranca.EhValido) atualizarAndamentoAnuidadeCobranca.AtualizarContadoresNovaSituacao(anuidadeCobranca.SituacaoValorID);
                                break;
                            case ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA:
                                AtualizarSituacaoEncaminharParaDivida(usuarioLogado, anuidadeCobranca);
                                if (anuidadeCobranca.EhValido) atualizarAndamentoAnuidadeCobranca.AtualizarContadoresNovaSituacao(anuidadeCobranca.SituacaoValorID);
                                break;
                            case ESituacaoAnuidadeCobranca.EM_PAGAMENTO:
                            case ESituacaoAnuidadeCobranca.ASSINADO:
                                anuidadeCobranca.EhValido = _repository.Atualizar(anuidadeCobranca);
                                if (anuidadeCobranca.EhValido) atualizarAndamentoAnuidadeCobranca.AtualizarContadoresNovaSituacao(anuidadeCobranca.SituacaoValorID);
                                break;
                        }
                    }
                    else if (novaAcaoOriginal != anuidadeCobranca.NovaAcaoValorID)
                    {
                        anuidadeCobranca.EhValido = _repository.Atualizar(anuidadeCobranca);
                        if (anuidadeCobranca.EhValido) atualizarAndamentoAnuidadeCobranca.AtualizarContadoresNovaAcao(anuidadeCobranca.NovaAcaoValorID);
                    }
                }

                atualizarAndamentoAnuidadeCobranca.Processados++;
                atualizacaoAndamento(anuidadeCobranca, atualizarAndamentoAnuidadeCobranca.Cobrancas.Count, atualizarAndamentoAnuidadeCobranca.Processados);
            }

            atualizarAndamentoAnuidadeCobranca.EscreverMensagemRetorno();
            fimAtualizacaoAndamento(atualizarAndamentoAnuidadeCobranca.MensagemRetorno);
        }
        private void AtualizarSituacaoEncerrar(UsuarioLogado usuarioLogado, AnuidadeCobranca anuidadeCobranca)
        {
            using (var transacao = new TransactionScope())
            {
                if (!anuidadeCobranca.ProcessoAdministrativo.UsuarioRecebimentoAtualID.HasValue)
                {
                    var processoAdm = _receberProcessoAdministrativoService.Receber(anuidadeCobranca.ProcessoAdministrativoID, usuarioLogado);
                    if (!processoAdm.EhValido)
                    {
                        anuidadeCobranca.EhValido = false;
                        anuidadeCobranca.AdicionarMensagens(processoAdm.ObterMensagens());
                        return;
                    }
                }

                anuidadeCobranca.ProcessoAdministrativo.ProcessoMotivoID = (int)EProcessoMotivo.Quitação_de_Anuidade;
                anuidadeCobranca.ProcessoAdministrativo.Descricao = $"{EProcessoMotivo.Quitação_de_Anuidade.Descricao()} {string.Join(" e ", anuidadeCobranca.ProfissionalSistema != null ? anuidadeCobranca.ProfissionalSistema.AnuidadesProfissionalValidas.Where(a => a.QuitouTodasAsParcelas).Select(a => a.Ano) : anuidadeCobranca.EmpresaSistema.AnuidadesEmpresaValidas.Where(a => a.QuitouTodasAsParcelas).Select(a => a.Ano))}";
                anuidadeCobranca.ProcessoAdministrativo = _arquivarDesarquivarProcessoAdministrativoService.Arquivar(anuidadeCobranca.ProcessoAdministrativo, usuarioLogado);
                if (!anuidadeCobranca.ProcessoAdministrativo.EhValido)
                {
                    anuidadeCobranca.EhValido = false;
                    anuidadeCobranca.AdicionarMensagens(anuidadeCobranca.ProcessoAdministrativo.ObterMensagens());
                }

                if (!anuidadeCobranca.EhValido) return;

                anuidadeCobranca.EhValido = _repository.Atualizar(anuidadeCobranca);
                if (anuidadeCobranca.EhValido) transacao.Complete();
            }
        }
        private void AtualizarSituacaoEncaminharParaDivida(UsuarioLogado usuarioLogado, AnuidadeCobranca anuidadeCobranca)
        {
            using (var transacao = new TransactionScope())
            {
                TramitarProcessoAdm(anuidadeCobranca, usuarioLogado);
                if (!anuidadeCobranca.EhValido) return;

                anuidadeCobranca.EhValido = _repository.Atualizar(anuidadeCobranca);
                if (anuidadeCobranca.EhValido) transacao.Complete();
            }
        }
        private void TramitarProcessoAdm(AnuidadeCobranca anuidadeCobranca, UsuarioLogado usuarioLogado)
        {
            if (anuidadeCobranca.ProcessoAdministrativo.AreaAtualID == (int)EArea.ÁREA_DE_DÍVIDA_ATIVA) return;

            var tramitar = new ProcessoAdmTramitar
            {
                AreaDestinoID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA,
                ProcessoAdministrativoID = anuidadeCobranca.ProcessoAdministrativoID
            };

            var processotramite = _tramitarProcessoAdmService.Tramitar(tramitar, usuarioLogado);

            if (processotramite.EhValido) return;

            anuidadeCobranca.AdicionarQuebrasDeRegra(processotramite.ObterMensagens());
        }
        public void AtualizarCobrancasComSituacaoEncaminharParaDividaQueHouvePagamento(Action<int, int> atualizacaoAndamento, Action<string> fimAtualizacaoAndamento, UsuarioLogado usuarioLogado)
        {
            var atualizarAndamentoAnuidadeCobranca = new AtualizarAndamentoAnuidadeCobrancaPoco
            {
                Cobrancas = _repository.ObterTodasCobrancasComSituacaoEncaminharParaDividaAtiva().ToList()
                    .Where(x => x.QuitouAlgumaAnuidadeEmCobranca()).ToList()
            };

            if(atualizarAndamentoAnuidadeCobranca.Cobrancas.Count == 0) return;

            foreach (var anuidadeCobranca in atualizarAndamentoAnuidadeCobranca.Cobrancas)
            {
                anuidadeCobranca.AtualizarAndamento(usuarioLogado.UsuarioID);

                if (!anuidadeCobranca.EhValido || anuidadeCobranca.SituacaoValorID != ESituacaoAnuidadeCobranca.ENCERRADA) continue;

                AtualizarSituacaoEncerrar(usuarioLogado, anuidadeCobranca);
                if (anuidadeCobranca.EhValido)
                    atualizarAndamentoAnuidadeCobranca.AtualizarContadoresNovaSituacao(anuidadeCobranca.SituacaoValorID);

            }

            atualizarAndamentoAnuidadeCobranca.EscreverMensagemRetorno();
            atualizarAndamentoAnuidadeCobranca.EscreverMensagemDoDominio();

            fimAtualizacaoAndamento(atualizarAndamentoAnuidadeCobranca.MensagemRetorno);
        }
    }
}