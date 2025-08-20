(function ($, window, document) {
    $(function () {
    });


    $(document).on('shown.bs.collapse', function (e) {

        //if (e.target.hash !== '#itens') return;

        if (e.target.innerHTML.indexOf("dvItensVotacao") !== -1) {

            $.ajax({
                type: 'Post',
                url: contentRoot + "Reuniao/ConsultarItensVotacao",
                data: { Codigo: $("#Codigo").val(), ReuniaoVotacaoID: $("#ReuniaoVotacaoID").val() },
                success: function (data, textstatus) {
                    if (data != '') {
                        $("#dvItensVotacao").empty().append(data);
                    }
                }
            });
        }

    });




    $(document).on("change", "input[name='VotoValorID']", function () {
        var inputAtual = $(this);
        var estavaMarcado = inputAtual.is(":checked");

        $("input[name='VotoValorID']").each(function (index, element) {
            $(element).parent().removeClass("active");
            $(element).prop("checked", false);
        });

        if (!estavaMarcado) return;

        inputAtual.prop("checked", true);
        inputAtual.parent().addClass("active");
    });

    $(document).on("change", "input[name='ReuniaoVotacaoOpcaoID']", function () {
        var inputAtual = $(this);
        var estavaMarcado = inputAtual.is(":checked");

        $("input[name='ReuniaoVotacaoOpcaoID']").each(function (index, element) {
            $(element).parent().removeClass("active");
            $(element).prop("checked", false);
        });

        if (!estavaMarcado) return;

        inputAtual.prop("checked", true);
        inputAtual.parent().addClass("active");
    });

}(window.jQuery, window, document));