document.addEventListener("DOMContentLoaded", function () {
    $("#SolicitacaoID").select2({
        language: "pt-BR",
        
        placeholder: "Selecione a Solicitação informando CPF/CNPJ da Empresa Solicitante ou o Nº Protocolo",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "Solicitacao/Select2QuerySolicitacao",
            dataType: 'json',
            delay: 1500,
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

    $(document).on("change", "#SolicitacaoID, #SituacaoID, #TipoAnexoID", function () {
        var solicitacaoid = $("#SolicitacaoID").select2("val");

        if (verificaValor(solicitacaoid))
            CarregarDados(solicitacaoid);
    });
    $(document).on("change", "#SolicitacaoID", function () {
        CarregarTipoAnexo(this.value);
    });
    $(document).on("click", ".next, .previous", function () {
        if (!$(this).hasClass("disabled"))
            CarregarAnexo($("#SolicitacaoID").val(), $(this).attr("class")[0]);
    });
    $(document).on("keyup", document, function (event) {
        if (verificaValor($("#SolicitacaoID").val())) {
            //Direita
            if (event.keyCode === 39 && !$(".next").hasClass("disabled"))
                CarregarAnexo($("#SolicitacaoID").val(),"n");
                //Esquerda
            else if (event.keyCode === 37 && !$(".previous").hasClass("disabled"))
                CarregarAnexo($("#SolicitacaoID").val(),"p");
        }
    });
    $(document).on("keyup", "#Observacao", function () {
        var btn = $("#btnsalvarconferencia");
        var valido = $("#Valida").val().toLowerCase() === "true";

        if ((verificaValor(this.value) && !valido) || valido)
            btn.removeClass("hide");
        else
            btn.addClass("hide");
    });
    $(document).on("click", "#btnsalvarconferencia", function () {
        $("#SituacaoID", "#formSalvarConferenciaAnexo").val($("#SituacaoID").select2("val"));
        $("#TipoAnexoID", "#formSalvarConferenciaAnexo").val($("#TipoAnexoID").select2("val"));
        $("#formSalvarConferenciaAnexo").submit();
    });
    $(document).on("shown.bs.modal", "#modalsalvarconferencia", function () {
        var observacao = $("#Observacao").val();
        var valido = $("#Valida").val().toLowerCase() === "true";

        if ((verificaValor(observacao) && !valido) || valido)
            $("#btnsalvarconferencia").removeClass("hide");
        else
            $("#btnsalvarconferencia").addClass("hide");
    });

    if (verificaValor($("#SolicitacaoID").val()))
        CarregarTipoAnexo($("#SolicitacaoID").val());

    function CarregarAnexo(solicitacaoid, acao) {
        $("#divimagem").load(contentRoot + "Solicitacao/Anexo", { solicitacaoID: solicitacaoid, acao: acao, situacaoID: $("#SituacaoID").select2("val"), solicitacaoItemID: $("#SolicitacaoItemID").val(), tipoAnexoID: $("#TipoAnexoID").select2("val") }, function () { });
    }
    function CarregarDados(solicitacaoid) {
        if (verificaValor(solicitacaoid)) {
            $("#panelbodysolicitante").load(contentRoot + "Solicitacao/VisualizarDadosSolicitante", { id: solicitacaoid }, function () { });
            $("#cabecalhosolicitacao").load(contentRoot + "Solicitacao/ObterCabecalhoSolicitacao", { id: solicitacaoid }, function () { });
            CarregarAnexo(solicitacaoid, "");
        }
    }
    function CarregarTipoAnexo(solicitacaoid) {
        var tipoAnexo = $("#TipoAnexoID");
        var situacaoid = $("#SituacaoID").select2("val");

        if (verificaValor(solicitacaoid) && verificaValor(situacaoid)) {
            $.get(contentRoot + "Solicitacao/ObterAnexosConferenciaSolicitacao", { id: solicitacaoid, situacaoID: situacaoid }).success(function (data) {
                tipoAnexo.empty().select2({ data: data, allowClear: true, placeholder: "Selecione...", language: "pt-BR", theme: "bootstrap" }).select2("val", '', true);
            });
        }
        else
            tipoAnexo.empty().select2({ data: [], allowClear: true, placeholder: "Selecione...", language: "pt-BR", theme: "bootstrap" }).select2("val", '', true);
    }
});