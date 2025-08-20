$(document).on("click", "#btnClassificar", function () {
    if ($(this).hasClass("disabled")) return;
    $("#frmClassificar").get(0).reset();
    $("#classificar-modal").modal("show");
});
$(document).on("show.bs.modal", "#classificar-modal", function () {
    $("#ClassificacaoTarefaID", "#frmClassificar").val($("#TarefaID").val());

    $.get(contentRoot + "ClassificacaoTarefa/ObterUsuarios", { areaID: $("#AreaUltimoApontamentoID").val() }).success(function (data) {
        $("#UsuarioResponsavelID").empty().select2({ language: "pt-BR", placeholder: "Selecione", allowClear: true, data: data }).select2("val", "");
    });

    limparAlertDismissible();
});
function finalizarClassificacao() {
    $("#classificar-modal").modal("hide");
}


$(document).on("click", "#btnAnotar", function () {
    if ($(this).hasClass("disabled")) return;
    $("#frmAnotar").get(0).reset();
    $("#anotar-modal").modal("show");
});
$(document).on("show.bs.modal", "#anotar-modal", function () {

    $("#AnotacaoTarefaID", "#frmAnotar").val($("#TarefaID").val());
    
    limparAlertDismissible();
});
function finalizarAnotacao() {
    $("#anotar-modal").modal("hide");
}

$(document).on("change", "#TipoVersaoValorID", function () {
    var versao = $("#VersaoID");
    versao.select2("val", "");
    versao.attr("disabled", !verificaValor(this.value));
    if (verificaValor(this.value))
        obterVersao(this.value);
    else
        $("#VersaoID").select2({ language: "pt-BR", placeholder: "Selecione", allowClear: true, data: [] });
});

function obterVersao(tipo) {
    $.get(contentRoot + "AnotacaoTarefa/ObterVersaoPorTipo", { tipo: tipo }).success(function (data) {
        $("#VersaoID").empty().select2({ language: "pt-BR", placeholder: "Selecione", allowClear: true, data: data }).select2("val", "");
    });
}

$(document).on("change", "#SituacaoValorID", function () {

    var selected = this.value;

    $("#TipoVersaoValorID").select2("val", "");
    $("#AmbienteTesteValorID").select2("val", "");
    $("#UsuarioResponsavelAnotacaoID").select2("val", "");
    
    if (verificaValor(selected) && selected === '639') {
        $("#dvVersao").removeClass("hide");
    } else {
        $("#dvVersao").addClass("hide");
    }

    if(verificaValor(selected) && selected === '634') {
        $("#dvAmbienteTeste").removeClass("hide");
    }else {
        $("#dvAmbienteTeste").addClass("hide");
    }

    if (verificaValor(selected) && (selected === '634' || selected === '638' || selected === '641' || selected === '640' || selected === '780' || selected === '1092' || selected === '1093' || selected === '1094' || selected === '1095'))
    {
        $.get(contentRoot + "AnotacaoTarefa/ObterUsuarios", { areaID: $("#AreaUltimoApontamentoID").val() }).success(function (data) {
            $("#UsuarioResponsavelAnotacaoID").empty().select2({ language: "pt-BR", placeholder: "Selecione", allowClear: true, data: data }).select2("val", "");
        });

        $("#dvUsuario").removeClass("hide");
    } else {
        $("#dvUsuario").addClass("hide");
    }

});
