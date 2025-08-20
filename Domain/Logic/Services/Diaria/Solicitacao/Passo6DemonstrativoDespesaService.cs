namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Diaria;
    using Entities.Administracao;
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao GerarCalculoRoteiro(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            return GerarCalculoRoteiro(solicitacao, usuarioLogado.UsuarioID);
        }

        public DiariaSolicitacao InformarDemonstrativoDespesa(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao = GerarCalculoRoteiro(solicitacao, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            using (var transacao = new TransactionScope())
            {
                solicitacao.Protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.Solicitação_Diária);
                if (!solicitacao.Protocolo.EhValido)
                {
                    solicitacao.EhValido = false;
                    solicitacao.AdicionarMensagens(solicitacao.Protocolo.ObterMensagens());
                    return solicitacao;
                }

                solicitacao.InformarDemonstrativoDespesa(usuarioLogado.UsuarioID);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao = EstadoValidoFinalizar(solicitacao);
                if (!solicitacao.EhValido) return solicitacao;

                solicitacao = GerarNotificacaoAprovador(solicitacao, usuarioLogado);
                if (!solicitacao.EhValido) return solicitacao;

                AtualizarPasso(solicitacao);
                if (solicitacao.EhValido) transacao.Complete();
            }

            return solicitacao;
        }

        private DiariaSolicitacao GerarCalculoRoteiro(DiariaSolicitacao solicitacao, int usuarioID)
        {
            if (!solicitacao.RoteirosAtivos.Any()) return solicitacao;

            var configuracoes = _configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Diária).ToList();

            var roteirosSemRetorno = solicitacao.RoteirosAtivos.Where(r => !r.Retorno).OrderBy(r => r.Numero).ToList();
            var roteiroRetorno = solicitacao.RoteirosAtivos.FirstOrDefault(r => r.Retorno);

            // Caso especial: apenas um roteiro, sem retorno
            if (roteirosSemRetorno.Count == 1 && roteiroRetorno == null)
            {
                var roteiro = roteirosSemRetorno[0];
                // Calcula diárias inteiras para cada dia de afastamento, exceto o dia do retorno (último dia)
                var diasAfastamento = (roteiro.DataHoraFim.Date - roteiro.DataHoraInicio.Date).Days;
                if (diasAfastamento > 0)
                {
                    // Diárias inteiras para cada noite fora, exceto o último dia
                    solicitacao = GerarCalculoDiaria(diasAfastamento, roteiro, solicitacao, roteiro.ObterUFParaCalcularValorDoRoteiro(), usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                    // Meia diária para o último dia (retorno)
                    solicitacao = GerarCalculoMeiaDiaria(roteiro, solicitacao, roteiro.ObterUFParaCalcularValorDoRoteiro(), usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }
                else
                {
                    // Se ida e volta no mesmo dia, só meia diária
                    solicitacao = GerarCalculoMeiaDiaria(roteiro, solicitacao, roteiro.ObterUFParaCalcularValorDoRoteiro(), usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }

                if (roteiro.AuxilioTraslado)
                {
                    solicitacao = GerarCalculoAuxilioTraslado(roteiro, solicitacao, usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }
                else if (roteiro.ComDeslocamentoTerrestre)
                {
                    solicitacao = GerarCalculoIndenizacaoQuilometroRodado(roteiro, solicitacao, configuracoes, usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }

                solicitacao.GerarMemoriaCalculoParaEventoExterno(configuracoes.FirstOrDefault(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_quantidade_de_diária_para_conselheiro_participar_de_evento));
                return solicitacao;
            }

            var roteirosComRetorno = solicitacao.RoteirosAtivos.Where(r => r.Retorno).OrderBy(r => r.Numero).ToList();
            for (int i = 0; i < roteirosComRetorno.Count; i++)
            {
                var roteiro = roteirosComRetorno[i];
                var proximoRoteiro = (i + 1 < roteirosComRetorno.Count) ? roteirosComRetorno[i + 1] : null;

                // Se há pernoite, computa diária inteira
                if (proximoRoteiro != null && proximoRoteiro.DataHoraInicio.Date > roteiro.DataHoraFim.Date)
                {
                    int totalDiasEntrePeriodo = (proximoRoteiro.DataHoraInicio.Date - roteiro.DataHoraFim.Date).Days;
                    solicitacao = GerarCalculoDiaria(totalDiasEntrePeriodo, roteiro, solicitacao, roteiro.ObterUFParaCalcularValorDoRoteiro(), usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }

                if (roteiro.AuxilioTraslado)
                {
                    solicitacao = GerarCalculoAuxilioTraslado(roteiro, solicitacao, usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }
                else if (roteiro.ComDeslocamentoTerrestre)
                {
                    solicitacao = GerarCalculoIndenizacaoQuilometroRodado(roteiro, solicitacao, configuracoes, usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }
            }

            var ultimoRoteiroSemRetorno = roteirosSemRetorno.LastOrDefault();
            if (ultimoRoteiroSemRetorno != null)
            {
                var ufUltimoRoteiro = ultimoRoteiroSemRetorno.ObterUFParaCalcularValorDoRoteiro();
                // Se o retorno for no mesmo dia do último roteiro, só meia diária
                if (roteiroRetorno.DataHoraInicio.Date == ultimoRoteiroSemRetorno.DataHoraFim.Date)
                {
                    solicitacao = GerarCalculoMeiaDiaria(roteiroRetorno, solicitacao, ufUltimoRoteiro, usuarioID);
                    if (!solicitacao.EhValido) return solicitacao;
                }
                else
                {
                    // Se houve pernoite antes do retorno, computa diária inteira para o pernoite (no último roteiro sem retorno)
                    // e meia diária para o retorno (no roteiro de retorno)
                    int totalDiasRetorno = 0;
                    if (roteiroRetorno.DataHoraInicio.Date > ultimoRoteiroSemRetorno.DataHoraFim.Date)
                    {
                        // Computa diária inteira apenas no último roteiro sem retorno
                        solicitacao = GerarCalculoDiaria(1, ultimoRoteiroSemRetorno, solicitacao, ufUltimoRoteiro, usuarioID);
                        if (!solicitacao.EhValido) return solicitacao;

                        // Computa meia diária no roteiro de retorno
                        solicitacao = GerarCalculoMeiaDiaria(roteiroRetorno, solicitacao, ufUltimoRoteiro, usuarioID);
                        if (!solicitacao.EhValido) return solicitacao;
                    }
                }
            }

            if (roteiroRetorno.AuxilioTraslado)
            {
                solicitacao = GerarCalculoAuxilioTraslado(roteiroRetorno, solicitacao, usuarioID);
                if (!solicitacao.EhValido) return solicitacao;
            }
            else if (roteiroRetorno.ComDeslocamentoTerrestre)
            {
                solicitacao = GerarCalculoIndenizacaoQuilometroRodado(roteiroRetorno, solicitacao, configuracoes, usuarioID);
                if (!solicitacao.EhValido) return solicitacao;
            }

            solicitacao.GerarMemoriaCalculoParaEventoExterno(configuracoes.FirstOrDefault(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_quantidade_de_diária_para_conselheiro_participar_de_evento));

            return solicitacao;
        }
        private DiariaSolicitacao GerarCalculoDiaria(int totalDiasEntrePeriodo, DiariaSolicitacaoRoteiro roteiro, DiariaSolicitacao solicitacao, EUF uf, int usuarioID)
        {
            roteiro.GerarCalculoDiaria(totalDiasEntrePeriodo, _especiePagamentoRepository.ObterEspecieAtivaDiaria(solicitacao.TipoBeneficiarioValorID, uf), usuarioID);
            if (roteiro.EhValido) return solicitacao;

            solicitacao.AdicionarQuebrasDeRegra(roteiro.ObterMensagens());
            return solicitacao;
        }
        private DiariaSolicitacao GerarCalculoMeiaDiaria(DiariaSolicitacaoRoteiro roteiro, DiariaSolicitacao solicitacao, EUF uf, int usuarioID)
        {
            roteiro.GerarCalculoMeiaDiaria(_especiePagamentoRepository.ObterEspecieAtivaDiaria(solicitacao.TipoBeneficiarioValorID, uf), usuarioID);
            if (roteiro.EhValido) return solicitacao;

            solicitacao.AdicionarQuebrasDeRegra(roteiro.ObterMensagens());
            return solicitacao;
        }
        private DiariaSolicitacao GerarCalculoAuxilioTraslado(DiariaSolicitacaoRoteiro roteiro, DiariaSolicitacao solicitacao, int usuarioID)
        {
            roteiro.GerarCalculoAuxilioTraslado(_especiePagamentoRepository.ObterEspecieAtivaPorEspecie(EEspeciePagamento.Auxílio_Traslado), usuarioID);
            if (roteiro.EhValido) return solicitacao;

            solicitacao.AdicionarQuebrasDeRegra(roteiro.ObterMensagens());
            return solicitacao;
        }
        private DiariaSolicitacao GerarCalculoIndenizacaoQuilometroRodado(DiariaSolicitacaoRoteiro roteiro, DiariaSolicitacao solicitacao, List<ConfiguracaoModulo> configuracoes, int usuarioID)
        {
            roteiro.GerarCalculoIndenizacaoQuilometroRodado(_especiePagamentoRepository.ObterEspecieAtivaPorEspecie(EEspeciePagamento.Indenização_por_quilometro_rodado), configuracoes, usuarioID);
            if (roteiro.EhValido) return solicitacao;

            solicitacao.AdicionarQuebrasDeRegra(roteiro.ObterMensagens());
            return solicitacao;
        }
        private DiariaSolicitacao EstadoValidoFinalizar(DiariaSolicitacao solicitacao)
        {
            solicitacao = VerificaSeBeneficiarioPossuiSolicitacoesComBloqueiosAtivos(solicitacao);
            if (!solicitacao.EhValido) return solicitacao;

            VerificaSeInformouJustificativaSeNecessario(solicitacao, solicitacao.Justificativa);
            if (!solicitacao.EhValido) return solicitacao;

            var limiteKMDeslocamentoTerrestre = _configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Distância_mínima_de_deslocamento_terrestre)?.Inteiro;
            foreach (var roteiro in solicitacao.RoteirosAtivos)
            {
                roteiro.EstadoValidoCalculoDeslocamentoTerrestre(limiteKMDeslocamentoTerrestre);
                if (roteiro.EhValido) continue;

                solicitacao.AdicionarQuebrasDeRegra(roteiro.ObterMensagens());
            }

            return solicitacao;
        }
        private DiariaSolicitacao GerarNotificacaoAprovador(DiariaSolicitacao solicitacao, UsuarioLogado usuarioLogado)
        {
            var aprovador = solicitacao.AlcadaAprovacao.AprovadoresAtivos.First(a => a.Ordem == solicitacao.OrdemAprovadorAtual);
            var usuarios = _usuarioRepository.ObterUsuariosLotadosNaAreaPorCargo((EArea)aprovador.AreaID, (ECargo)aprovador.CargoID);
            if (!usuarios.Any())
            {
                solicitacao.AdicionarMensagem($"Não existem aprovadores para a área {aprovador.Area} com o cargo {aprovador.Cargo}", ETipoMensagem.AVISO);
                return solicitacao;
            }

            var usuariosNotificacao = new List<Usuario>();
            foreach (var usuario in usuarios)
            {
                if (usuario.PodeReceberNotificacaoSistema(ETipoConfiguracaoNotificacao.Diária))
                    usuariosNotificacao.Add(usuario);
            }
            if (!usuariosNotificacao.Any()) return solicitacao;

            object[] argumentosEmail = { solicitacao.ObterMensagemEnviarEmailNotificacao(), usuarioLogado.Nome, Now.ToString("F") };
            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Email_Solicitação_Diária, argumentosEmail);
            if (!mensagemPadrao.EhValido)
            {
                solicitacao.AdicionarQuebrasDeRegra(mensagemPadrao.ObterMensagens());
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