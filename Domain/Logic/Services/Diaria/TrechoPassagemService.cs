using Domain.Logic.ConstantTypes.Diaria;
using Domain.Logic.Entities.Diaria.Cotacao;
using Domain.Logic.Entities.Diaria.Solicitacao;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Logic.Services.Diaria
{
    /// <summary>
    /// Service para gerenciar lógicas relacionadas a trechos específicos de passagens aéreas
    /// </summary>
    public class TrechoPassagemService
    {
        /// <summary>
        /// Valida se a configuração de trecho é compatível com o roteiro
        /// </summary>
        /// <param name="roteiro">Roteiro a ser validado</param>
        /// <returns>Lista de mensagens de erro, se houver</returns>
        public List<string> ValidarConfiguracaoTrecho(DiariaSolicitacaoRoteiro roteiro)
        {
            var erros = new List<string>();

            if (roteiro == null)
            {
                erros.Add("Roteiro não pode ser nulo");
                return erros;
            }

            // Validar apenas para transporte aéreo
            if (roteiro.MeioTransporteValorID != EMeioTransporte.Aéreo)
            {
                return erros; // Sem validações específicas para outros meios de transporte
            }

            // Validar tipo de trecho
            switch (roteiro.TipoTrechoPassagemValorID)
            {
                case ETipoTrechoPassagem.Apenas_Ida:
                    if (roteiro.Retorno)
                    {
                        erros.Add($"Roteiro {roteiro.Numero} configurado como 'Apenas Ida' não pode ser marcado como retorno");
                    }
                    break;

                case ETipoTrechoPassagem.Apenas_Volta:
                    if (!roteiro.Retorno)
                    {
                        erros.Add($"Roteiro {roteiro.Numero} configurado como 'Apenas Volta' deve ser marcado como retorno");
                    }
                    break;

                case ETipoTrechoPassagem.Ida_e_Volta:
                    // Comportamento padrão - sem validações específicas
                    break;

                default:
                    erros.Add($"Tipo de trecho de passagem inválido para o roteiro {roteiro.Numero}");
                    break;
            }

            return erros;
        }

        /// <summary>
        /// Verifica se uma solicitação possui roteiros que requerem cotação específica
        /// </summary>
        /// <param name="solicitacao">Solicitação a ser verificada</param>
        /// <returns>True se possui roteiros com trecho específico</returns>
        public bool PossuiRoteirosComTrechoEspecifico(DiariaSolicitacao solicitacao)
        {
            if (solicitacao?.Roteiros == null)
                return false;

            return solicitacao.Roteiros.Any(r => 
                r.MeioTransporteValorID == EMeioTransporte.Aéreo &&
                r.TipoTrechoPassagemValorID != ETipoTrechoPassagem.Ida_e_Volta &&
                r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.ATIVO);
        }

        /// <summary>
        /// Obtém os roteiros que requerem cotação específica
        /// </summary>
        /// <param name="solicitacao">Solicitação</param>
        /// <returns>Lista de roteiros com trecho específico</returns>
        public List<DiariaSolicitacaoRoteiro> ObterRoteirosComTrechoEspecifico(DiariaSolicitacao solicitacao)
        {
            if (solicitacao?.Roteiros == null)
                return new List<DiariaSolicitacaoRoteiro>();

            return solicitacao.Roteiros
                .Where(r => 
                    r.MeioTransporteValorID == EMeioTransporte.Aéreo &&
                    r.TipoTrechoPassagemValorID != ETipoTrechoPassagem.Ida_e_Volta &&
                    r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .OrderBy(r => r.Numero)
                .ToList();
        }

        /// <summary>
        /// Calcula o valor estimado de economia com trechos específicos
        /// </summary>
        /// <param name="roteiros">Lista de roteiros</param>
        /// <param name="valorMedioPassagemCompleta">Valor médio de uma passagem ida e volta</param>
        /// <returns>Valor estimado de economia</returns>
        public decimal CalcularEconomiaEstimada(List<DiariaSolicitacaoRoteiro> roteiros, decimal valorMedioPassagemCompleta)
        {
            if (roteiros == null || !roteiros.Any())
                return 0;

            decimal economia = 0;

            foreach (var roteiro in roteiros.Where(r => r.MeioTransporteValorID == EMeioTransporte.Aéreo))
            {
                switch (roteiro.TipoTrechoPassagemValorID)
                {
                    case ETipoTrechoPassagem.Apenas_Ida:
                    case ETipoTrechoPassagem.Apenas_Volta:
                        // Economia de aproximadamente 50% do valor da passagem completa
                        economia += valorMedioPassagemCompleta * 0.5m;
                        break;
                }
            }

            return economia;
        }

        /// <summary>
        /// Gera relatório de trechos específicos para uma solicitação
        /// </summary>
        /// <param name="solicitacao">Solicitação</param>
        /// <returns>Relatório formatado</returns>
        public string GerarRelatorioTrechosEspecificos(DiariaSolicitacao solicitacao)
        {
            var roteirosEspecificos = ObterRoteirosComTrechoEspecifico(solicitacao);
            
            if (!roteirosEspecificos.Any())
                return "Nenhum roteiro com trecho específico encontrado.";

            var relatorio = "RELATÓRIO DE TRECHOS ESPECÍFICOS\n";
            relatorio += new string('=', 50) + "\n\n";

            foreach (var roteiro in roteirosEspecificos)
            {
                relatorio += $"Roteiro {roteiro.Numero}:\n";
                relatorio += $"  Origem: {roteiro.MunicipioOrigem?.Descricao}\n";
                relatorio += $"  Destino: {roteiro.MunicipioDestino?.Descricao}\n";
                relatorio += $"  Tipo de Trecho: {roteiro.ObterDescricaoTipoTrecho()}\n";
                relatorio += $"  Data Prevista: {roteiro.DataPrevisaoVoo?.ToString("dd/MM/yyyy HH:mm")}\n";
                relatorio += $"  Período: {roteiro.DataHoraInicio:dd/MM/yyyy HH:mm} até {roteiro.DataHoraFim:dd/MM/yyyy HH:mm}\n";
                relatorio += "\n";
            }

            return relatorio;
        }

        /// <summary>
        /// Verifica se é necessário solicitar justificativa adicional para trecho específico
        /// </summary>
        /// <param name="roteiro">Roteiro</param>
        /// <returns>True se requer justificativa adicional</returns>
        public bool RequerJustificativaAdicional(DiariaSolicitacaoRoteiro roteiro)
        {
            if (roteiro?.MeioTransporteValorID != EMeioTransporte.Aéreo)
                return false;

            // Requer justificativa para trechos específicos
            return roteiro.TipoTrechoPassagemValorID == ETipoTrechoPassagem.Apenas_Ida ||
                   roteiro.TipoTrechoPassagemValorID == ETipoTrechoPassagem.Apenas_Volta;
        }

        /// <summary>
        /// Obtém sugestões de texto para justificativa baseado no tipo de trecho
        /// </summary>
        /// <param name="tipoTrecho">Tipo de trecho</param>
        /// <returns>Lista de sugestões</returns>
        public List<string> ObterSugestõesJustificativa(ETipoTrechoPassagem tipoTrecho)
        {
            return tipoTrecho switch
            {
                ETipoTrechoPassagem.Apenas_Ida => new List<string>
                {
                    "Beneficiário possui passagem de volta custeada por terceiros",
                    "Beneficiário permanecerá no destino por período prolongado",
                    "Beneficiário utilizará meio de transporte alternativo para retorno"
                },
                ETipoTrechoPassagem.Apenas_Volta => new List<string>
                {
                    "Beneficiário possui passagem de ida custeada por terceiros",
                    "Beneficiário já se encontra no destino",
                    "Beneficiário utilizou meio de transporte alternativo para ida"
                },
                _ => new List<string>()
            };
        }
    }
}