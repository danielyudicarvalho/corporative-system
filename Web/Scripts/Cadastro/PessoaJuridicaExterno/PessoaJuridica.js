document.addEventListener("DOMContentLoaded", function (event) {
    $("#CapitalSocial").maskMoney(window.configMaskMoney).trigger("focus");
    $("input[name='CpfCnpj']").mask("99.999.999/9999-99");
    $("#InscricaoEstadual").mask("99.999.999-9");
    $("#CnaeID").select2({
        language: "pt-BR",
        placeholder: "Pesquise...",
        allowClear: true,
        minimumInputLength: 2,
        ajax: {
            url: contentRoot + "PessoaJuridicaExterno/Select2QueryAtividadeEconomica",
            dataType: "json",
            delay: 500,
            data: function (params) {
                return {
                    descricao: params.term
                };
            },
            processResults: function (data, page) {
                return {
                    results: data
                };
            },
            cache: true
        }
    });
    $("#PossuiEngenhariaOuAgronomiaNaRazaoSocial, #CapitalSocialInformadoNaMatriz").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
    $("#EnderecoViewModel_SalvarArea").val("True");

    $(document).on("click", ".excluirAtividadeEconomica", function () {
        var cnaeID = $(this).data("cnaeid");
        var cnaeNome = $(this).data("cnaenome");

        bootbox.confirm("Deseja realmente excluir a Atividade Econômica: " + cnaeNome + "?", function (result) {
            if (result) {
                var atividadeEconomicaPessoaJuridica = new Object();
                atividadeEconomicaPessoaJuridica.CnaeID = cnaeID;
                atividadeEconomicaPessoaJuridica.CnaeNome = cnaeNome;
                $("#gridAtividadesEconomicas").load(contentRoot + "PessoaJuridicaExterno/RemoverAtividade", { form: getAtividades(), obj: JSON.stringify(atividadeEconomicaPessoaJuridica) }, function () { });
            }
        });
    });
    $(document).on("click", "#btnAdicionarAtividadeEconomica", function () {
        var cnaeID = $("#CnaeID").select2("val");
        var tipo = $("#TipoAtividadeEconomicaID").select2("val");

        // 1 - Primária / 2 - Secundária
        if (!verificaValor(tipo)) {
            bootbox.alert("Informe o Tipo da Atividade Econômica!");
            return;
        }

        if (!verificaValor(cnaeID)) {
            bootbox.alert("Informe a Atividade Econômica!");
            return;
        }

        var atividadeEconomicaPessoaJuridica = new Object();
        atividadeEconomicaPessoaJuridica.CnaeID = cnaeID;
        atividadeEconomicaPessoaJuridica.AtividadePrimaria = Number(tipo) === 1 ? true : false;
        $("#gridAtividadesEconomicas").load(contentRoot + "PessoaJuridicaExterno/AdicionarAtividade", { form: getAtividades(), obj: JSON.stringify(atividadeEconomicaPessoaJuridica) }, function () {
            $("#CnaeID").select2("val", "");
            $("#TipoAtividadeEconomicaID").select2("val", "");
        });
    });
    $(document).on("focus", ".inteiro", function () {
        $(this).keypress(somenteNumeros);
    });
    $(document).on("switchChange.bootstrapSwitch", "#CapitalSocialInformadoNaMatriz", function (event, state) {
        if (state)
            $("#divCapitalSocial").hide();
        else
            $("#divCapitalSocial").show();
    });

    function getAtividades() {
        var Items = new Object();
        Items.AtividadesEconomicasPessoaJuridica = new Array();
        $("input[id ='AtividadeGrid']").each(function () {
            Items.AtividadesEconomicasPessoaJuridica.push(new Object({
                AtividadeEconomicaPessoaJuridicaID: $(this).attr("AtividadeEconomicaPessoaJuridicaID"),
                CnaeID: $(this).attr("CnaeID"),
                CnaeNome: $(this).attr("CnaeNome"),
                AtividadePrimaria: Number($(this).attr("TipoAtividadeEconomicaID")) === 1 ? true : false // 1 - primária / 2 - secundária
            }));
        });

        if (Items.lenght <= 0)
            return null;
        else
            return JSON.stringify(Items);
    }
});