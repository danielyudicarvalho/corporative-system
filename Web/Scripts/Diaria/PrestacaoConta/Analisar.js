(function ($, window, document) {
    $(function () {
    });

    $(document).on("change", "#SituacaoValorID", function () {
        var divMotivosRejeicao = $("#divMotivosRejeicao");

        //879 REJEITADA
        if (verificaValor(this.value) && Number(this.value) === 879) {
            divMotivosRejeicao.show("slow");
        } else {
            divMotivosRejeicao.hide("slow");
            $("#Justificativa").val("");
            $("input[name='MotivosID']").each(function (index, element) {
                $(element).parent().removeClass("active");
                $(element).prop("checked", false);
            });
        }
    });
}(window.jQuery, window, document));