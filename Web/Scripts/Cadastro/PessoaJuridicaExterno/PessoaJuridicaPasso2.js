function limpar() {
    $("#componente-modal").modal("hide");
}
function editar(id) {
    if (id == null) return;

    if (!$("#NaturezaJuridicaID").length) return;

    if (!verificaValor($("#NaturezaJuridicaID").select2("val")) || $("#NaturezaJuridicaID").select2("val") == 0) {
        bootbox.alert("Selecione a natureza jurídica!");
        return;
    }
    $("#dvResultado").load(contentRoot + "ComponenteEmpresa/Editar", { id: id, naturezaid: $("#NaturezaJuridicaID").select2("val") }, function () {
        carregar();
        if ($("#EhProfissionalHabilitado").is(":checked")) {
            $("#divProfissionalSistema").removeClass("hide");
            $("#divProfissionalNaoHabilitadoLinha1").hide();
            $("#divProfissionalNaoHabilitadoLinha2").hide();
        } else {
            $("#divProfissionalNaoHabilitadoLinha1").show();
            if ($("#CpfCnpj").val().length > 11) {
                $("#divProfissionalNaoHabilitadoLinha2").hide();
                $("#divQualificacao").hide();
            }
        }
        $("#componente-modal").modal("show");
    });
}
function carregar() {
    if (!$("#frmComponenteModal").length) return;
    var $form = $("#frmComponenteModal");
    $form.unbind();
    $form.data("validator", null);
    $.validator.unobtrusive.parse(document);
    $form.validate($form.data("unobtrusiveValidation").options);

    $("#QualificacaoPJID").select2();
    $("#GrauInstrucaoValorID").select2();
    $("#ProfissionalSistemaID").select2({
        language: "pt-BR",

        placeholder: "Pesquise - CPF/Nome",
        allowClear: true,
        minimumInputLength: 2,
        ajax: {
            url: contentRoot + "PessoaJuridicaExterno/Select2QueryProfissionalSistema",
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

    //Consórcio
    if (verificaValor($("#TipoEmpresaValorID").val()) && $("#TipoEmpresaValorID").val() == 363) {
        $("#CpfCnpj").mask("99.999.999/9999-99");
        $("#EhEmpresaHabilitada").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
        $("#EmpresaSistemaID").select2({
            language: "pt-BR",

            placeholder: "Pesquise - CNPJ/Nome",
            allowClear: true,
            minimumInputLength: 2,
            ajax: {
                url: contentRoot + "PessoaJuridicaExterno/Select2QueryEmpresaSistema",
                dataType: "json",
                delay: 500,
                data: function (params) {
                    return {
                        q: params.term,
                        page: params.page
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
    }
}

$(document).on("focusout", "#CpfCnpj", function () {
    var cpfnPJ = apenasNumeros($(this).val());

    if (cpfnPJ == null || cpfnPJ.length < 11) return;

    //Consórcio
    if (verificaValor($("#TipoEmpresaValorID").val()) && $("#TipoEmpresaValorID").val() == 363) {
        $.get(contentRoot + "PessoaJuridicaExterno/ObterNomePessoaJuridica", { cnpj: this.value.replace(/\D/g, "") }).success(function (data) {
            $("#Nome").val(data);
        });
    }
    else {
        if (cpfnPJ.length > 11) {
            $("#divProfissionalNaoHabilitadoLinha2").hide();
            $("#divQualificacao").hide();
            $("#Formacao").val("");
            $("#GrauInstrucaoValorID").select2("val", "");
        } else {
            $("#divProfissionalNaoHabilitadoLinha2").show();
            $("#divQualificacao").show();
        }
    }
});
$(document).on("click", "#btnAdicionarComponente", function () {
    if (!$("#PessoaID").length || !$("#NaturezaJuridicaID").length) return;

    if (!verificaValor($("#PessoaID").val()) || $("#PessoaID").val() == 0) {
        bootbox.alert("Pessoa não encontrada!");
        return;
    }

    if (!verificaValor($("#NaturezaJuridicaID").val()) || $("#NaturezaJuridicaID").val() == 0) {
        bootbox.alert("Selecione a natureza jurídica!");
        return;
    }

    $("#dvResultado").load(contentRoot + "ComponenteEmpresa/Novo", { id: $("#PessoaID").val(), naturezaid: $("#NaturezaJuridicaID").val() }, function () {
        carregar();
        $("#componente-modal").modal("show");
    });
});
$(document).on("change", "#GrupoNaturezaJuridicaID", function () {
    var selected = this.value;
    $("#NaturezaJuridicaID").empty();
    $("#NaturezaJuridicaID").select2("val", "");
    if (verificaValor(selected)) {
        $.getJSON(contentRoot + "PessoaJuridicaExterno/ObterNaturezasJuridicasPorGrupoNaturezaJuridicaID", { grupoNaturezaJuridicaID: selected }, function (data) {
            $("#NaturezaJuridicaID").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
        });
    }

});
$(document).on("change", "#NaturezaJuridicaID", function () {
    var selected = this.value;
    $("#QualificacaoPJID").empty();
    if (verificaValor(selected)) {
        $.getJSON(contentRoot + "PessoaJuridicaExterno/ObterQualificacoesPJ", { naturezaJuridicaID: selected }, function (data) {
            $("#QualificacaoPJID").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data });
        });
    }
});
$(document).on("change", "#EhProfissionalHabilitado", function () {
    $("#CpfCnpj").val("");
    $("#Nome").val("");
    $("#Formacao").val("");
    $("#GrauInstrucaoValorID").select2("val", "");
    $("#ProfissionalSistemaID").select2("val", "");
    $("#divQualificacao").show();

    if ($("#EhProfissionalHabilitado").is(":checked")) {
        $("#divProfissionalSistema").removeClass("hide");
        $("#divProfissionalSistema").show();
        $("#divProfissionalNaoHabilitadoLinha1").hide();
        $("#divProfissionalNaoHabilitadoLinha2").hide();

    } else {
        $("#divProfissionalSistema").hide();
        $("#divProfissionalNaoHabilitadoLinha1").show();
        $("#divProfissionalNaoHabilitadoLinha2").show();
    }
});
$(document).on("switchChange.bootstrapSwitch", "#EhEmpresaHabilitada", function (event, state) {
    $("#CpfCnpj").val("");
    $("#Nome").val("");

    if ($(this).bootstrapSwitch("state")) {
        $(".divEmpresaNaoHabilitada").hide("slow");
        $(".divEmpresaHabilitada").show("slow");
    }
    else {
        $(".divEmpresaNaoHabilitada").show("slow");
        $(".divEmpresaHabilitada").hide("slow");
    }
});
$(document).on("focus", ".inteiro", function () {
    $(this).keypress(somenteNumeros);
});