document.addEventListener("DOMContentLoaded", function (event) {
    $("#Cnpj").mask("99.999.999/9999-99");
    $("#Cep").mask("99.999-999");

    $(document).on("change", "#Cnpj", function () {
        if (verificaValor(this.value.replace(/\D/g, ''))) {
            $.get(contentRoot + "InstituicaoCampus/ObterPessoaJuridica", { cnpj: this.value.replace(/\D/g, '') }).success(function (data) {
                if (verificaValor(data.Nome)) {
                    $("#NomeInstituicao").val(data.Nome);
                    $("#EmailInstituicao").val(data.Email);
                }
                else {
                    $("#NomeInstituicao").val("");
                    $("#EmailInstituicao").val("");
                }
            });
        }
    });
    $(document).on("click", "#btnPesquisarCep", function () {
        var cep = $('#Cep').val();
        if (!verificaValor(cep.replace(/\d/g, ''))) {
            Mensagem({ texto: "Informe o CEP!", tipo: "erro", okbutton: false, dialog: false, divPai: "divenderecos" });
            return;
        }

        $('#btnLiberarCep').removeClass('hide');
        $('#Cep').prop('readonly', true);
        $("#btnPesquisarCep").prop("disabled", true);
        $('#btnSalvarEndereco').removeClass('hide');

        $('#divEndereco').load(contentRoot + "InstituicaoCampus/ObterEndereco", { 'cep': cep }, function () {
            $('#divEndereco').find("select").select2();

            $(document).on("change", "#UnidadeFederativaEnderecoID", function () {
                if (verificaValor(this.value))
                    CarregaMunicipio(this.value, null, "MunicipioEnderecoID");
                else
                    $("#MunicipioEnderecoID").empty().select2().select2("val", "");
            });
            $(document).on("click", "#btnLiberarCep", function () {
                LiberarCep();
            });

            var $form = $("#formAdicionarEndereco");
            $form.unbind();
            $form.data("validator", null);
            $.validator.unobtrusive.parse(document);
            $form.validate($form.data("unobtrusiveValidation").options);
        });
    });
    $(document).on('show.bs.modal', "#modalNovoCurso", function () {
        $("#resultadoModalCurso").empty();
    });
    $(document).on('show.bs.modal', "#modalNovoEndereco", function () {
        $("#divEndereco").empty();
    });
    $(document).on("change", "#UnidadeFederativaID", function () {
        if (verificaValor(this.value))
            CarregaMunicipio(this.value, null, "MunicipioID");
        else
            $("#MunicipioID").empty().select2().select2("val", "");
    });

    function LiberarCep() {
        $("#Cep").val("");
        $("#divEndereco").empty();
        $('#btnLiberarCep').addClass('hide');
        $('#btnSalvarEndereco').addClass('hide');
        $('#Cep').prop('readonly', false);
        $("#btnPesquisarCep").prop("disabled", false);
    }
    function CarregaMunicipio(unidadeFederativaID, municipioID, campo) {
        $.get(contentRoot + "Municipio/ObterPorUnidadeFederativaID", { unidadeFederativaID: unidadeFederativaID }).success(function (data) {
            $("#" + campo).empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", municipioID);
        });
    }
});