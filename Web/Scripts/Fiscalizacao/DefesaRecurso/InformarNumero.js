nomeArquivoBanner = "Fiscalizacao/banner_comunicado.jpg";
nomeArquivoBannerMobile = "Fiscalizacao/banner_comunicado_mobile.jpg";

document.addEventListener("DOMContentLoaded", function () {
    $("#NumeroProtocolo").mask("9999/999999-9");

    $(document).on("blur", "#CpfCnpj", function() {
        if (verificaValor(this.value) && verificaValor(this.value.replace(/\D/g, ''))) {
            var valor = this.value.replace(/\D/g, '').toString();

            if (valor.length === 14) {
                $("#CpfCnpj").mask("99.999.999/9999-99");
                $("#CpfCnpj").val(valor);
            } else if (valor.length === 11) {
                $("#CpfCnpj").mask("999.999.999-99");
                $("#CpfCnpj").val(valor);
            }
        } else {
            $("#CpfCnpj").unmask("999.999.999-99");
            $("#CpfCnpj").unmask("99.999.999/9999-99");
            $("#CpfCnpj").val(this.value);
        }
    });
});

function error(erro) {
    window.error(erro);
    $("#btnNovaCaptcha").click();
}
function finalizar() {
    $("#btnNovaCaptcha").click();
}