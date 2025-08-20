$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(Globalize.parseFloat(value));
};
$.extend(jQuery.validator.methods, {
    range: function (value, element, param) {
        var val = $.global.parseFloat(value);
        return this.optional(element) || val >= param[0] && val <= param[1];
    }
});

(function ($, window, document) {

    $(function () {
        Globalize.culture("pt-BR");
        $("#CepContratante, #CepObra").mask("99.999-999");
        $("#CpfProfissionalSistema").mask("999.999.999-99");
        $("#CnpjEmpresaContratada").mask("99.999.999/9999-99");
        $("#ValorPago, #ValorContrato").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 2, thousandsSeparator: ".", centsSeparator: "," });
        $("#AreaTotal").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 4, thousandsSeparator: "", centsSeparator: "," });

        formatarCpfCnpjContratanteOuProprietario($("#CpfCnpjContratante"));
        formatarCpfCnpjContratanteOuProprietario($("#CpfCnpjProprietario"));
    });

    $(document).on("change", "#CpfProfissionalSistema", function () {
        var nomeProfissionalSistema = $("#nomeProfissionalSistema");
        var profissionalID = $("#ProfissionalID");
        var tituloProfissionalSistema = $("#TituloProfissionalSistema");

        if (!verificaValor(this.value)) {
            nomeProfissionalSistema.text("");
            profissionalID.val("");
            tituloProfissionalSistema.empty();
            tituloProfissionalSistema.select2();
            tituloProfissionalSistema.prop("disabled", true);
            tituloProfissionalSistema.select2("val", "");
            return;
        }

        $.get(window.contentRoot + "ArtSistemaLegado/ObterDadosProfissionalPorCpf", { cpf: this.value }).success(function (data) {
            if (!verificaValor(data)) {
                nomeProfissionalSistema.text("");
                profissionalID.val("");
                tituloProfissionalSistema.prop("disabled", true);
                tituloProfissionalSistema.empty();
                tituloProfissionalSistema.select2().select2("val", "");
                bootbox.alert("Não foi encontrado profissional do sistema no cadastrado no sistema legado!");
                return;
            }

            nomeProfissionalSistema.text(data.Descricao);
            profissionalID.val(data.ProfissionalID);
            tituloProfissionalSistema.prop("disabled", false);
            tituloProfissionalSistema.empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data.Titulos }).select2("val", "");
        });
    });
    $(document).on("change", "#CnpjEmpresaContratada", function () {
        var nomeRazaoSocialEmpresaSistema = $("#nomeRazaoSocialEmpresaSistema");
        var empresaID = $("#EmpresaID");

        if (!verificaValor(this.value)) {
            nomeRazaoSocialEmpresaSistema.text("");
            empresaID.val("");
            return;
        }

        $.get(window.contentRoot + "ArtSistemaLegado/ObterDadosEmpresaPorCnpj", { cnpj: this.value }).success(function (data) {
            if (!verificaValor(data)) {
                nomeRazaoSocialEmpresaSistema.text("");
                empresaID.val("");
                bootbox.alert("Não foi encontrada empresa do sistema no cadastrado no sistema legado!");
                return;
            }

            nomeRazaoSocialEmpresaSistema.text(data.Descricao);
            empresaID.val(data.EmpresaID);
        });
    });
    $(document).on("change", "#UfContratante", function () {
        obterMunicipiosPorUF(this.value, $("#CidadeContratante"));
    });
    $(document).on("change", "#UfEnderecoObra", function () {
        obterMunicipiosPorUF(this.value, $("#CidadeEnderecoObra"));
    });
    $(document).on("click", ".btnExcluirAtividadeTecnica", function () {
        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("btnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
    $(document).on("click", "#btnAdicionarAtividadeTecnica", function () {
        var divModalBodyAdicionarAtividadeTecnica = $("#divModalBodyAdicionarAtividadeTecnica");
        limparAlertDismissible();

        divModalBodyAdicionarAtividadeTecnica.load(window.contentRoot + "ArtSistemaLegado/CarregarModalAdicionarAtividadeTecnica", null, function () {
            divModalBodyAdicionarAtividadeTecnica.find("select").select2();
            $("#Quantidade", "#formModalAdicionarAtividadeTecnica").priceFormat({ allowNegative: false, prefix: "", suffix: "", limit: 14, centsLimit: 4, thousandsSeparator: "", centsSeparator: "," });
            rebindForm("#formModalAdicionarAtividadeTecnica");
            $("#adicionarAtividadeTecnicaModal").modal("show");
        });
    });
    $(document).on("change", "#Atividade, #Codigo, #Nivel, #Unidade", function () {
        var descricao = $("#" + (this.id === "Atividade" ? "DescricaoAtividade" : this.id === "Codigo" ? "Classificacao" : this.id === "Nivel" ? "DescricaoNivel" : "DescricaoUnidade"));

        if (!verificaValor(this.value))
            descricao.val("");
        else
            descricao.val($(this).select2("data")[0].text.replace(this.value + " - ", ""));
    });
    $(document).on("change", "#CepContratante", function () {
        $.get(window.contentRoot + "Endereco/ObterEnderecoPorCep", { cep: this.value }).success(function (data) {
            var logradouro = $("#EnderecoContratante");
            var bairro = $("#BairroContratante");
            var cidade = $("#CidadeContratante");

            if (data.EhValido) {
                logradouro.val(data.Logradouro);
                bairro.val(data.Bairro);
                carregarMunicipioCampoGrandeEndereco(cidade, data.MunicipioNome);
            } else {
                logradouro.val("");
                bairro.val("");
                carregarMunicipioCampoGrandeEndereco(cidade, "");
            }
        });
    });
    $(document).on("change", "#CepObra", function () {
        $.get(window.contentRoot + "Endereco/ObterEnderecoPorCep", { cep: this.value }).success(function (data) {
            var logradouro = $("#LogradouroObra");
            var bairro = $("#BairroObra");
            var cidade = $("#CidadeEnderecoObra");

            if (data.EhValido) {
                logradouro.val(data.Logradouro);
                bairro.val(data.Bairro);
                carregarMunicipioCampoGrandeEndereco(cidade, data.MunicipioNome);
            } else {
                logradouro.val("");
                bairro.val("");
                carregarMunicipioCampoGrandeEndereco(cidade, "");
            }
        });
    });
    $(document).on("click", "#btnSalvarInserirArtSistemaLegado", function () {
        if (!validarCamposObrigatorios()) return;

        $("#formInserirArtSistemaLegado").submit();
    });
    $(document).on("click", "#btnSalvarEditarArtSistemaLegado", function () {
        if (!validarCamposObrigatorios()) return;

        $("#formEditarArtSistemaLegado").submit();
    });
}(window.jQuery, window, document));

function validarCamposObrigatorios() {
    var mensagemErro = "";

    if ($("#ArtID").val() == 0 && !verificaValor($("#NumeroArt").val()))
        mensagemErro += "Obrigatório informar o número da ART!<br>";

    if (!verificaValor($("#ProfissionalID").val()))
        mensagemErro += "Obrigatório informar um profissional do cadastro do sistema legado!<br>";

    if (!verificaValor($("#SituacaoAtual").select2("val")))
        mensagemErro += "Obrigatório informar a situação!<br>";

    if (!verificaValor($("#TipoArt").select2("val")))
        mensagemErro += "Obrigatório informar o tipo!<br>";

    if (!verificaValor($("#TipoRegistro").select2("val")))
        mensagemErro += "Obrigatório informar o tipo do registro!<br>";

    if (!verificaValor($("#ModeloArt").select2("val")))
        mensagemErro += "Obrigatório informar o modelo!<br>";

    if (!verificaValor($("#Sistema").select2("val")))
        mensagemErro += "Obrigatório informar o sistema!<br>";

    if (verificaValor($("#UfEnderecoObra").select2("val")) && !verificaValor($("#CidadeEnderecoObra").select2("val")))
        mensagemErro += "Obrigatório informar cidade da obra/serviço quando a uf for selecionada!<br>";

    if (verificaValor($("#UfContratante").select2("val")) && !verificaValor($("#CidadeContratante").select2("val")))
        mensagemErro += "Obrigatório informar cidade do contratante quando a uf for selecionada!<br>";

    if (!verificaValor(mensagemErro)) return true;

    Mensagem({ texto: mensagemErro, dialog: false, okbutton: false, tipo: "erro" });
    return false;
}
function obterMunicipiosPorUF(uf, select) {
    select.empty();
    select.prop("disabled", true);
    select.select2();

    if (!verificaValor(uf)) return;

    $.get(window.contentRoot + "ArtSistemaLegado/ObterMunicipiosPorUF", { uf: uf }).success(function (data) {
        select.prop("disabled", false);
        select.select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data }).select2("val", "");
    });
}
function formatarCpfCnpjContratanteOuProprietario(input) {
    if (!verificaValor(input.val())) return;

    var cpfCnpj = apenasNumeros(input.val());
    if (cpfCnpj.length !== 11 && cpfCnpj.length !== 14) return;

    input.val(FormatarCpfCnpj(input.val()));
}
function finalizarAdicionarAtividadeTecnica() {
    $("#divModalBodyAdicionarAtividadeTecnica").empty();
    $("#adicionarAtividadeTecnicaModal").modal("hide");
}
function carregarMunicipioCampoGrandeEndereco(cidade, municipioPesquisaCep) {
    if (municipioPesquisaCep !== "Campo Grande") return;

    cidade.val(1);//Campo Grande - 1 - Sistema Legado
    cidade.trigger("change");
}