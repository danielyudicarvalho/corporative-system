(function ($, window, document) {
    $(function () {
        CKEDITOR.config.height = "10em";
    });



    $(document).on('shown.bs.tab', function (e) {

        if (e.target.hash !== '#itens') return;       

            $.ajax({
                type: 'Post',
                url: contentRoot + "Reuniao/ConsultarItensVotacao",
                data: { Codigo: $("#Codigo").val(), ReuniaoVotacaoID: $("#ReuniaoVotacaoID").val() },
                success: function (data, textstatus) {
                    if (data != '') {
                        $("#dvItensVotacao").empty().append(data);                        
                    }
                }
            });            

    });

    $(document).on("shown.bs.collapse", ".divProcessosItemOuSubitem", function () {
        var divPanelBody = $(this).children();
        if (verificaValor(divPanelBody.text().trim())) return;

        $.get(window.contentRoot + "Reuniao/ObterProcessosParaVisualizacaoPorItemPaiID", { id: $("#Codigo").val(), reuniaoItemPaiID: divPanelBody.data("reuniaoitempaiid"), ultimaOrdem: 0 }).success(function (data) {
            var ul = "<div><ul class='itemvotacao-ul' id='ulSubitem" + divPanelBody.data("reuniaoitempaiid") + "'>";
            ul += data;
            ul += "</ul></div>";

            divPanelBody.html(ul);
            inicializarComponentes();
        });
    });
    $(".divProcessosItemOuSubitem > div").on("scroll", function () {
        if ($(this).scrollTop() + $(this).innerHeight() >= $(this)[0].scrollHeight && Boolean($("#CarregouTodosOsProcessoDoItem" + $(this).data("reuniaoitempaiid")).val()) !== true) {
            var ul = $("#ulSubitem" + $(this).data("reuniaoitempaiid"));

            $.get(window.contentRoot + "Reuniao/ObterProcessosParaVisualizacaoPorItemPaiID", { id: $("#Codigo").val(), reuniaoItemPaiID: $(this).data("reuniaoitempaiid"), ultimaOrdem: $(this).find("li:last").data("ordem") }).success(function (data) {
                ul.append(data);
                inicializarComponentes();
            });
        }
    });
    $(document).on("click", ".btnPresideReuniao, .btnParticiparVotacao, .btnRemoverParticipacao, #btnIniciarVerificarQuorum, .btnRemoverPedidoVistas, .btnRemoverOuReativarItemOuSubItem, .btnCancelarOpcao", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");
        var btnSubmit = $("#" + $(this).data("idbtnsubmit"));

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (result) btnSubmit.click();
        });
    });
    $(document).on("click", "#btnParticiparVotacaoTodos", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (!result) return;

            $(".btnParticiparVotacao").each(function () {
                if ($(this).data("ehefetivo") && !$(this).data("presidereuniao")) $("#" + $(this).data("idbtnsubmit")).click();
            });
        });
    });
    $(document).on("click", "#btnRemoverParticipacaoTodos", function () {
        if ($(this).hasClass("disabled")) return;

        var mensagemConfirmacao = $(this).data("mensagemconfirmacao");

        bootbox.confirm(mensagemConfirmacao, function (result) {
            if (!result) return;

            $(".btnRemoverParticipacao").each(function () {
                if (!$(this).data("presidereuniao")) $("#" + $(this).data("idbtnsubmit")).click();
            });
        });
    });
    $(document).on("click", "#btnConfirmarPresenca", function () {

        if ($(this).hasClass("disabled")) return;

        $("#Senha", "#frmConfirmar").val("");
        $("#Codigo", "#frmConfirmar").val($(this).data("id"));

        limparAlertDismissible();

        $("#confirmar-presenca-modal").modal("show");
    });
    $(document).on("click", "i[data-toggle='collapse']", function () {
        if (!$(this).hasClass("glyphicon-chevron-right")) return;

        if (!$(this).hasClass("collapsed"))
            $(this).addClass("rotacionar-90");
        else
            $(this).removeClass("rotacionar-90");
    });
    $(document).on("click", ".btnResumo", function () {
        if ($(this).hasClass("disabled")) return;
        $("#spResumo").html($(this).data("resumo"));

        $("#modal-resumo").modal("show");
    });
    $(document).on("click", "#btnAdicionarOpcao", function () {
        $("#Descricao", "#frmAdicionarOpcao").val("");
        limparAlertDismissible();
        $("#modalAdicionarOpcao").modal("show");
    });
}(window.jQuery, window, document));

function finalizarConfirmar(data) {
    $("#confirmar-presenca-modal").modal("hide");
    Mensagem({ title: data, tipo: "sucesso" });
}
function finalizarEditarItem() {
    $("#editar-item-modal").modal("hide");
}
function exibirModalPedirVistas() {
    $("#modalPedirVistas").find("select").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true });
    rebindForm("#frmPedirVistas");
    $("#modalPedirVistas").modal("show");
}
function finalizarPedirVistas() {
    $("#modalBodyPedirVistas").html("");
    $("#modalPedirVistas").modal("hide");
}
function onSuccessCarregarModalInserirItemSubitem() {
    $("#modalBodyInserirItemSubitem").find("select").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true });
    $("#Resumo", "#frmInserirItemSubitem").ckeditor();
    rebindForm("#frmInserirItemSubitem");

    limparAlertDismissible();
    $("#inserirItemSubitemModal").modal("show");
}
function finalizarInserirItemSubitem() {
    $("#inserirItemSubitemModal").modal("hide");
}
function onSuccessCarregarModalEditarItemSubitem() {
    $("#modalBodyEditarItemSubitem").find("select").select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true });
    $("#Resumo", "#frmEditarItemSubitem").ckeditor();
    rebindForm("#frmEditarItemSubitem");

    limparAlertDismissible();
    $("#editarItemSubitemModal").modal("show");
}
function finalizarEditarItemSubitem() {
    $("#editarItemSubitemModal").modal("hide");
}
function finalizarAdicionarOpcao() {
    $("#modalAdicionarOpcao").modal("hide");
}