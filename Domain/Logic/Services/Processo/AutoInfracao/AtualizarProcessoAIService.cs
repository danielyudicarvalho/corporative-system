namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Poco.Processo.Administrativo;
    using Entities.Poco.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AtualizarProcessoAIService : BaseService<ProcessoAutoInfracao>, IAtualizarProcessoAIService
    {
        private new readonly IProcessoAutoInfracaoRepository _repository;
        private readonly ITramitarProcessoAdministrativoService _tramitarProcessoAdministrativoService;
        private readonly IReceberProcessoAdministrativoService _receberProcessoAdministrativoService;

        public AtualizarProcessoAIService(IProcessoAutoInfracaoRepository repository, ITramitarProcessoAdministrativoService tramitarProcessoAdministrativoService,
            IReceberProcessoAdministrativoService receberProcessoAdministrativoService) : base(repository)
        {
            _repository = repository;
            _tramitarProcessoAdministrativoService = tramitarProcessoAdministrativoService;
            _receberProcessoAdministrativoService = receberProcessoAdministrativoService;
        }

        public AtualizarProcessoAIPoco AtualizarProcessos(Action<int, int> atualizacaoProcesso, Action<string> fimAtualizacaoProcesso, UsuarioLogado usuarioLogado)
        {
            var processosQueEstaoAguardandoAssinaturaEForamAssinados = _repository.ObterProcessosQueEstaoAguardandoAssinaturaEForamAssinados().ToList();
            var processosComParcelasEmAbertoQueForamPagas = _repository.ObterProcessosComParcelasEmAbertoQueForamPagas().ToList();
            var processosComConfissaoDividaQueForamAssinadas = _repository.ObterProcessosComConfissaoDividaQueForamAssinadas().ToList();
            var processosComSituacaoEmPagamentoQueForamQuitados = _repository.ObterProcessosComSituacaoEmPagamentoQueForamQuitados().ToList();
            var processosQuitadosSemConfissao = _repository.ObterProcessosQueForamQuitadosSemConfissaoDeDividaENaoEstejamComSituacaoMultaQuitada().ToList();
            var processosCujaAsParcelasDaConfissaoEstaoComBoletosSubstituidos = _repository.ObterProcessosCujaAsParcelasDaConfissaoEstaoComBoletosSubstituidos().ToList();
            var processosCujaAsParcelasDaConfissaoNaoEstaoComBoletoPreenchidosMasJaForamGerados = _repository.ObterProcessosCujaAsParcelasDaConfissaoNaoEstaoComBoletoPreenchidosMasJaForamGerados().ToList();
            var processosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados = _repository.ObterProcessosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados().ToList();

            var atualizarProcessoAI = new AtualizarProcessoAIPoco
            {
                QtdTotalProcessos = processosQueEstaoAguardandoAssinaturaEForamAssinados.Count
                    + processosComParcelasEmAbertoQueForamPagas.Count
                    + processosComConfissaoDividaQueForamAssinadas.Count
                    + processosComSituacaoEmPagamentoQueForamQuitados.Count
                    + processosCujaAsParcelasDaConfissaoEstaoComBoletosSubstituidos.Count
                    + processosCujaAsParcelasDaConfissaoNaoEstaoComBoletoPreenchidosMasJaForamGerados.Count
                    + processosQuitadosSemConfissao.Count
                    + processosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados.Count
            };

            AtualizarProcessoAssinado(atualizacaoProcesso, atualizarProcessoAI, processosQueEstaoAguardandoAssinaturaEForamAssinados, usuarioLogado);

            // A consulta deve ser executada apos a execução dos processos que foram assinados;
            var processosCujoOficioFoiAssinado = _repository.ObterProcessosCujoOficioDoJulgamentoFoiAssinadoENaoPossuiVinculoDePostagem().ToList();
            atualizarProcessoAI.QtdTotalProcessos += processosCujoOficioFoiAssinado.Count;

            AtualizarPagamento(atualizacaoProcesso, atualizarProcessoAI, processosComParcelasEmAbertoQueForamPagas, usuarioLogado);
            AtualizarConfissaoDividaAssinada(atualizacaoProcesso, atualizarProcessoAI, processosComConfissaoDividaQueForamAssinadas, usuarioLogado);
            AtualizarProcessoRegularizados(atualizacaoProcesso, atualizarProcessoAI, processosComSituacaoEmPagamentoQueForamQuitados, usuarioLogado);
            AtualizarProcessoRegularizados(atualizacaoProcesso, atualizarProcessoAI, processosQuitadosSemConfissao, usuarioLogado);
            AtualizarParcelasSemBoleto(atualizacaoProcesso, atualizarProcessoAI, processosCujaAsParcelasDaConfissaoNaoEstaoComBoletoPreenchidosMasJaForamGerados, usuarioLogado);
            AtualizarParcelaComBoletoSubstituido(atualizacaoProcesso, atualizarProcessoAI, processosCujaAsParcelasDaConfissaoEstaoComBoletosSubstituidos, usuarioLogado);
            AtualizarProcessosParaCriarVinculoDePostagemDoOficioAssinado(atualizacaoProcesso, atualizarProcessoAI, processosCujoOficioFoiAssinado, usuarioLogado);
            AtualizarProcessosComInstrucaoTecnicaAssinada(atualizacaoProcesso, atualizarProcessoAI, processosQueEstaoAguardandoAssinaturaDaInstrucaoTecnicaEForamAssinados, usuarioLogado);

            fimAtualizacaoProcesso(string.Join("<br>", atualizarProcessoAI.Mensagens));
            return atualizarProcessoAI;
        }

        private void AtualizarProcessoAssinado(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo que estava aguardando assinatura e foi assinado!");
                return;
            }

            const ESituacaoProcessoAutoInfracao novaSituacao = ESituacaoProcessoAutoInfracao.JULGADO;
            foreach (var processoAssinado in processos)
            {
                atualizarProcessoAI.QtdProcessados++;
                processoAssinado.VerificaSePodeAlterarSituacaoParaJulgado();

                if (!processoAssinado.EhValido)
                {
                    atualizarProcessoAI.Mensagens.Add(processoAssinado.ObterMensagensPorExtenso());
                    atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
                    continue;
                }

                processoAssinado.AtribuirSituacaoAdicionandoHistorico(novaSituacao, EAcaoProcessoAutoInfracao.Julgado, usuarioLogado.UsuarioID);
                if (processoAssinado.EhValido) processoAssinado.EhValido = _repository.Atualizar(processoAssinado);

                if (!processoAssinado.EhValido)
                {
                    atualizarProcessoAI.Mensagens.Add($"Não foi possível atualizar a situação do processo nº {processoAssinado.ProcessoAdministrativo?.NumeroProtocoloFormatado} que estava aguardando assinatura e foi assinado!");
                    atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
                    continue;
                }

                atualizarProcessoAI.TotalProcessosAtualizados++;
                if (processoAssinado.ProcessoAdministrativo.AreaAtualID == (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA) continue;

                TramitarParaAssessoriaTecnica(atualizarProcessoAI, usuarioLogado, processoAssinado);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) que estavam aguardando assinatura e foram assinados de um total de {atualizarProcessoAI.TotalProcessos} tiveram sua situação alterada para ({novaSituacao.Descricao()})!");
        }
        private void AtualizarPagamento(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo com pagamento!");
                return;
            }

            foreach (var processoPagamento in processos)
            {
                processoPagamento.InformarQuitacaoParcelaConfissaoDividaAutomatica(usuarioLogado.UsuarioID);
                atualizarProcessoAI.Mensagens.Add(processoPagamento.ObterMensagensPorExtenso());

                if (!_repository.Atualizar(processoPagamento))
                    atualizarProcessoAI.Mensagens.Add($"Não foi possível realizar a baixa das parcelas do processo nº {processoPagamento.ProcessoAdministrativo.NumeroProtocoloFormatado}!");
                else
                    atualizarProcessoAI.TotalProcessosAtualizados++;

                atualizarProcessoAI.QtdProcessados++;
                atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) de um total de {atualizarProcessoAI.TotalProcessos} tiveram seus pagamentos atualizados!");
        }
        private void AtualizarConfissaoDividaAssinada(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo com confissão de dívida assinada!");
                return;
            }

            const ESituacaoProcessoAutoInfracao novaSituacao = ESituacaoProcessoAutoInfracao.EM_PAGAMENTO;
            foreach (var processoAssinado in processos)
            {
                processoAssinado.AtribuirSituacaoAdicionandoHistorico(novaSituacao, EAcaoProcessoAutoInfracao.Nova_Confissão_de_Dívida, usuarioLogado.UsuarioID);
                if (_repository.Atualizar(processoAssinado))
                    atualizarProcessoAI.TotalProcessosAtualizados++;
                else
                    atualizarProcessoAI.Mensagens.Add($"Não foi possível atualizar a situação do processo nº {processoAssinado.ProcessoAdministrativo.NumeroProtocoloFormatado} para ({novaSituacao.Descricao()})!");

                atualizarProcessoAI.QtdProcessados++;
                atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) de um total de {atualizarProcessoAI.TotalProcessos} tiveram sua situação alterada para ({novaSituacao.Descricao()})!");
        }
        private void AtualizarProcessoRegularizados(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo com situação em pagamento que foi quitado!");
                return;
            }

            const ESituacaoProcessoAutoInfracao novaSituacao = ESituacaoProcessoAutoInfracao.MULTA_QUITADA;
            foreach (var processoQuitado in processos)
            {
                atualizarProcessoAI.QtdProcessados++;
                processoQuitado.AtualizarProcessoRegularizado(usuarioLogado.UsuarioID);
                if (!processoQuitado.EhValido)
                {
                    atualizarProcessoAI.Mensagens.Add(processoQuitado.ObterMensagensPorExtenso());
                    atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
                    continue;
                }
                if (_repository.Atualizar(processoQuitado))
                {
                    atualizarProcessoAI.TotalProcessosAtualizados++;
                    atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
                    continue;
                }

                atualizarProcessoAI.Mensagens.Add($"Não foi possível atualizar a situação do processo nº {processoQuitado.ProcessoAdministrativo.NumeroProtocoloFormatado} para ({novaSituacao.Descricao()})!");
                atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) de um total de {atualizarProcessoAI.TotalProcessos} tiveram sua situação alterada para ({novaSituacao.Descricao()}) devido à sua quitação!");
        }
        private void AtualizarParcelaComBoletoSubstituido(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo com parcela com boleto substituído!");
                return;
            }

            foreach (var processoBoletos in processos)
            {
                processoBoletos.AtualizarParcelasComBoletoSubstituido(usuarioLogado.UsuarioID);
                if (_repository.Atualizar(processoBoletos))
                    atualizarProcessoAI.TotalProcessosAtualizados++;
                else
                    atualizarProcessoAI.Mensagens.Add($"Não foi possível atualizar a parcela com boleto substituído do processo nº {processoBoletos.ProcessoAdministrativo.NumeroProtocoloFormatado}!");

                atualizarProcessoAI.QtdProcessados++;
                atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) de um total de {atualizarProcessoAI.TotalProcessos} foram atualizados com parcela com boleto substituído!");
        }
        private void AtualizarParcelasSemBoleto(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo com parcela sem boleto!");
                return;
            }

            foreach (var processoBoletos in processos)
            {
                processoBoletos.AtualizarParcelasSemBoletoVinculadoQueJaForamGerados(usuarioLogado.UsuarioID);
                if (_repository.Atualizar(processoBoletos))
                    atualizarProcessoAI.TotalProcessosAtualizados++;
                else
                    atualizarProcessoAI.Mensagens.Add($"Não foi possível atualizar a parcela com boleto gerado do processo nº {processoBoletos.ProcessoAdministrativo.NumeroProtocoloFormatado}!");

                atualizarProcessoAI.QtdProcessados++;
                atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) de um total de {atualizarProcessoAI.TotalProcessos} foram atualizados com parcela com boleto gerado!");
        }
        private void AtualizarProcessosParaCriarVinculoDePostagemDoOficioAssinado(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo com ofício assinado para criar vínculo de postagem!");
                return;
            }

            foreach (var processo in processos)
            {
                if (processo.ProcessoAdministrativo.AreaAtualID != (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA)
                    TramitarParaAssessoriaTecnica(atualizarProcessoAI, usuarioLogado, processo);

                processo.CriarVinculoDePostagemParaOUltimoJulgamento(usuarioLogado.UsuarioID);
                if (processo.EhValido && _repository.Atualizar(processo))
                    atualizarProcessoAI.TotalProcessosAtualizados++;
                else
                    atualizarProcessoAI.Mensagens.Add($"Não foi possível criar vínculo de postagem do processo nº {processo.ProcessoAdministrativo.NumeroProtocoloFormatado}!");

                atualizarProcessoAI.QtdProcessados++;
                atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) de um total de {atualizarProcessoAI.TotalProcessos} foram criados vínculos de postagem!");
        }
        private void TramitarParaAssessoriaTecnica(AtualizarProcessoAIPoco atualizarProcessoAI, UsuarioLogado usuarioLogado, ProcessoAutoInfracao processoAssinado)
        {
            var tramitar = new ProcessoAdmTramitar
            {
                AreaDestinoID = (int)EArea.DEPARTAMENTO__ASSESSORIA_TÉCNICA,
                ProcessoAdministrativoID = processoAssinado.ProcessoAdministrativoID
            };

            var processoTramite = _tramitarProcessoAdministrativoService.Tramitar(tramitar, usuarioLogado);
            if (processoTramite.EhValido)
            {
                var processoRecebido = _receberProcessoAdministrativoService.Receber(processoAssinado.ProcessoAdministrativoID, usuarioLogado);
                if (processoRecebido.EhValido) return;

                atualizarProcessoAI.Mensagens.Add($"Não foi possível receber o processo nº {processoAssinado.ProcessoAdministrativo?.NumeroProtocoloFormatado} que estava aguardando assinatura e foi assinado na área {((EArea)tramitar.AreaDestinoID).Descricao()}!");
            }
            else
                atualizarProcessoAI.Mensagens.Add($"Não foi possível tramitar o processo nº {processoAssinado.ProcessoAdministrativo?.NumeroProtocoloFormatado} que estava aguardando assinatura e foi assinado para o {((EArea)tramitar.AreaDestinoID).Descricao()}!");
        }

        private void AtualizarProcessosComInstrucaoTecnicaAssinada(Action<int, int> atualizacaoProcesso, AtualizarProcessoAIPoco atualizarProcessoAI, List<ProcessoAutoInfracao> processos, UsuarioLogado usuarioLogado)
        {
            atualizarProcessoAI.AtribuirTotalProcessosLimpandoTotalAtualizados(processos.Count);
            if (!processos.Any())
            {
                atualizarProcessoAI.Mensagens.Add("Não foi encontrado processo com instrução técnica assinada!");
                return;
            }

            foreach (var processoAssinado in processos)
            {
                processoAssinado.AlterarSituacaoDoProcessoAposAssinaturaDaInstrucaoTecnica(usuarioLogado.UsuarioID);
                if (processoAssinado.EhValido && _repository.Atualizar(processoAssinado))
                    atualizarProcessoAI.TotalProcessosAtualizados++;
                else
                    atualizarProcessoAI.Mensagens.Add($"Não foi possível atualizar a situação do processo nº {processoAssinado.ProcessoAdministrativo.NumeroProtocoloFormatado} para ({ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO.Descricao()})!");

                atualizarProcessoAI.QtdProcessados++;
                atualizacaoProcesso(atualizarProcessoAI.QtdTotalProcessos, atualizarProcessoAI.QtdProcessados);
            }

            atualizarProcessoAI.Mensagens.Add($"{atualizarProcessoAI.TotalProcessosAtualizados} processo(s) de um total de {atualizarProcessoAI.TotalProcessos} tiveram sua situação alterada para ({ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO.Descricao()})!");
        }
    }
}