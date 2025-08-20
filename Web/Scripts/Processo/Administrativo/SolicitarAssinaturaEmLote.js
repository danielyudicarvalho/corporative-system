document.addEventListener("DOMContentLoaded",
    function () {

        $(document).on("change", "#btncheckboxtodosdocumentosvalidosparageracao",
            function () {
                var estaChecado = $(this).is(":checked");
                acaoCheckbox('btncheckboxdocumentovalidoparageracao', estaChecado);
            });

        $(document).on("change", ".ckbTodos", function () {

                var estaChecado = $(this).is(":checked");
                var id = $(this).data("id");

                $('#tbl_' + id + ' tbody tr').each(function () {
                    $(this).find('input.btncheckboxdocumentovalidoparageracao').each(function () {
                        if (estaChecado) {
                            $(this).prop('checked', true);
                            $(this).parent().addClass("active");
                        } else {
                            $(this).prop('checked', false);
                            $(this).parent().removeClass("active");
                        }
                    });
                });
            });

        $(document).on("click", ".menuVolume", function () {

                var id = $(this).data("id");
                var div = this.attributes.href.value;

                if ($(div + " ul").length > 0 && $(div + " ul li").length <= 0) {

                    $.ajax({
                        type: 'GET',
                        url: contentRoot +
                            "ProcessoAdministrativo/ObterDocumentosAtivosPorVolumeParaSolicitarAssinaturaEmLote",
                        data: { id: $("#ProcessoAdministrativoID").val(), volumeID: id },
                        success: function (data, textstatus) {
                            if (data != '') {
                                $(div + " ul").append(data);
                            }
                        }
                    });
                }

            });

        $("#UsuarioIds").select2({
            language: "pt-BR",
            placeholder: "Pesquise informando o Nome, E-mail ou CPF",
            allowClear: true,
            multiple: true,
            minimumInputLength: 3,
            ajax: {
                url: contentRoot + "ProcessoAdministrativo/ObterUsuariosPorNomeCpfEmailSelect2",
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

        $('.collapse').on('hidden.bs.collapse', function () {
                $("#btncheckboxtodosdocumentosvalidosparageracao").prop('checked', false);
                $("#btncheckboxtodosdocumentosvalidosparageracao").parent().removeClass("active");
                acaoCheckbox('btncheckboxdocumentovalidoparageracao', false);
                acaoCheckbox('ckbTodos', false);
            });

        function acaoCheckbox(nome, estaChecado) {

            if (estaChecado) {
                $("." + nome).prop('checked', true);
                $("." + nome).parent().addClass("active");
            } else {
                $("." + nome).prop('checked', false);
                $("." + nome).parent().removeClass("active");
            }
        }
    });

function finalizarSolicitacaoAssinatura() {

    var procesoID = $("#ProcessoAdministrativoID").val();

    window.location = window.contentRoot + "ProcessoAdministrativo/SolicitarAssinaturaEmLote?id=" + procesoID;
}