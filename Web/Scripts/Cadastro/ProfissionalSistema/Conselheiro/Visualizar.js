(function ($, window, document) {
    $(function () {
    });

    $(document).on("click", ".btnCancelarConselheiroOuSuplente", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var profissionalSistemaConselheiroID = $(this).data("profissionalsistemacnselheiroid");
        var titulo = $(this).data("original-title");

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) {
                $.get(window.contentRoot + "Conselheiro/CarregarModalCancelar", { id: profissionalSistemaConselheiroID }).success(function (data) {
                    $("#modalBodyCancelarConselheiroOuSuplente").empty().html(data);
                    $("#modalBodyCancelarConselheiroOuSuplente").find("select").select2();
                    rebindForm($("#formCancelarConselheiroOuSuplente"));

                    limparAlertDismissible();
                    $("#tituloModalCancelarConselheiroOuSuplente").html(titulo);
                    $("#modalCancelarConselheiroOuSuplente").modal("show");
                });
            }
        });
    });
    $(document).on("click", "#btnInserirSuplente", function () {
        if ($(this).hasClass("disabled")) return;

        $("#suplente-modal").modal("show");
    });
    $(document).on("show.bs.modal", "#suplente-modal", function () {
        $("#ProfissionalSistemaSuplenteID", "#frmSuplente").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o CPF, Nome, Número de Registro ou Número de Visto",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "Conselheiro/Select2QueryProfissionaisSistema",
                dataType: 'json',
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
        $("#ProfissionalSistemaSuplenteID", "#frmSuplente").select2("val", "");

        limparAlertDismissible();
    });
    $(document).on("click", "#btnRetornarLicenciamento", function () {
        if ($(this).hasClass("disabled")) return;
        $("#ProfissionalSistemaConselheiroID", "#formRetornarLicenciamento").val($(this).data("profissionalsistemacnselheiroid"));

        limparAlertDismissible();
        $("#DataRetornoLicenciamento").val("");
        $("#modalRetornarLicenciamento").modal("show");
    });
}(window.jQuery, window, document));

function finalizarCancelarConselheiroOuSuplente() {
    $("#modalCancelarConselheiroOuSuplente").modal("hide");
}
function finalizarSuplente() {
    $("#suplente-modal").modal("hide");
}
function finalizarRetornarLicenciamento() {
    inicializarComponentes();
    $("#modalRetornarLicenciamento").modal("hide");
}