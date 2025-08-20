(function ($, window, document) {
    $(function () {
        $("#Efetivo").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        configurarSelect2CargoIDPessoaFisicaID();
        configurarCampoDataInicioEnquadramento();
    });

    $(document).on("change", "#PessoaFisicaID",
        function() {
            if (!verificaValor(this.value)) {
                $("#divLotacoes").empty();
                return;
            }
            carregarLotacoesPessoaFisica(this.value);

        });

    $(document).on("switchChange.bootstrapSwitch", "#Efetivo", function (event, state) {
        if (state) {
            $("#DataValidade").val("");
            $("#DataValidade").prop("disabled", true);
        }
        else
            $("#DataValidade").prop("disabled", false);
    });
    $(document).on("change", "#CargoID", function () {
        if (!verificaValor(this.value))
            exigeInfo(false);
        else
            $.get(contentRoot + "Colaborador/EnquadramentoFuncionalExigeInfoConselho" + metodoEditarOuInserir, { cargoID: this.value }).success(function (exige) { exigeInfo(exige); });

        function exigeInfo(exige) {
            $("#TipoConselhoValorID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: exige.TiposConselho }).select2("val", "");

            if (exige.Exige) {
                $("#TipoConselhoValorID").prop("disabled", false);
                $("#NumeroConselho").prop("readonly", false);

            } else {
                $("#TipoConselhoValorID").prop("disabled", true);
                $("#NumeroConselho").prop("readonly", true);
                $("#NumeroConselho").val("");
            }
        }
    });

    $(document).on("click", "#btnInserirLotacao", function () {
        $("#AreaID", "#formModalInserirLotacao").select2({
            placeholder: "Selecione uma lotação",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "Colaborador/Select2QueryLotacao" + metodoEditarOuInserir,
                dataType: "json",
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        }).select2("val", "");

        $("#CargoLotacaoID", "#formModalInserirLotacao").select2({
            placeholder: "Selecione uma cargo",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "Colaborador/Select2QueryCargos",
                dataType: "json",
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        }).select2("val", "");
        $("#DataInicioLotacao", "#formModalInserirLotacao").val("");
        $("#DataPrevisaoTermino", "#formModalInserirLotacao").val("");
        $("#modalInserirLotacao").modal("show");
    });
    $(document).on("click", ".btnInserirRamalLotacao", function () {
        $("#Ramal", "#formModalInserirRamalLotacao").val("");
        $("#ID", "#formModalInserirRamalLotacao").val($(this).data("areaid"));
        $("#descricaoLotacao").text($(this).data("descricaolotacao"));
        $("#modalInserirRamalLotacao").modal("show");
    });
}(window.jQuery, window, document));

function inserirFechandoModal(modal) {
    $("#" + modal).modal("hide");
    aplicarConfiguracaoCss();
}
function onCompleteCarregarEnqudramentoEditar() {
    aplicarConfiguracaoCss();
    $("#divEnquadramento").find("select").select2();
    configurarSelect2CargoIDPessoaFisicaID();
    configurarCampoDataInicioEnquadramento();
    $("#ColaboradorEnquadramentoFuncionalID").val("");
}
function configurarSelect2CargoIDPessoaFisicaID() {
    if ($("select[id='CargoID']").length === 1) {
        $("#CargoID").select2({
            placeholder: "Selecione um enquadramento funcional",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "Colaborador/Select2QueryEnquadramentoFuncional" + metodoEditarOuInserir,
                dataType: "json",
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
    }

    if ($("select[id='PessoaFisicaID']").length === 1) {
        $("#PessoaFisicaID").select2({
            placeholder: "Selecione um colaborador informando o nome ou cpf",
            allowClear: true,
            minimumInputLength: 3,
            language: "pt-BR",
            ajax: {
                url: contentRoot + "Colaborador/Select2QueryColaborador" + metodoEditarOuInserir,
                dataType: "json",
                delay: 1500,
                data: function (params) { return { q: params.term, page: params.page }; },
                processResults: function (data) { return { results: data }; },
                cache: true
            }
        });
    }
}


function carregarLotacoesPessoaFisica(id) {

    $("#divLotacoes").load(contentRoot + "Colaborador/ObrterLotacaoPessoaFisica",{id :id});
}

function configurarCampoDataInicioEnquadramento() {
    if (verificaValor($("#ColaboradorID").val()) && $("#DataInicioEnquadramento[type='hidden']").length === 0)
        configurarCalendarioComLimiteDataFinal($("#DataInicioEnquadramento"), new Date());

    if ($("#formEditarColaborador").length > 0)
        rebindForm($("#formEditarColaborador"));
}