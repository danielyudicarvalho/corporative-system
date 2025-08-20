namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaSolicitacaoService
    {
        public List<DiariaSolicitacao> Aprovar(List<string> solicitacoesAprovacao, UsuarioLogado usuarioLogado)
        {
            var solicitacaoRetorno = new DiariaSolicitacao();

            solicitacaoRetorno = VerificaSeInformouSolicitacao(solicitacaoRetorno, solicitacoesAprovacao);
            if (!solicitacaoRetorno.EhValido) return new List<DiariaSolicitacao> { solicitacaoRetorno };

            var solicitacoes = new List<DiariaSolicitacao>();
            foreach (var numeroProtocolo in solicitacoesAprovacao)
            {
                var solicitacao = _repository.ObterPorProtocolo(numeroProtocolo);
                if (solicitacao == null)
                {
                    solicitacao = new DiariaSolicitacao();
                    solicitacao.AdicionarQuebraDeRegra($"Não foi possível localizar a solicitação {numeroProtocolo}!");
                    solicitacoes.Add(solicitacao);
                    continue;
                }

                solicitacao.Aprovar(usuarioLogado);
                if (solicitacao.EhValido)
                {
                    solicitacao = AtualizarSolicitacaoAprovacao(solicitacao);
                    if (solicitacao.EhValido)
                    {
                        solicitacao = GerarNotificacaoBeneficiario(solicitacao, usuarioLogado);

                        if (solicitacao.EhValido && solicitacao.SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO)
                            solicitacao = GerarNotificacaoAprovador(solicitacao, usuarioLogado);
                    }
                }

                solicitacoes.Add(solicitacao);
            }

            return solicitacoes;
        }

        public DiariaSolicitacao Rejeitar(DiariaSolicitacaoAprovacao rejeicao, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(rejeicao.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            rejeicao.MotivoRejeicao = rejeicao.DiariaMotivoRejeicaoID.HasValue ? _motivoRepository.ObterPorID(rejeicao.DiariaMotivoRejeicaoID.Value) : null;
            solicitacao.Rejeitar(rejeicao, usuarioLogado);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
            {
                solicitacao.AdicionarMensagemDeSucesso($"A rejeição da solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado} foi realizada com sucesso!");
                solicitacao = GerarNotificacaoBeneficiario(solicitacao, usuarioLogado);
            }
            else
                solicitacao.AdicionarMensagem($"Não foi possível rejeitar a solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado}!", ETipoMensagem.ERRO);

            return solicitacao;
        }

        public DiariaSolicitacao SolicitarCorrecao(DiariaSolicitacaoAprovacao correcao, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(correcao.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.SolicitarCorrecao(correcao, usuarioLogado);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
            {
                solicitacao.AdicionarMensagemDeSucesso($"A solicitação de correção da solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado} foi realizada com sucesso!");
                solicitacao = GerarNotificacaoBeneficiario(solicitacao, usuarioLogado);
            }
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível realizar a solicitação de correção da solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado}!");

            return solicitacao;
        }

        private DiariaSolicitacao VerificaSeInformouSolicitacao(DiariaSolicitacao solicitacaoRetorno, List<string> solicitacoesAprovacao)
        {
            if (solicitacoesAprovacao.Any()) return solicitacaoRetorno;

            solicitacaoRetorno.AdicionarQuebraDeRegra("Obrigatório informar ao menos uma solicitação de diária!");
            return solicitacaoRetorno;
        }
        private DiariaSolicitacao AtualizarSolicitacaoAprovacao(DiariaSolicitacao solicitacao)
        {
            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"A aprovação da solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado} foi realizada com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível realizar a aprovação da solicitação de diária {solicitacao.Protocolo.ProtocoloFormatado}!");

            return solicitacao;
        }
        private DiariaSolicitacao GerarNotificacaoBeneficiario(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            var usuariosNotificacao = new List<Usuario>();
            if (solicitacao.PessoaFisica.PossuiUsuario() && solicitacao.PessoaFisica.Usuarios.First().PodeReceberNotificacaoSistema(ETipoConfiguracaoNotificacao.Diária))
                usuariosNotificacao.Add(solicitacao.PessoaFisica.Usuarios.First());

            if (solicitacao.UsuarioCadastro.PessoaID != solicitacao.PessoaFisicaID && solicitacao.UsuarioCadastro.PodeReceberNotificacaoSistema(ETipoConfiguracaoNotificacao.Diária))
                usuariosNotificacao.Add(solicitacao.UsuarioCadastro);

            if (!usuariosNotificacao.Any()) return solicitacao;

            object[] argumentosEmail = { solicitacao.ObterMensagemEnviarEmailNotificacao(), usuarioLogado.Nome, Now.ToString("F") };
            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Email_Solicitação_Diária, argumentosEmail);
            if (!mensagemPadrao.EhValido)
            {
                solicitacao.EhValido = false;
                solicitacao.AdicionarMensagens(mensagemPadrao.ObterMensagens());
                return solicitacao;
            }

            var notificacao = new Entities.Administracao.Notificacao.Notificacao
            {
                Mensagem = mensagemPadrao.MensagemFormatada,
                Titulo = $"Solicitação de Diária {solicitacao.Protocolo.ProtocoloFormatado}",
                Usuarios = usuariosNotificacao
            };

            _notificacaoService.Inserir(notificacao, usuarioLogado);
            return solicitacao;
        }
    }
}