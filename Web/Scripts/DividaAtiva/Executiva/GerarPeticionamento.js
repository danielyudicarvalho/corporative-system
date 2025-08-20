(function ($, window, document) {
    $(document).on("change", "#OrgaoJulgadorID, .checkboxColaboradores", function () {
        var orgaoJulgadorID = $("#OrgaoJulgadorID").select2("val");
        var divBtnVisualizarPdfPeticionamento = $("#divBtnVisualizarPdfPeticionamento");
        var divPdfPeticionamento = $("#divPdfPeticionamento");

        if (verificaValor(orgaoJulgadorID) && $(".checkboxColaboradores").is(":checked")) {
            divBtnVisualizarPdfPeticionamento.show("slow");
            return;
        }

        divPdfPeticionamento.empty();
        divBtnVisualizarPdfPeticionamento.hide("slow");
    });
    $(document).on("click", "#btnVisualizarPdfPeticionamento", function () {
        $("#divPdfPeticionamento").load(window.contentRoot + "DividaAtivaExecutiva/VisualizarPdfPeticionamento", $("#frmGerarPeticionamento").serialize(), function () {
        });
    });
}(window.jQuery, window, document));