namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using ConstantTypes.Diaria;
    using Entities.Administracao;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Diaria.Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao InformarComplemento(DiariaSolicitacao solicitacaoTela, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(solicitacaoTela.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao = VerificaSeInformouJustificativaSeNecessario(solicitacao, solicitacaoTela.Justificativa);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.InformarComplemento(solicitacaoTela, usuarioLogado);
            if (!solicitacao.EhValido) return solicitacao;

            AtualizarPasso(solicitacao);
            return solicitacao;
        }

        public DiariaSolicitacao AdicionarAnexoComplemento(int diariaSolicitacaoID, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                anexo.NomeTabela = typeof(DiariaSolicitacao).FullName;
                anexo.ChavePrimariaTabela = solicitacao.DiariaSolicitacaoID;
                _anexoService.Inserir(anexo, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!anexo.EhValido)
                {
                    solicitacao.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                    return solicitacao;
                }

                solicitacao.AdicionarAnexoComplemento(anexo, usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao.EhValido = _repository.Atualizar(solicitacao);
                if (solicitacao.EhValido) transacao.Complete();
            }

            if (solicitacao.EhValido)
                solicitacao.AdicionarMensagemDeSucesso($"Anexo {anexo.NomeArquivo} adicionado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível adicionar o anexo {anexo.NomeArquivo}!");

            return solicitacao;
        }

        public DiariaSolicitacao MarcarAnexoParaSerCancelado(int diariaSolicitacaoID, Guid arquivoID, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.MarcarAnexoParaSerCancelado(arquivoID, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso("Anexo cancelado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra("Não foi possível cancelar o anexo!");

            return solicitacao;
        }

        public bool DeveInformarJustificativaComplemento(int diariaSolicitacaoID)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return false;

            var dataDeInicioDaPermanencia = solicitacao.ObterPrimeiraDataDeInicioDaPermanencia()?.Date;

            var configuracoes = _configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Diária).ToList();
            if (configuracoes.Any(c => c.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação || c.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo))
            {
                var configuracaoLimitePrevisaoVoo = configuracoes.FirstOrDefault(c => c.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo);
                if (configuracaoLimitePrevisaoVoo != null && solicitacao.RoteirosAtivos.Any(r => r.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo }) && r.DataPrevisaoVoo < Now.AddDays(configuracaoLimitePrevisaoVoo.Inteiro ?? 0))) return true;

                var configuracaoLimitePermanenciaSolicitacao = configuracoes.FirstOrDefault(c => c.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação);
                if (configuracaoLimitePermanenciaSolicitacao != null && dataDeInicioDaPermanencia.HasValue && dataDeInicioDaPermanencia < solicitacao.DataCadastro.Date.AddDays(configuracaoLimitePermanenciaSolicitacao.Inteiro ?? 0)) return true;
            }
           
            return dataDeInicioDaPermanencia.HasValue && _feriadoRepository.EhFeriado(dataDeInicioDaPermanencia.Value);
        }

        private DiariaSolicitacao VerificaSeInformouJustificativaSeNecessario(DiariaSolicitacao solicitacao, string justificativa)
        {
            var configuracoes = _configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Diária).ToList();

            solicitacao = VerificaSeInformouJustificativaPorTransporteAereo(solicitacao, justificativa, configuracoes);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao = VerificaSeInformouJustificativaPorLimiteDiasSolicitacao(solicitacao, justificativa, configuracoes);
            if (!solicitacao.EhValido) return solicitacao;

            if (!DeveInformarJustificativaComplemento(solicitacao.DiariaSolicitacaoID) || !string.IsNullOrWhiteSpace(justificativa)) return solicitacao;

            solicitacao.AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
            return solicitacao;
        }
        private DiariaSolicitacao VerificaSeInformouJustificativaPorTransporteAereo(DiariaSolicitacao solicitacao, string justificativa, List<ConfiguracaoModulo> configuracoes)
        {
            if (solicitacao.RoteirosAtivos.All(r => !r.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo }))) return solicitacao;

            var configuracaoLimitePrevisaoVoo = configuracoes.FirstOrDefault(c => c.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo);
            if (configuracaoLimitePrevisaoVoo == null)
            {
                solicitacao.AdicionarQuebraDeRegra($"Configuração {ETipoConfiguracaoModulo.Limite_data_previsão_voo.Descricao()} não cadastrada!");
                return solicitacao;
            }

            var dataPrevisaoVooEhInferiorDaDataAtual = solicitacao.RoteirosAtivos.Any(r => r.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo }) && r.DataPrevisaoVoo < Now.AddDays(configuracaoLimitePrevisaoVoo.Inteiro ?? 0));
            if (!string.IsNullOrWhiteSpace(justificativa) || !dataPrevisaoVooEhInferiorDaDataAtual) return solicitacao;

            solicitacao.AdicionarQuebraDeRegra($"Obrigatório informar a justificativa quando a data da previsão do voo seja inferior a {configuracaoLimitePrevisaoVoo.Inteiro} dias da data atual!");
            return solicitacao;
        }
        private DiariaSolicitacao VerificaSeInformouJustificativaPorLimiteDiasSolicitacao(DiariaSolicitacao solicitacao, string justificativa, List<ConfiguracaoModulo> configuracoes)
        {
            var primeiraDataDeInicioDaPermanencia = solicitacao.ObterPrimeiraDataDeInicioDaPermanencia();
            if (!primeiraDataDeInicioDaPermanencia.HasValue) return solicitacao;

            var configuracaoLimitePermanenciaSolicitacao = configuracoes.FirstOrDefault(c => c.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação);
            if (configuracaoLimitePermanenciaSolicitacao == null)
            {
                solicitacao.AdicionarQuebraDeRegra($"Configuração {ETipoConfiguracaoModulo.Limite_início_permanência_solicitação.Descricao()} não cadastrada!");
                return solicitacao;
            }

            var dataDeInicioEhInferiorDaDataDeSolicitacao = primeiraDataDeInicioDaPermanencia.Value.Date < Today.AddDays(configuracaoLimitePermanenciaSolicitacao.Inteiro ?? 0);
            if (!string.IsNullOrWhiteSpace(justificativa) || !dataDeInicioEhInferiorDaDataDeSolicitacao) return solicitacao;

            solicitacao.AdicionarQuebraDeRegra($"Obrigatório informar a justificativa quando a data de início da permanência seja inferior a data da solicitação em {configuracaoLimitePermanenciaSolicitacao.Inteiro} dias!");
            return solicitacao;
        }
    }
}