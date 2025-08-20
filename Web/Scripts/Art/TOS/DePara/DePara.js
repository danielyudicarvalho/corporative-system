$("#UtilizadoEmART").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });

$(document).on("switchChange.bootstrapSwitch", "#UtilizadoEmART", function (event, state) {
    var grupoID = $("#GrupoCreaID").val();
    if (verificaValor(grupoID))
        carregarDePara(grupoID);
});

$('#GrupoCreaID').on("change",
    function () {
        var selected = $(this).val();
        $("#dvDePara").empty();
        if (verificaValor(selected)) {
            carregarDePara(selected);
        }
    });


function carregarDePara(grupoID) {
    $("#dvDePara").load(contentRoot + "TipoObraServicoArt/ObterObraServicoSemDePara",
        { grupoID: grupoID, utilizadoEmART: $("#UtilizadoEmART").bootstrapSwitch("state") },
        function () {
            carregar();
        });
}


function carregar() {
    $("#dvDePara").find("select").select2();
    $(".grupoAlvo").on("change",
        function () {
            var selected = $(this).val();
            var id = $(this).data('id');

            if (verificaValor(selected)) {
                $.get(contentRoot + "TipoObraServicoArt/ObterTodosTiposObraServicoPorGrupoComCogidoDoConfea",
                    { grupoArtID: selected }).success(function (data) {
                        $('#' + id + '_NovoTipoObraServicoID').empty().select2({
                            language: "pt-BR",
                            placeholder: "Selecione...",
                            allowClear: true,
                            data: data
                        }).select2("val", "");
                    });
            }
        });

    $(".salvarTos").on("click", function (e) {
        e.preventDefault();
        var id = $(this).data("id");
        var btn = $(this);
        var tipoID = $('#' + id + '_TipoObraServicoID').val();
        var novoTipoID = $('#' + id + '_NovoTipoObraServicoID').select2("val");

        if (!verificaValor(novoTipoID)) {
            bootbox.alert("Selecione a obra/serviço  antes de salvar!");
            return;
        }

        $.ajax({
            url: contentRoot + "TipoObraServicoArt/InformarDePara",
            data: { tipoObraServicoID: tipoID, novoTipoObraServicoID: novoTipoID },
            type: "Get",
            dataType: "html",
            success: function (data) {
                var retorno = JSON.parse(data);
                if (retorno.status) {
                    btn.closest("tr").removeClass("warning").addClass("success");
                    btn.addClass("hidden");
                    $('#' + id + '_btnCancelar').removeClass("hidden");
                    $('#' + id + '_GrupoAlvoID').prop('disabled', true);
                    $('#' + id + '_NovoTipoObraServicoID').prop('disabled', true);

                } else {
                    bootbox.alert(retorno.mensagem);
                }
            }
        });
    });

    $(".cancelarTos").on("click", function (e) {
        e.preventDefault();
        var id = $(this).data("id");
        var btn = $(this);
        var tipoID = $('#' + id + '_TipoObraServicoID').val();

        $.ajax({
            url: contentRoot + "TipoObraServicoArt/CancelarDeParaJson",
            data: { tipoObraServicoID: tipoID },
            type: "Get",
            dataType: "html",
            success: function (data) {
                var retorno = JSON.parse(data);
                if (retorno.status) {
                    btn.closest("tr").removeClass("success").addClass("warning");
                    btn.addClass("hidden");
                    $('#' + id + '_btnSalvar').removeClass("hidden");
                    $('#' + id + '_GrupoAlvoID').prop('disabled', false);
                    $('#' + id + '_NovoTipoObraServicoID').prop('disabled', false);

                } else {
                    bootbox.alert(retorno.mensagem);
                }
            }
        });
    });
}