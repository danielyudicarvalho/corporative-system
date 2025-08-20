document.addEventListener("DOMContentLoaded", function () {
    $("#Numero").mask("?9999999999999");
    $(".componenteAnexo").treed({ openedClass: "glyphicon-folder-open", closedClass: "glyphicon-folder-close" });

    $(document).on("click", "#btnSalvarRespostaDiligencia", function () {
        $("#DiligenciaRelatoResposta").ckeditorGet().updateElement();
        $("#frmSalvarRespostaDiligencia").submit();
    });
    $(document).on("shown.bs.modal", "#modalRelatar", function () {
        CKEDITOR.config.readOnly = false;

        $("#modalBodyRelatar").find("select").select2();

        if ($("#RelatoPessoaFisicaAtribuicao").length > 0)
            $("#RelatoPessoaFisicaAtribuicao").ckeditor();

        if ($("#RelatoPessoaFisica_Restricao").length > 0)
            $("#RelatoPessoaFisica_Restricao").ckeditor();

        if ($("#RelatoPessoaJuridica_RestricaoPJ").length > 0)
            $("#RelatoPessoaJuridica_RestricaoPJ").ckeditor();

        $("#DescricaoRelato").ckeditor();
        $("#Voto").ckeditor();
        $(".btn").tooltip();

        $("#infoGrauRisco").popover({
            html: true,
            placement: "rigth",
            container: "body",
            content: function () {
                return '<p>Baixo: <span class="badge">1</span></p><p>Médio: <span class="badge">2</span></p><p>Alto: <span class="badge">3</span></p><p>Muito Alto: <span class="badge">4</span></p>';
            }
        });

        var $form = $("#frmSalvarRelato");
        $form.unbind();
        $form.data("validator", null);
        $.validator.unobtrusive.parse(document);
        $form.validate($form.data("unobtrusiveValidation").options);
    });

    //arts
    $(document).on("shown.bs.modal", "#modalpesquisaart", function () {
        $('#btnLimparPesquisaART').click();
        atribuirValorProfissional();
    });
    $(document).on("click", ".btnSubstituirArtAposteriori", function () {
        var numeroart = $(this).data("numeroart");
        var processoid = $(this).data("processoid");

        bootbox.confirm("Deseja realmente substituir ART número " + numeroart + "?", function (result) {
            if (result) {
                $("#id", "#formSubstituirArtAposteriori").val(processoid);
                $("#numeroSubstituicao", "#formSubstituirArtAposteriori").val(numeroart);
                $("#resultadoPesquisaArtAposteriori").empty();
                //rebindForm("#formPesquisaArtAposteriori");
                //rebindForm("#formSubstituirArtAposteriori");
                $("#modalSubstituirArtAposteriori").modal("show");

                limparAlertDismissible();
            }
        });
    });
    $(document).on("change", "#CpfCnpjContratante", function () {
        if (verificaValor(this.value)) {
            this.value = this.value.replace(/\D/g, '');
            if (this.value.length == 11) {
                this.value = FormatarCpf(this.value);
            } else if (this.value.length == 14) {
                this.value = FormatarCnpj(this.value);
            }
        }
    });
    $(document).on("click", "#btnLimparPesquisaART", function () {
        $('#NumeroRegistroVistoProfissional').val('');
        $('#Numero').val('');
        $('#CpfCnpjContratante').val('');
        $('#DataCadastro').val('');
        $('#DataAtualizacao').val('');
        atribuirValorProfissional();
        $("#resultadoPesquisaArt").empty();
    });

    function atribuirValorProfissional() {
        $("#CpfProfissional").val($("#Solicitacao_Pessoa_CpfCnpj").val()).mask("999.999.999-99");
    }
    //arts

    //titulo
    $(document).on("click", ".btnSalvarTituloProfissional", function () {
        var responsaveisTecnicoProcessoPessoaJuridicaID = this.value;
        var tituloProfissionalID = $(".ResponsaveisTecnicoProcessoPessoaJuridicaTituloProfissionalID" + responsaveisTecnicoProcessoPessoaJuridicaID).select2("val");

        if (!verificaValor(tituloProfissionalID)) {
            Mensagem({ texto: "Informe o título!", tipo: "erro", okbutton: true, dialog: true });
            return;
        }

        $("#divInformacoesComplementaresResponsaveisTecnicos").load(contentRoot + "Processo/SalvarTituloResponsavelTecnicoExclusao", { id: responsaveisTecnicoProcessoPessoaJuridicaID, tituloProfissionalID: tituloProfissionalID }
            , function () {
                $("#divInformacoesComplementaresResponsaveisTecnicos").find("select").select2();
            });
    });
    $(".btnsubstituirtitulomodal").on('click', function () {
        var btn = this;
        bootbox.dialog({
            message: "Deseja realmente substituir esse título?",
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () {
                        $("#modalbodysubstituirtitulo").load(contentRoot + 'Processo/CarregarModalSubstituirTitulo', { id: $(btn).data("tituloprocessopessoafisicaid") }, function () {
                            configurarCamposTituloProfissional();
                        });
                    }
                }
            },
            cancel: {
                label: "Cancelar",
                className: "btn-default",
                callback: function () {
                    return;
                }
            }
        });
    });
    //titulo

    //responsavel técnico pj
    $("#btnAdicionarNovoResponsavelTecnicoExclusao").on('click', function () {
        $("#modalbodyresponsaveltecnicoexclusao").load(contentRoot + 'Processo/CarregarModalResponsavelTecnicoExclusao', { id: $("#ProcessoID").val() }, function () {
            $("input[name='ResponsavelIDExcluir'], #checkboxtodos").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });

            $(document).on("switchChange.bootstrapSwitch", "input[name='ResponsavelIDExcluir']", function () {
                $("#checkboxtodos").bootstrapSwitch("state", $("input[name='ResponsavelIDExcluir']").bootstrapSwitch("state"), true);
            });
            $(document).on("switchChange.bootstrapSwitch", "#checkboxtodos", function (event, state) {
                $("input[name='ResponsavelIDExcluir']").bootstrapSwitch("state", state, true);
            });
            $("#modalresponsaveltecnicoexclusao").modal("show");
        });
    });
    $(".btnsubstituirresponsaveltecnicomodal").on('click', function () {
        var btn = this;
        bootbox.dialog({
            message: "Deseja realmente substituir esse Responsável Técnico?",
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () {
                        $("#modalbodysubstituirresponsaveltecnico").load(
                            contentRoot + 'Processo/CarregarModalSubstituirResponsavelTecnico',
                            { id: $(btn).data("responsaveltecnicoprocessopessoajuridicaid") },
                            function () {
                                $("#modalbodyincluirresponsaveltecnico").empty();
                                $("#modalbodysubstituirresponsaveltecnico").find("select").select2();
                                configurarCamposModalResponsavelTecnico();
                                $("#modalsubstituirresponsaveltecnico").modal("show");
                            });
                    }
                },
                cancel: {
                    label: "Cancelar",
                    className: "btn-default",
                    callback: function () {
                        return;
                    }
                }
            }
        });
    });
    $("#btnLimparPesquisaART").on("click", function () {
        $("#resultadoPesquisa").empty();
        $("#Numero").val("");
    });
    $(document).on("click", ".btnvincularexcepcionalidade", function () {
        var profissionalID = $(this).data("profissionalid");
        var empresaID = $(this).data("empresaid");
        var responsaveltecnicoprocessopessoajuridicaid = $(this).data("responsaveltecnicoprocessopessoajuridicaid");

        $("#modalbdyinformacoesexcepcionalidade").load(contentRoot + "SolicitacaoPJ/ObterSolicitacaoesExcepcionalidade",
            {
                profissionalID: profissionalID,
                empresaID: empresaID,
                selecionada: $("#SolicitacaoExcepcionalidadeID", "#formVincularExcepcionalidade").val()
            }, function () {
                $("#ProcessoID", "#formVincularExcepcionalidade").val($("#ProcessoID").val());
                $("#ResponsavelTecnicoProcessoPessoaJuridicaID", "#formVincularExcepcionalidade").val(responsaveltecnicoprocessopessoajuridicaid);

                if ($("input[name='SolicitacaoExcepcionalidadeIDPesquisa']").length > 0) {
                    $("#informacoes-complementares-excepcionalidades-dialog-modal").modal("show");

                    $(document).on("click", "#btnSalvarVincularExcepcionalidade", function () {
                        $("#SolicitacaoExcepcionalidadeID", "#formVincularExcepcionalidade").val($("input[name='SolicitacaoExcepcionalidadeIDPesquisa']:checked").val());
                        $("#formVincularExcepcionalidade").submit();
                    });
                } else
                    $("#btnSalvarVincularExcepcionalidade").hide();
            });
    });
    $(document).on("click", "#btnsubstituirresponsaveltecnico", function () {
        $("#NumeroArt").val($("input[name='NumeroArtPesquisa']:checked").val());
        if ($("#VincularSolicitacaoExcepcionalidade").length > 0)
            $("#SolicitacaoExcepcionalidadeID").val($("input[name='SolicitacaoExcepcionalidadeIDPesquisa']:checked").val());

        $("#formSubstituirResponsavelTecnico").submit();
    });
    $(document).on("click", "#btnsalvarresponsaveltecnico", function () {
        $("#NumeroArt").val($("input[name='NumeroArtPesquisa']:checked").val());
        if ($("#VincularSolicitacaoExcepcionalidade").length > 0)
            $("#SolicitacaoExcepcionalidadeID").val($("input[name='SolicitacaoExcepcionalidadeIDPesquisa']:checked").val());

        $("#formIncluirResponsavelTecnico").submit();
    });
    $("#btnAdicionarNovoResponsavelTecnico").on('click', function () {
        $("#modalbodyincluirresponsaveltecnico").load(contentRoot + 'Processo/CarregarModalResponsavelTecnico', { id: $("#ProcessoID").val() }, function () {
            $("#modalbodysubstituirresponsaveltecnico").empty();
            $("#modalbodyincluirresponsaveltecnico").find("select").select2();
            configurarCamposModalResponsavelTecnico();
            $("#modaladicionarresponsaveltecnico").modal("show");
        });
    });

    function configurarCamposModalResponsavelTecnico() {
        var EServicoPJ = Object.freeze({
            Registro_de_Pessoa_Jurídica: 390,
            Visto_para_Licitação: 453,
            Visto_para_Execução_de_Obras_ou_Serviços: 454,
            Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial: 449,
            Renovação_de_Registro_Empresa_Especial: 456
        });
        var EVinculoEmpregaticio = Object.freeze({
            SÓCIO: 235,
            EMPREGADO: 236
        });
        var ETipoEmpresaValor = Object.freeze({
            Empresa_Especial_no_Sistema_CREA__CONFEA: 157
        });

        var url = $("#TipoEmpresaValorID").val() == ETipoEmpresaValor.Empresa_Especial_no_Sistema_CREA__CONFEA || ($("#ServicoID").val() == EServicoPJ.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial || $("#ServicoID").val() == EServicoPJ.Renovação_de_Registro_Empresa_Especial) ?
            contentRoot + "SolicitacaoPJ/Select2QueryProfissionalSistemaEmpresaEspecial" : contentRoot + "SolicitacaoPJ/Select2QueryProfissionalSistema";

        $("#ProfissionalSistemaID").select2({
            language: "pt-BR",

            placeholder: "Selecione o Profissional de Sistema",
            allowClear: true,
            minimumInputLength: 3,
            ajax: {
                url: url,
                dataType: 'json',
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
        $("#ProlaboreRemuneracao").maskMoney(window.configMaskMoney);
        $("#ProlaboreRemuneracao").keyup().blur();
        $("#ConstaComoResponsavelNaCertidao").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });

        $(document).on("change", "#ProfissionalSistemaID", function () {
            $("#TituloProfissionalID").select2("val", "");
            if (verificaValor(this.value))
                MontaListaTitulosECarregarEnderecos(this.value, false);
            else {
                var div = $(".divenderecoprofissional");
                div.empty();
                div.hide();
                $("#TituloProfissionalID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: [] });
            }
        });
        $(document).on("change", "#TituloProfissionalID , #FormaContratacaoValorID, #FormaContratacaoEmpresaEspecialValorID, #CargaHorariaTrabalhoDiaria, #VinculoEmpregaticioValorID", function () {
            //TFS 3115
            //calcularRemuneracao();
        });
        $(document).on("click", "#btnPesquisarArt", function () {
            PesquisarArt();
        });
        $(document).on("switchChange.bootstrapSwitch", "#VincularSolicitacaoExcepcionalidade", function (event, state) {
            $("#resultadoPesquisaSolicitacaoExcepcionalidade").empty();

            if (state)
                PesquisarSolicitacaoesExcepcionalidade();
        });

        if (verificaValor($("#ProfissionalSistemaID").val())) {
            //PesquisarArt($("#NumeroArt").val());
            MontaListaTitulosECarregarEnderecos($("#ProfissionalSistemaID").val(), true);
        }

        if ($("#VincularSolicitacaoExcepcionalidade").length > 0) {
            $("#VincularSolicitacaoExcepcionalidade").bootstrapSwitch({ size: "mini", onText: "SIM", offText: "NÃO" });
            if ($("#VincularSolicitacaoExcepcionalidade").bootstrapSwitch("state"))
                PesquisarSolicitacaoesExcepcionalidade();
        }

        function MontaListaTitulosECarregarEnderecos(profissionalid, edicao) {
            if (verificaValor(profissionalid)) {
                var url = $("#TipoEmpresaValorID").val() == ETipoEmpresaValor.Empresa_Especial_no_Sistema_CREA__CONFEA || ($("#ServicoID").val() == EServicoPJ.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial || $("#ServicoID").val() == EServicoPJ.Renovação_de_Registro_Empresa_Especial) ?
                    contentRoot + "SolicitacaoPJ/TitulosProfissionalEmpresaEspecial" : contentRoot + "SolicitacaoPJ/TitulosProfissional";
                $.get(url, { profissionalID: profissionalid, tituloProfissionalID: $("#TituloProfissionalID").val() }).success(function (data) {
                    $("#TituloProfissionalID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: data });
                    if (!edicao) {
                        $("#TituloProfissionalID").select2("val", $("#TituloProfissionalID").val());
                        if (data.length == 1)
                            $("#TituloProfissionalID").select2("val", data[0].id);
                    }
                });
                $(".divenderecoprofissional").load(contentRoot + "SolicitacaoPJ/ObterEnderecoProfissional", { id: profissionalid }, function () { $(".divenderecoprofissional").show("slow"); });
            } else {
                $(".divenderecoprofissional").empty().hide("slow");
                $("#TituloProfissionalID").empty().select2({ language: "pt-BR", placeholder: "Selecione...", allowClear: true, data: [] });
            }
        }
        function PesquisarArt(numeroArt) {
            var numero = verificaValor(numeroArt) ? numeroArt : $("#Numero").val();
            $("#resultadoPesquisa").load(contentRoot + "MontagemProcesso/PesquisaArtCargoFuncao",
                {
                    ContratanteID: $("#EmpresaSolicitanteID").val(),
                    ProfissionalID: $("#ProfissionalSistemaID").val(),
                    Numero: numero
                }, function () { });
        }
        function PesquisarSolicitacaoesExcepcionalidade() {
            $("#resultadoPesquisaSolicitacaoExcepcionalidade").load(contentRoot + "SolicitacaoPJ/ObterSolicitacaoesExcepcionalidade",
                {
                    profissionalID: $("#ProfissionalSistemaID").val(),
                    empresaID: $("#EmpresaSolicitanteID").val(),
                    selecionada: $('#SolicitacaoExcepcionalidadeID').val()
                }, function () {
                    if ($("input[name='SolicitacaoExcepcionalidadeIDPesquisa']").length === 0)
                        $("#VincularSolicitacaoExcepcionalidade").bootstrapSwitch("state", false, true);
                });
        }
        function calcularRemuneracao() {
            var tituloProfissional = $("#TituloProfissionalID").val();
            var formaContratacao = $("#FormaContratacaoValorID").length > 0 ? $("#FormaContratacaoValorID").select2("val") : $("#FormaContratacaoEmpresaEspecialValorID").select2("val");
            var qtdHorasDiarias = $("#CargaHorariaTrabalhoDiaria").val();
            var remuneracao = $("#ProlaboreRemuneracao");
            var vinculoEmpregaticio = $("#VinculoEmpregaticioValorID").select2("val");

            if (vinculoEmpregaticio != EVinculoEmpregaticio.SÓCIO && verificaValor(tituloProfissional) && verificaValor(formaContratacao) && verificaValor(qtdHorasDiarias)) {
                $.get(contentRoot + "SolicitacaoPJ/CalcularRemuneracao", { tituloProfissional: tituloProfissional, formaContratacao: formaContratacao, qtdHorasDiarias: qtdHorasDiarias }).success(function (data) {
                    if (data.EhValido)
                        remuneracao.val(Number(data.Remuneracao).toFixed(2)).focus();
                    else
                        Mensagem({ texto: data.Mensagem, tipo: "erro", okbutton: false, dialog: false });
                });
            } else
                remuneracao.val(0);
        }
    }
    //responsavel técnico pj

    //responsabilidade técnica pf
    $(".btnSubstituirArtResponsabilidadeTecnica").on('click', function () {
        var processopfexclusaoresponsabilidadeid = $(this).data("processopfexclusaoresponsabilidadeid");
        var processoid = $(this).data("processoid");

        bootbox.dialog({
            message: "Deseja realmente substituir a ART?",
            buttons: {
                success: {
                    label: "OK",
                    className: "btn-primary",
                    callback: function () {
                        $("#SolicitacaoID", "#formSubstituirArtExclusaoResponsabilidadeTecnica").val(processoid);
                        $("#ProcessoPFExclusaoResponsabilidadeID", "#formSubstituirArtExclusaoResponsabilidadeTecnica").val(processopfexclusaoresponsabilidadeid);
                        $("#modalpesquisaart").modal("show");
                    }
                },
                cancel: {
                    label: "Cancelar",
                    className: "btn-default",
                    callback: function () {
                        return;
                    }
                }
            }
        });
    });
    $(document).on("hide.bs.modal", "#modalpesquisaart", function () {
        $("#resultadoPesquisaArt").empty();
        $("#formPesquisaArt").get(0).reset();
    });
    $(document).on("click", ".btnSelecionarArt", function () {
        $("#NumeroART", "#formSubstituirArtExclusaoResponsabilidadeTecnica").val($(this).data("numeroart"));
        $("#formSubstituirArtExclusaoResponsabilidadeTecnica").submit();
    });
    //responsabilidade técnica pf
});

function onSucessResponsavelTecnicoExcluir() {
    $('#modalresponsaveltecnicoexclusao').modal('hide');
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessSubstituirResponsavelTecnico() {
    $('#modalsubstituirresponsaveltecnico').modal('hide');
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessAdicionarResponsavelTecnico() {
    $('#modaladicionarresponsaveltecnico').modal('hide');
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessSubstituirArt() {
    $('#modalSubstituirArtAposteriori').modal('hide');
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessExcluirArt() {
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessAdicionarArt() {
    $('#modalpesquisaart').modal('hide');
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessSubstituirTitulo() {
    $('#modalsubstituirtitulo').modal('hide');
    $(".btn").tooltip();
    inicializarComponentes();
}
function configurarCamposTituloProfissional() {
    $("#modalbodysubstituirtitulo").find("select").select2();
    configurarCalendario($("#DataColacaoConclusao"));

    $("#InstituicaoCampusID").select2({
        language: "pt-BR",

        placeholder: "Pesquisar por Nome da Instituição",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "InstituicaoCampus/Select2QueryInstituicaoCampus",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    q: params.term,
                    page: params.page
                };
            },
            processResults: function (data, page) {
                if (data.length == 0)
                    $("#divbtnnovainstituicao").show("slow");
                else
                    $("#divbtnnovainstituicao").hide("slow");

                return {
                    results: data
                };
            },
            cache: true
        }
    });
    $("#CursoID").select2({
        language: "pt-BR",

        placeholder: "Pesquisar por Nome de Curso",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "Curso/Select2QueryCursoInstituicaoCampus",
            dataType: 'json',
            delay: 500,
            data: function (params) {
                return {
                    nomeCurso: params.term,
                    instituicaoCampusID: $('#InstituicaoCampusID').val() == '' ? 0 : $('#InstituicaoCampusID').val()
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
    $("#TituloProfissionalID").select2({
        language: "pt-BR",

        placeholder: "Pesquisar por Título",
        allowClear: true,
        minimumInputLength: 3,
        ajax: {
            url: contentRoot + "TituloProfissional/Select2QueryTituloProfissional",
            dataType: 'json',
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

    $(document).on("change", "#InstituicaoCampusID", function () {
        if ($(this).val() == '')
            $("#CursoID").prop("disabled", true);
        else
            $("#CursoID").prop("disabled", false);

        $("#CursoID").select2('val', '');
    });
    $(document).on("click", "#btnnovainstituicao", function () {
        window.open(contentRoot + "InstituicaoCampus/Inserir", "_target");
    });

    $("#modalsubstituirtitulo").modal("show");
}
function onSucessSubstituirArtExclusaoResponsabilidadeTecnica() {
    $("#modalpesquisaart").modal("hide");
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessSalvarRelato() {
    $("#modalRelatar").modal("hide");
    $(".btn").tooltip();
    inicializarComponentes();
}
function onSucessSalvarRespostaDiligencia() {
    $("#modalResponderDiligencia").modal("hide");
    $(".btn").tooltip();
    inicializarComponentes();
}