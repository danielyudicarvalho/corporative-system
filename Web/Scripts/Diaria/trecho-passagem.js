/**
 * Script para gerenciar funcionalidades de trechos específicos de passagens aéreas
 */

var TrechoPassagem = (function () {
    'use strict';

    // Configurações
    var config = {
        urls: {
            validarTrecho: '/Diaria/TrechoPassagem/ValidarTrecho',
            obterSugestoes: '/Diaria/TrechoPassagem/ObterSugestoesJustificativa',
            calcularEconomia: '/Diaria/TrechoPassagem/CalcularEconomia',
            gerarRelatorio: '/Diaria/TrechoPassagem/GerarRelatorioTrechos'
        },
        selectors: {
            tipoTrechoRadio: '.tipo-trecho-radio',
            alertTipoTrecho: '#alertTipoTrecho',
            textoAlertaTipoTrecho: '#textoAlertaTipoTrecho',
            campoRetorno: '#Retorno',
            campoJustificativa: '#Justificativa',
            btnSugestoes: '#btnSugestoesJustificativa',
            modalSugestoes: '#modalSugestoesJustificativa',
            listaSugestoes: '#listaSugestoesJustificativa'
        }
    };

    // Tipos de trecho
    var TipoTrecho = {
        IDA_E_VOLTA: 'Ida_e_Volta',
        APENAS_IDA: 'Apenas_Ida',
        APENAS_VOLTA: 'Apenas_Volta'
    };

    /**
     * Inicializa o módulo
     */
    function init() {
        bindEvents();
        atualizarAlertaTipoTrecho();
        configurarValidacoes();
    }

    /**
     * Vincula eventos aos elementos
     */
    function bindEvents() {
        // Evento para mudança no tipo de trecho
        $(document).on('change', config.selectors.tipoTrechoRadio, function () {
            var tipoSelecionado = $(this).data('tipo');
            atualizarAlertaTipoTrecho();
            validarCompatibilidadeRetorno(tipoSelecionado);
            mostrarOcultarCamposEspecificos(tipoSelecionado);
        });

        // Evento para mudança no campo Retorno
        $(document).on('change', config.selectors.campoRetorno, function () {
            var tipoSelecionado = getTipoTrechoSelecionado();
            validarCompatibilidadeRetorno(tipoSelecionado);
        });

        // Evento para botão de sugestões de justificativa
        $(document).on('click', config.selectors.btnSugestoes, function () {
            var tipoSelecionado = getTipoTrechoSelecionado();
            carregarSugestoesJustificativa(tipoSelecionado);
        });

        // Evento para seleção de sugestão
        $(document).on('click', '.sugestao-item', function () {
            var textoSugestao = $(this).text();
            $(config.selectors.campoJustificativa).val(textoSugestao);
            $(config.selectors.modalSugestoes).modal('hide');
        });
    }

    /**
     * Obtém o tipo de trecho selecionado
     */
    function getTipoTrechoSelecionado() {
        var radioSelecionado = $(config.selectors.tipoTrechoRadio + ':checked');
        return radioSelecionado.length > 0 ? radioSelecionado.data('tipo') : null;
    }

    /**
     * Atualiza o alerta baseado no tipo de trecho selecionado
     */
    function atualizarAlertaTipoTrecho() {
        var tipoSelecionado = getTipoTrechoSelecionado();
        var alertDiv = $(config.selectors.alertTipoTrecho);
        var textoAlert = $(config.selectors.textoAlertaTipoTrecho);

        switch (tipoSelecionado) {
            case TipoTrecho.APENAS_IDA:
                textoAlert.text('Será solicitada cotação apenas para o trecho de ida. O beneficiário deve providenciar o trecho de volta por conta própria.');
                alertDiv.removeClass('alert-info alert-warning').addClass('alert-info').show();
                break;
            case TipoTrecho.APENAS_VOLTA:
                textoAlert.text('Será solicitada cotação apenas para o trecho de volta. O beneficiário deve providenciar o trecho de ida por conta própria.');
                alertDiv.removeClass('alert-info alert-warning').addClass('alert-warning').show();
                break;
            case TipoTrecho.IDA_E_VOLTA:
                alertDiv.hide();
                break;
            default:
                alertDiv.hide();
                break;
        }
    }

    /**
     * Valida compatibilidade entre tipo de trecho e campo retorno
     */
    function validarCompatibilidadeRetorno(tipoSelecionado) {
        var isRetorno = $(config.selectors.campoRetorno).is(':checked');

        if (tipoSelecionado === TipoTrecho.APENAS_IDA && isRetorno) {
            mostrarAlerta('Roteiro configurado como "Apenas Ida" não pode ser marcado como retorno!', 'warning');
            $(config.selectors.campoRetorno).prop('checked', false);
            return false;
        }

        if (tipoSelecionado === TipoTrecho.APENAS_VOLTA && !isRetorno) {
            mostrarAlerta('Roteiro configurado como "Apenas Volta" deve ser marcado como retorno!', 'info');
            $(config.selectors.campoRetorno).prop('checked', true);
        }

        return true;
    }

    /**
     * Mostra ou oculta campos específicos baseado no tipo de trecho
     */
    function mostrarOcultarCamposEspecificos(tipoSelecionado) {
        var camposEspecificos = $('.campos-trecho-especifico');
        
        if (tipoSelecionado === TipoTrecho.APENAS_IDA || tipoSelecionado === TipoTrecho.APENAS_VOLTA) {
            camposEspecificos.show();
            tornarJustificativaObrigatoria(true);
        } else {
            camposEspecificos.hide();
            tornarJustificativaObrigatoria(false);
        }
    }

    /**
     * Torna o campo justificativa obrigatório ou opcional
     */
    function tornarJustificativaObrigatoria(obrigatorio) {
        var campoJustificativa = $(config.selectors.campoJustificativa);
        var labelJustificativa = $('label[for="Justificativa"]');
        
        if (obrigatorio) {
            campoJustificativa.attr('required', 'required');
            labelJustificativa.find('.text-danger').remove();
            labelJustificativa.append(' <span class="text-danger">*</span>');
        } else {
            campoJustificativa.removeAttr('required');
            labelJustificativa.find('.text-danger').remove();
        }
    }

    /**
     * Carrega sugestões de justificativa via AJAX
     */
    function carregarSugestoesJustificativa(tipoTrecho) {
        if (!tipoTrecho || tipoTrecho === TipoTrecho.IDA_E_VOLTA) {
            mostrarAlerta('Selecione um tipo de trecho específico para ver sugestões.', 'info');
            return;
        }

        $.ajax({
            url: config.urls.obterSugestoes,
            type: 'GET',
            data: { tipoTrecho: tipoTrecho },
            success: function (response) {
                if (response.success) {
                    exibirSugestoes(response.sugestoes);
                } else {
                    mostrarAlerta('Erro ao carregar sugestões: ' + response.message, 'error');
                }
            },
            error: function () {
                mostrarAlerta('Erro ao comunicar com o servidor.', 'error');
            }
        });
    }

    /**
     * Exibe as sugestões no modal
     */
    function exibirSugestoes(sugestoes) {
        var listaSugestoes = $(config.selectors.listaSugestoes);
        listaSugestoes.empty();

        if (sugestoes && sugestoes.length > 0) {
            sugestoes.forEach(function (sugestao) {
                var item = $('<li class="list-group-item sugestao-item" style="cursor: pointer;">')
                    .text(sugestao)
                    .hover(
                        function () { $(this).addClass('list-group-item-info'); },
                        function () { $(this).removeClass('list-group-item-info'); }
                    );
                listaSugestoes.append(item);
            });
        } else {
            listaSugestoes.append('<li class="list-group-item">Nenhuma sugestão disponível.</li>');
        }

        $(config.selectors.modalSugestoes).modal('show');
    }

    /**
     * Valida o trecho via AJAX
     */
    function validarTrecho(dadosTrecho, callback) {
        $.ajax({
            url: config.urls.validarTrecho,
            type: 'POST',
            data: dadosTrecho,
            success: function (response) {
                if (callback) callback(response);
            },
            error: function () {
                if (callback) callback({ success: false, message: 'Erro ao comunicar com o servidor.' });
            }
        });
    }

    /**
     * Calcula economia estimada
     */
    function calcularEconomia(solicitacaoId, valorMedioPassagem, callback) {
        $.ajax({
            url: config.urls.calcularEconomia,
            type: 'GET',
            data: { 
                solicitacaoId: solicitacaoId, 
                valorMedioPassagem: valorMedioPassagem 
            },
            success: function (response) {
                if (callback) callback(response);
            },
            error: function () {
                if (callback) callback({ success: false, message: 'Erro ao calcular economia.' });
            }
        });
    }

    /**
     * Gera relatório de trechos
     */
    function gerarRelatorio(solicitacaoId, callback) {
        $.ajax({
            url: config.urls.gerarRelatorio,
            type: 'GET',
            data: { solicitacaoId: solicitacaoId },
            success: function (response) {
                if (callback) callback(response);
            },
            error: function () {
                if (callback) callback({ success: false, message: 'Erro ao gerar relatório.' });
            }
        });
    }

    /**
     * Configura validações customizadas
     */
    function configurarValidacoes() {
        // Adicionar validação customizada para jQuery Validate se estiver sendo usado
        if ($.validator) {
            $.validator.addMethod('trechoCompativel', function (value, element) {
                var tipoTrecho = getTipoTrechoSelecionado();
                var isRetorno = $(config.selectors.campoRetorno).is(':checked');
                
                if (tipoTrecho === TipoTrecho.APENAS_IDA && isRetorno) {
                    return false;
                }
                
                if (tipoTrecho === TipoTrecho.APENAS_VOLTA && !isRetorno) {
                    return false;
                }
                
                return true;
            }, 'Configuração de trecho incompatível com o tipo de roteiro.');
        }
    }

    /**
     * Mostra alerta para o usuário
     */
    function mostrarAlerta(mensagem, tipo) {
        // Implementar conforme o sistema de alertas usado no projeto
        // Por exemplo, usando bootbox, toastr, ou alert nativo
        if (typeof bootbox !== 'undefined') {
            bootbox.alert(mensagem);
        } else {
            alert(mensagem);
        }
    }

    /**
     * Utilitário para formatar moeda
     */
    function formatarMoeda(valor) {
        return new Intl.NumberFormat('pt-BR', {
            style: 'currency',
            currency: 'BRL'
        }).format(valor);
    }

    // API pública
    return {
        init: init,
        validarTrecho: validarTrecho,
        calcularEconomia: calcularEconomia,
        gerarRelatorio: gerarRelatorio,
        getTipoTrechoSelecionado: getTipoTrechoSelecionado,
        TipoTrecho: TipoTrecho
    };
})();

// Inicializar quando o documento estiver pronto
$(document).ready(function () {
    TrechoPassagem.init();
});