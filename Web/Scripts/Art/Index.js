(function ($, window, document) {
    $(function () {
        $("#CpfProfissional").mask("999.999.999-99");
        $("#CnpjContratada").mask("99.999.999/9999-99");
        $("#Numero").mask("13?99999999999");
        $("#TipoObraServicoArtID").select2({
            language: "pt-BR",
            placeholder: "Digite pelo menos 3 caracteres do Grupo ou Subgrupo ou Obra/Serviço e/ou Complemento",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "Art/ObterGrupoSubGrupoObraServicoComplementoAtividade",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return { q: params.term, page: params.page };
                },
                processResults: function (data, page) {
                    return { results: data };
                },
                cache: true
            }
        });
    });

    $(document).on("change", "#CpfCnpjContratante", function () {
        if (verificaValor(this.value)) {
            this.value = this.value.replace(/\D/g, '');
            if (this.value.length == 11) {
                this.value = FormatarCpf(this.value);
            }
            else if (this.value.length == 14) {
                this.value = FormatarCnpj(this.value);
            }
        }
    });
    $(document).on("click", ".substituirART, .btnCopiar", function (e) {
        var link = $(this).attr("href");
        e.preventDefault();

        bootbox.confirm($(this).data("mensagem"), function (result) {
            if (result) document.location.href = link;
        });
    });
    $(document).on("change", ".ESituacaoAprovacaoSubstituicaoARTLegado", function () {
        if (!verificaValor(this.value)) {
            $("#MotivoIndeferimentoSubstituicao").val("");
            $("#divMotivoIndeferimentoSubstituicao").hide();
            return;
        }

        var situacaoAprovacaoSubstituicaoART = Object.freeze({
            INDEFERIDO: 278
        });

        if (Number(this.value) === situacaoAprovacaoSubstituicaoART.INDEFERIDO) {
            $("#divMotivoIndeferimentoSubstituicao").show();
        } else {
            $("#MotivoIndeferimentoSubstituicao").val("");
            $("#divMotivoIndeferimentoSubstituicao").hide();
        }
    });
}(window.jQuery, window, document));

function carregaModal() {
    $("#modal").modal("show");
    $("#modal").find("select").select2();
}
function visualizarMotivoIndeferimento(artID) {
    bootbox.alert("<strong>Motivo do indeferimento:</strong><br>" + $("#MotivoIndeferimentoSubstituicao" + artID).val());
}
function fecharModal() {
    $(".btn").tooltip();
    $("#modal").modal("hide");
}