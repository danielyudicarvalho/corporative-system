(function ($, document, window) {
    $(function () {
        $("#Convocado_Nome").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: window.contentRoot + "ReuniaoConvocacao/PesquisarConvocadosPorNome",
                    type: "GET",
                    dataType: "json",
                    data: { nome: request.term },
                    success: function (data) { response($.map(data, function (item) { return { label: item.Nome, value: item.Nome, Email: item.Email, PessoaID: item.PessoaID }; })); }
                });
            },
            minLength: 3,
            delay: 2000,
            select: function (event, ui) {
                $("#Convocado_Email").val(ui.item.Email);
                $("#Convocado_PessoaFisicaID").val(verificaValor(ui.item.PessoaID) && ui.item.PessoaID !== 0 ? ui.item.PessoaID : "");
            }
        });
        $("#Convocado_Email").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: window.contentRoot + "ReuniaoConvocacao/PesquisarConvocadosPorEmail",
                    type: "GET",
                    dataType: "json",
                    data: { email: request.term },
                    success: function (data) { response($.map(data, function (item) { return { label: item.Email, value: item.Email, Nome: item.Nome, PessoaID: item.PessoaID }; })); }
                });
            },
            minLength: 3,
            delay: 2000,
            select: function (event, ui) {
                $("#Convocado_Nome").val(ui.item.Nome);
                $("#Convocado_PessoaFisicaID").val(verificaValor(ui.item.PessoaID) && ui.item.PessoaID !== 0 ? ui.item.PessoaID : "");
            }
        });
    });

    $(document).on("change", ".checkboxConselheiroOuSuplente", function () {
        if (!this.checked) return;

        if (this.id.indexOf("Suplente") > 0)
            $("#Conselheiros_" + apenasNumeros(this.id) + "__ConselheiroSelecionado").prop("checked", false);
        else
            $("#Conselheiros_" + apenasNumeros(this.id) + "__ConselheiroSuplenteSelecionado").prop("checked", false);
    });
    $(document).on("change", ".ckbTodosConselheiros", function () {
        $(".ckbEfetivos").prop("checked", this.checked);
    });
    $(document).on("click", ".ckbEfetivos", function () {
        if (!$(this).prop("checked")) {
            $(".ckbTodosConselheiros").prop("checked", false);
            $(".btn-xs").removeClass("active");
        }
    });
}(window.jQuery, document, window));