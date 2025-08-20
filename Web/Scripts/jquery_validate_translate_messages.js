(function ($) {
    $.extend($.validator.messages, {
        required: "Este campo é obrigatório.",
        remote: "Corrija este campo.",
        email: "Digite um endereço de e-mail válido.",
        url: "Por favor insira um URL válido.",
        date: "Por favor insira uma data válida.",
        dateISO: "Por favor insira uma data válida(ISO).",
        number: "Por favor insira um número válido.",
        digits: "Por favor digite apenas dígitos.",
        creditcard: "Por favor insira um número de cartão de crédito válido.",
        equalTo: "Por favor digite o mesmo valor novamente.",
        accept: "Por favor insira um valor com uma extensão válida.",
        maxlength: $.validator.format("Por favor não insira mais do que {0} caracteres."),
        minlength: $.validator.format("Por favor insira pelo menos {0} caracteres."),
        rangelength: $.validator.format("Por favor insira um valor entre {0} e {1} caracteres longos."),
        range: $.validator.format("Por favor insira um valor entre {0} e {1}."),
        max: $.validator.format("Por favor insira um valor menor ou igual a {0}."),
        min: $.validator.format("Por favor insira um valor maior ou igual a {0}.")
    });
}(jQuery));