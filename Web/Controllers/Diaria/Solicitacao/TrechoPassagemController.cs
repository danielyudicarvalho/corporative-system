using Domain.Logic.ConstantTypes.Diaria;
using Domain.Logic.Entities.Diaria.Solicitacao;
using Domain.Logic.Services.Diaria;
using System;
using System.Linq;
using System.Web.Mvc;
using Web.Architecture;
using Web.Models.Diaria.Solicitacao;

namespace Web.Controllers.Diaria.Solicitacao
{
    /// <summary>
    /// Controller para gerenciar trechos específicos de passagens aéreas
    /// </summary>
    [RequerAutenticacao]
    public class TrechoPassagemController : BaseController
    {
        private readonly TrechoPassagemService _trechoPassagemService;

        public TrechoPassagemController()
        {
            _trechoPassagemService = new TrechoPassagemService();
        }

        /// <summary>
        /// Retorna partial view para seleção de tipo de trecho
        /// </summary>
        /// <param name="roteiroId">ID do roteiro</param>
        /// <returns>Partial view</returns>
        [HttpGet]
        public ActionResult SelecionarTipoTrecho(int roteiroId)
        {
            try
            {
                // Aqui você buscaria o roteiro do banco de dados
                // Por enquanto, criando um modelo básico para demonstração
                var viewModel = new DiariaSolicitacaoRoteiroTrechoViewModel
                {
                    DiariaSolicitacaoRoteiroID = roteiroId,
                    TipoTrechoPassagemValorID = ETipoTrechoPassagem.Ida_e_Volta // Valor padrão
                };

                return PartialView("_SelecionarTipoTrechoPassagem", viewModel);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Valida a configuração de trecho de passagem
        /// </summary>
        /// <param name="model">Dados do trecho</param>
        /// <returns>Resultado da validação</returns>
        [HttpPost]
        public ActionResult ValidarTrecho(DiariaSolicitacaoRoteiroTrechoViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var erros = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();

                    return Json(new { success = false, errors = erros });
                }

                // Criar entidade temporária para validação
                var roteiro = new DiariaSolicitacaoRoteiro
                {
                    DiariaSolicitacaoRoteiroID = model.DiariaSolicitacaoRoteiroID,
                    Numero = model.Numero,
                    MeioTransporteValorID = model.MeioTransporteValorID,
                    TipoTrechoPassagemValorID = model.TipoTrechoPassagemValorID,
                    Retorno = model.Retorno,
                    DataPrevisaoVoo = model.DataPrevisaoVoo
                };

                var errosValidacao = _trechoPassagemService.ValidarConfiguracaoTrecho(roteiro);

                if (errosValidacao.Any())
                {
                    return Json(new { success = false, errors = errosValidacao });
                }

                return Json(new { 
                    success = true, 
                    message = "Configuração de trecho válida",
                    requerCotacaoEspecifica = model.RequerCotacaoEspecifica,
                    descricaoTrecho = model.DescricaoTipoTrecho
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Obtém sugestões de justificativa para o tipo de trecho
        /// </summary>
        /// <param name="tipoTrecho">Tipo de trecho</param>
        /// <returns>Lista de sugestões</returns>
        [HttpGet]
        public ActionResult ObterSugestoesJustificativa(ETipoTrechoPassagem tipoTrecho)
        {
            try
            {
                var sugestoes = _trechoPassagemService.ObterSugestõesJustificativa(tipoTrecho);
                return Json(new { success = true, sugestoes }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Gera relatório de trechos específicos para uma solicitação
        /// </summary>
        /// <param name="solicitacaoId">ID da solicitação</param>
        /// <returns>Relatório em formato texto</returns>
        [HttpGet]
        public ActionResult GerarRelatorioTrechos(int solicitacaoId)
        {
            try
            {
                // Aqui você buscaria a solicitação do banco de dados
                // Por enquanto, retornando um exemplo
                var relatorio = "Relatório de trechos específicos gerado com sucesso.";
                
                return Json(new { success = true, relatorio }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Calcula economia estimada com trechos específicos
        /// </summary>
        /// <param name="solicitacaoId">ID da solicitação</param>
        /// <param name="valorMedioPassagem">Valor médio de passagem completa</param>
        /// <returns>Valor da economia estimada</returns>
        [HttpGet]
        public ActionResult CalcularEconomia(int solicitacaoId, decimal valorMedioPassagem = 1000)
        {
            try
            {
                // Aqui você buscaria a solicitação e calcularia a economia real
                // Por enquanto, retornando um cálculo exemplo
                decimal economia = valorMedioPassagem * 0.5m; // 50% de economia estimada
                
                return Json(new { 
                    success = true, 
                    economia = economia.ToString("C"),
                    economiaValor = economia
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// Verifica se uma solicitação possui roteiros com trecho específico
        /// </summary>
        /// <param name="solicitacaoId">ID da solicitação</param>
        /// <returns>Resultado da verificação</returns>
        [HttpGet]
        public ActionResult VerificarTrechosEspecificos(int solicitacaoId)
        {
            try
            {
                // Aqui você buscaria a solicitação do banco de dados
                // Por enquanto, retornando um exemplo
                bool possuiTrechosEspecificos = true; // Exemplo
                
                return Json(new { 
                    success = true, 
                    possuiTrechosEspecificos,
                    message = possuiTrechosEspecificos ? 
                        "Esta solicitação possui roteiros com trechos específicos." :
                        "Esta solicitação não possui roteiros com trechos específicos."
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}