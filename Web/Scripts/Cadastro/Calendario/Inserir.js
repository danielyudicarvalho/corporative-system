$(document).on("change",
    "#TipoCalendarioValorID",
    function () {
        var selected = this.value;
        if (verificaValor(selected) && selected === '976') {
            $("#dvPerfil").removeClass("hide");
        } else {
            $("#dvPerfil").addClass("hide");
            $("#dvPerfis").empty();
            $.get(contentRoot + "Calendario/RemoverTodosPerfis");
        }
    });

$(document).on("click",
    "#btnAdicionarPerfil",
    function () {
        if ($(this).hasClass("disabled")) return;
        $("#frmPerfil").get(0).reset();
        $("#perfil-modal").modal("show");
    });
$(document).on("show.bs.modal",
    "#perfil-modal",
    function () {

        $.get(contentRoot + "Calendario/ObterPerfisSelect2").success(function (data) {
            $("#PerfilID").empty()
                .select2({ language: "pt-BR", placeholder: "Selecione", allowClear: true, data: data })
                .select2("val", "");
        });

        limparAlertDismissible();
    });

function finalizarPerfil() {
    $("#perfil-modal").modal("hide");
}

$(document).on("change",
    "#PerfilID",
    function () {
        var selected = this.value;

        if (verificaValor(selected)) {

            $("#Perfil").val($(this).find(":selected").text());

            $.get(contentRoot + "Calendario/ObterMetodosSelec2", { perfilID: selected })
                .success(function (data) {
                    $("#MetodoID").empty().select2({
                        language: "pt-BR",
                        placeholder: "Selecione",
                        allowClear: true,
                        data: data
                    }).select2("val", "");
                });
        }
    });

$(document).on("change", "#MetodoID", function () {
    var selected = this.value;
    if (verificaValor(selected)) {
        $("#Metodo").val($(this).find(":selected").text());
    }
});