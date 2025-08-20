document.addEventListener("DOMContentLoaded", function () {
    $("#inputAnexos").fileinput({ language: "pt-BR", maxFileSize: 5120, maxFileCount: 5, allowedFileExtensions: obterExtensoesAnexo() });
    $("#CpfCnpj").mask("999.999.999-99");
    $("#Justificativa").ckeditor();
    var ETipoResponsavelDefesaFiscalizacao = Object.freeze({
        CAU: 388,
        CRBIO: 419,
        CRM: 420,
        CRMV: 418,
        CRQ: 417,
        CFT: 647,
        CRA: 654,
        MTE: 655,
        CFTA: 1054,
        EMPRESA_DO_SISTEMA: 389,
        PROFISSIONAL_DO_SISTEMA: 391
    });

    $("#ProfissionalPessoaID").select2({
        language: "pt-BR",
        placeholder: "Selecione um Profissional do Sistema",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "ProfissionalSistema/Select2QueryProfissionaisSistema",
            dataType: 'json',
            delay: 1500,
            data: function (params) { return { q: params.term, page: params.page }; },
            processResults: function (data) { return { results: data }; },
            cache: true
        }
    });
    $("#EmpresaPessoaID").select2({
        language: "pt-BR",
        placeholder: "Selecione uma Empresa do Sistema",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "EmpresaSistema/Select2QueryEmpresasSistema",
            dataType: 'json',
            delay: 1500,
            data: function (params) { return { q: params.term, page: params.page }; },
            processResults: function (data) { return { results: data }; },
            cache: true
        }
    });

    $(document).on("click", "#btnCarregarModalAdicionarArtRrt", function () {
        $("#modal").empty().load(contentRoot + "DefesaRecurso/CarregarModalAdicionarArtRrt",
            {
                TipoRegistroDefesaComunicadoFiscalizacaoValorID: $("#TipoRegistroValorID").select2("val"),
                ProfissionalPessoaID: $("#ProfissionalPessoaID").select2("val")
            }, function () { });
    });
    $(document).on("change", "#TipoRegistroValorID", function () {
        limparArtsRrts();

        if (!verificaValor(this.value)) {
            $("#NumeroRegistro").val("");
            $("#UFRegistroID").select2("val", "");
            $(".divNumeroRegistroUFRegistro").hide("slow");
            $("#ProfissionalPessoaID").select2("val", "");
            $("#divProfissionalPessoa").hide("slow");
            $("#EmpresaPessoaID").select2("val", "");
            $("#divEmpresaPessoa").hide("slow");
            $("#artsrrts").empty();
            $("#divArtsRrts").hide("slow");
            return;
        }

        if ((Number(ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA) !== Number(this.value) && Number(ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA) !== Number(this.value))) {
            $(".divNumeroRegistroUFRegistro").show("slow");
            $("#ProfissionalPessoaID").select2("val", "");
            $("#EmpresaPessoaID").select2("val", "");
            $("#divEmpresaPessoa, #divProfissionalPessoa").hide("slow");
        } else {
            $("#NumeroRegistro").val("");
            $("#UFRegistroID").select2("val", "");
            $(".divNumeroRegistroUFRegistro").hide("slow");

            if (Number(ETipoResponsavelDefesaFiscalizacao.EMPRESA_DO_SISTEMA) === Number(this.value)) {
                limparArtsRrts();
                $("#divArtsRrts").hide("slow");
                $("#divProfissionalPessoa").hide("slow");
                $("#divEmpresaPessoa").show("slow");

            } else {
                $("#divEmpresaPessoa").hide("slow");
                $("#divProfissionalPessoa").show("slow");
            }
        }

        if ((Number(ETipoResponsavelDefesaFiscalizacao.CAU) === Number(this.value) || Number(ETipoResponsavelDefesaFiscalizacao.PROFISSIONAL_DO_SISTEMA) === Number(this.value))) {

            if (Number(ETipoResponsavelDefesaFiscalizacao.CAU) === Number(this.value))
                $("#labelArtRrt").text("RRT's");
            else
                $("#labelArtRrt").text("ART's");

            $("#divArtsRrts").show("slow");
            return;
        } else {
            $("#artsrrts").empty();
            $("#divArtsRrts").hide("slow");
        }
    });
    $(document).on("change", "#ProfissionalPessoaID", function () {
        limparArtsRrts();
    });
    $(document).on("submit", "#frmAnexoApresentarDefesaRecurso", function (e) {
        e.preventDefault();
        var form = e.target;
        var formData = new FormData(form);
        $.ajax({
            url: form.action,
            method: form.method,
            processData: false,
            contentType: false,
            data: formData,
            success: function (data) {
                $("#divAnexosApresentarDefesaRecurso").empty().append(data);
                aplicarCSSModal();
            }
        });
    });
    $("input[type=submit]").bind("click", function () {
        $("#Justificativa").ckeditorGet().updateElement();
    });
    $(document).on("shown.bs.modal", "#modalAdicionarArtRrt", function () {
        if ($("#formPesquisaArt").length > 0) {
            rebindForm("#formPesquisaArt");
        }

        if ($("#formAdicionarArtRrt").length > 0) {
            rebindForm("#formAdicionarArtRrt");
        }
    });
});

function fecharModalAdicionarArtRrt() {
    $("#modalAdicionarArtRrt").modal("hide");
}
function limparArtsRrts() {
    $("#artsrrts").load(contentRoot + "DefesaRecurso/LimparArtsRrts", {}, function () { });
}