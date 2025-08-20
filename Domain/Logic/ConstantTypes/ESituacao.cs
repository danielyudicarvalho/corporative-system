// /*************************************************************
//  *eCrea
//  *************************************************************
//  *
//  * 
//  * Sistema 
//  * All rights reserved ©. 
//  * 
//  * Criado por: João
// *  Data da criação: 10/09/2015
//  * Modificado por: 
//  * Data da modificação: 
//  * Observação: 
//  * ***********************************************************
// */

namespace Domain.Logic.ConstantTypes
{
    public enum ESituacao
    {
        AGUARDANDO_ASSINATURA = 519,
        AGUARDANDO_APROVAÇÃO = 62,
        AGUARDANDO_FORNECEDOR = 63,
        AGUARDANDO_RESPOSTA = 61,
        ATIVO = 21,
        CANCELADO = 23,
        EM_ANDAMENTO = 64,
        ENCERRADA = 65,
        ENCERRADA_POR_FALTA_DE_INTERAÇÃO = 66,
        ENCERRADA_SEM_SOLUÇÃO_DO_PROBLEMA = 67,
        INATIVO = 22,
        PENDENTE = 24,
        TRANSFERIDA = 68,
        UTILIZADO = 60,
        NÃO_AUTORIZADO = 116,
        AUTORIZADO = 115,
        CONCLUÍDA = 117,
        EXCLUÍDO = 118,
        GERADO = 143,
        ARQUIVADO = 144,
        PARCIALMENTE_ARQUIVADO = 145,
        NAI_GERADO = 146,
        AGUARDANDO_PAGAMENTO = 147,
        PRÉ_CADASTRO = 213,
        AGUARDANDO_DOCUMENTAÇÃO = 120,
        DOCUMENTO_NÃO_CONFERE = 239,
        FINALIZADO = 240,
        SUBSTITUÍDO = 263,
        BAIXADO_AUTOMÁTICO = 264,
        BAIXADO_MANUAL = 265,
        DOCUMENTAÇÃO_RECEBIDA = 266,
        DOCUMENTO_CONFIRMADO = 268,
        EM_ANÁLISE = 275,
        DEFERIDO = 277,
        INDEFERIDO = 278,
        DILIGÊNCIA = 279,
        AGUARDANDO_PARECER_DA_INSTÂNCIA = 280,
        PAGO = 283,
        DILIGÊNCIA_EXTERNA = 301,
        DILIGÊNCIA_INTERNA = 302,
        COLOCAR_EM_VOTAÇÃO_NA_CÂMARA = 303,
        DEFINIR_UM_NOVO_RELATOR = 304,
        AGUARDANDO_DISTRIBUIÇÃO = 314,
        DISTRIBUÍDO = 315,
        AGUARDANDO_RELATO = 316,
        RELATO_TRANSFERIDO = 317,
        RELATANDO = 318,
        RELATADO = 319,
        AGUARDANDO_RESPOSTA_DILIGÊNCIA = 320,
        DILIGÊNCIA_RESPONDIDA = 321,
        AGUARDANDO_APROVAÇÃO_DA_CÂMARA = 322,
        APROVAÇÃO_DA_CÂMARA_REALIZADA = 323,
        AGUARDANDO_APROVAÇÃO_AD_REFERENDUM = 324,
        APROVAÇÃO_AD_REFERENDUM_REALIZADA = 325,
        RELATO_FINALIZADO = 326,
        PEDIDO_VISTAS = 327,
        BAIXADA = 328,
        AGUARDANDO_APROVAÇÃO_DO_PLENÁRIO = 338,
        APROVAÇÃO_DO_PLENÁRIO_REALIZADA = 339,
        AGUARDANDO_APROVAÇÃO_DE_OUTRAS_CÂMARAS = 340,
        NULA = 345,
        TRAMITADO = 368,
        AGUARDANDO_TRÂMITE = 376,
        PRORROGADO = 400,
        ARQUIVADO_AUTOMATICAMENTE = 465,
        AGUARDANDO_APROVAÇÃO_DA_DEFESA = 466,
        AUTO_DE_INFRAÇÃO_GERADO = 467,
        ENVIADO_POR_E___MAIL = 468,
        POSTADO = 469,
        LIDO_POR_E___MAIL = 470,
        LIDO_NO_ECREA = 471,
        INFORMADO_IDENTIFICAÇÃO_AR = 405,
        ENVIADO_AOS_CORREIOS = 406,
        RECEBIDO_AR = 498,
        DEVOLVIDO_COM_MOTIVO = 499,
        REGULARIZADO = 500,
        DEFESA_APRESENTADA = 501,
        GERAR_PROCESSO = 502,
        NÃO_POSTADO = 503,
        BAIXADO_PELO_CONFEA = 513,
        BAIXADO_POR_SOLICITAÇÃO = 514,
        BAIXADO_PELO_SISTEMA_LEGADO = 531,
        AGUARDANDO_INCLUSÃO = 554,
        AGUARDANDO_ALTERAÇÃO = 555,
        AGUARDANDO_CANCELAMENTO = 556,
        ALTERADO = 557,
        INTERROMPIDO = 546,
        ANEXADO = 572,
        RECURSO_APRESENTADO = 590,
        JULGADO = 591,
        PROCESSO_GERADO = 592,
        AGUARDANDO_DECISÃO = 593,
        APRESENTAR_RECURSO = 594,
        EM_PAGAMENTO = 595,
        DÍVIDA_ATIVA = 596,
        PRESCRITO = 597,
        REANÁLISE = 598,
        PUBLICADO_EM_DIÁRIO_OFICIAL = 599,
        ENCAMINHAR_PARA_DÍVIDA_ATIVA = 605,
        AGUARDANDO_SOLICITAR_ASSINATURA = 619,
        AGUARDANDO_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA = 620,
        AGUARDANDO_CORREÇÃO = 638,
        AGUARDANDO_PUBLICAÇÃO = 637,
        AGUARDANDO_TESTE = 634,
        CONSULTA_DE_INFORMAÇÃO = 641,
        CORRIGIDO_PELO_ECREA = 653,
        EM_TESTE = 635,
        NÃO_ATENDIDO = 659,
        PUBLICADO = 639,
        SCRIPT_DE_CORREÇÃO = 640,
        TESTADO = 636,
        PROCESSADA = 644,
        AGUARDANDO_PROCESSAMENTO = 645,
        ERRO_DE_VALIDAÇÃO = 646,
        CDA_GERADA = 676,
        CADIN = 678,
        CARTA_DE_COBRANÇA_GERADA = 679,
        EM_PROTESTO = 680,
        EXECUÇÃO_FISCAL = 683,
        AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL = 682,
        AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO = 696,
        ASSINADO = 699,
        EM_DÍVIDA_ATIVA = 700,
        CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA = 702,
        DEVOLVIDO_PELA_DÍVIDA_ATIVA = 708,
        AGUARDANDO_DATA_DO_PROTESTO = 711,
        PAGO_EM_CARTÓRIO = 714,
        AGUARDANDO_PRAZO_CADIN = 715,
        BAIXADO_POR_RETORNO_ONLINE = 719,
        AGUARDANDO_ASSINATURA_DA_CDA = 716,
        RESCINDIDO = 722,
        DECLARAR___SE_IMPEDIDO = 735,
        NULIDADE = 736,
        PARCELADO = 746,
        DESATUALIZADA = 747,
        CONTRAPROVA = 748,
        EM_RECUPERAÇÃO_DE_CRÉDITO = 762,
        INADIMPLENTE = 763,
        IMPEDIMENTO_OU_SUSPEIÇÃO = 766,
        AGENDAR = 780,
        AGENDADO = 781,
        PAGO_EM_JUÍZO = 799,
        DEVOLVIDO_APÓS_ENTREGA = 812,
        AGUARDANDO_COTAÇÃO = 877,
        AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA = 878,
        REJEITADA = 879,
        BLOQUEADA = 883,
        AGUARDANDO_AUTORIZAÇÃO = 884,
        EMBARGADO = 894,
        AGUARDANDO_PRESTAÇÃO_DE_CONTAS = 892,
        AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS = 895,
        PRESTAÇÃO_DE_CONTAS_REJEITADA = 896,
        PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES = 898,
        DEVOLUÇÃO_DE_VALORES = 899,
        AGUARDANDO_SELECIONAR_PASSAGEM = 908,
        PASSAGEM_EMITIDA = 907,
        AGUARDANDO_ANÁLISE_DA_PASSAGEM = 909,
        RESERVAR_PASSAGEM = 910,
        PASSAGEM_RESERVADA = 911,
        PASSAGEM_ANALISADA = 912,
        SOLICITAR_AUTORIZAÇÃO = 913,
        COTAÇÃO_ENCERRADA = 914,
        CORREÇÃO_DO_PEDIDO_DE_DIÁRIA = 915,
        AGUARDANDO_ANÁLISE = 924,
        CORREÇÃO_RELATÓRIO = 932,
        MULTA_QUITADA = 945,
        AGUARDANDO_EMPENHO = 952,
        AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO = 955,
        AGUARDANDO_CONFIRMAÇÃO = 977,
        AGUARDANDO_INSTRUÇÃO = 985,
        AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO = 989,
        LICENCIADO = 997,
        RENUNCIADO = 999,
        INICIADA = 1020,
        AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM = 1021,
        NÃO_PARTICIPOU = 1022,
        PRESENTE = 1023,
        AUSENTE = 1024,
        EM_VOTAÇÃO = 1025,
        AGUARDANDO_VOTAÇÃO = 1029,
        VOTOU = 1030,
        REANÁLISE_REALIZADA = 1058,
        NOTIFICAÇÃO_GERADA = 1062,
        AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO = 1066,
        TERMO_DE_INSCRIÇÃO_GERADO = 1067,
        COBRANÇA_EM_DÍVIDA_ATIVA = 1074,
        AGUARDANDO_VALIDAÇÃO = 1073,
        SIL________Não_iniciada = 1092,
        SIL________Em_andamento = 1093,
        SIL________Finalizada = 1094,
        SIL________Impedimento = 1095

    }

    public enum ESituacaoAgendaReuniao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO

    }

    public enum ESituacaoEstruturaBasica
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }


    public enum ESituacaoEstruturaBasicaPessoa
    {
        ATIVO = ESituacao.ATIVO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoOpcaoRenovacaoTerco
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoEndereco
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoTelefone
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoOpcaoLocalVotacao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
    }

    public enum ESituacaoLocalVotacao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
    }

    public enum ESituacaoCalendarioEleitoral
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoCalendario
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoAtualizacaoCadastral
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
    }

    public enum ESituacaoPessoa
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        PRÉ_CADASTRO = ESituacao.PRÉ_CADASTRO
    }
    public enum ESituacaoCubAtividadeTipoObraServicoArt
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
    }

    public enum ESituacaoGrupoArt
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoTipoObraServicoArt
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoPesquisa
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoEnquete
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }
    public enum ESituacaoNoticia
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }
    public enum ESituacaoPesquisaPessoa
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoPesquisaPessoaJuridica
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        PRÉ_CADASTRO = ESituacao.PRÉ_CADASTRO
    }

    public enum ESituacaoPesquisaTarefa
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        ENCERRADA = ESituacao.ENCERRADA,
        NÃO_AUTORIZADO = ESituacao.NÃO_AUTORIZADO
    }

    public enum ESituacaoPesquisaFichaVisita
    {
        PENDENTE = ESituacao.PENDENTE,
        CONCLUIDO = ESituacao.CONCLUÍDA
    }

    public enum ESituacaoVersao
    {
        ATIVO = ESituacao.ATIVO,
        INATIVO = ESituacao.INATIVO
    }

    public enum ESituacaoApontamento
    {
        PENDENTE = ESituacao.PENDENTE,
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        AGUARDANDO_FORNECEDOR = ESituacao.AGUARDANDO_FORNECEDOR,
        AGUARDANDO_RESPOSTA = ESituacao.AGUARDANDO_RESPOSTA,

    }

    public enum ESituacaoIteracaoApontamento
    {
        AGUARDANDO_FORNECEDOR = ESituacao.AGUARDANDO_FORNECEDOR,
        AGUARDANDO_RESPOSTA = ESituacao.AGUARDANDO_RESPOSTA,
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        ENCERRADA = ESituacao.ENCERRADA,
        ENCERRADA_POR_FALTA_DE_INTERAÇÃO = ESituacao.ENCERRADA_POR_FALTA_DE_INTERAÇÃO,
    }

    public enum ESituacaoAutorizacaoApontamento
    {
        AUTORIZADO = ESituacao.AUTORIZADO,
        NÃO_AUTORIZADO = ESituacao.NÃO_AUTORIZADO,
    }

    public enum ESituacaoComunicado
    {
        GERADO = ESituacao.GERADO,
        ARQUIVADO = ESituacao.ARQUIVADO,
        ARQUIVADO_AUTOMATICAMENTE = ESituacao.ARQUIVADO_AUTOMATICAMENTE,
        AGUARDANDO_APROVAÇÃO_DA_DEFESA = ESituacao.AGUARDANDO_APROVAÇÃO_DA_DEFESA,
        AUTO_DE_INFRAÇÃO_GERADO = ESituacao.AUTO_DE_INFRAÇÃO_GERADO
    }

    public enum ESituacaoEnvioComunicado
    {
        ENVIADO_POR_E___MAIL = ESituacao.ENVIADO_POR_E___MAIL,
        POSTADO = ESituacao.POSTADO,
        LIDO_POR_E___MAIL = ESituacao.LIDO_POR_E___MAIL,
        LIDO_NO_ECREA = ESituacao.LIDO_NO_ECREA
    }

    public enum ESituacaoPesquisaSolicitacaoPF
    {
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        AGUARDANDO_DOCUMENTAÇÃO = ESituacao.AGUARDANDO_DOCUMENTAÇÃO,
        AGUARDANDO_PAGAMENTO = ESituacao.AGUARDANDO_PAGAMENTO,
        DOCUMENTAÇÃO_RECEBIDA = ESituacao.DOCUMENTAÇÃO_RECEBIDA,
        DOCUMENTO_CONFIRMADO = ESituacao.DOCUMENTO_CONFIRMADO,
        DOCUMENTO_NÃO_CONFERE = ESituacao.DOCUMENTO_NÃO_CONFERE
    }

    public enum ESituacaoGuia
    {
        ATIVO = ESituacao.ATIVO,
        SUBSTITUIDO = ESituacao.SUBSTITUÍDO,
        CANCELADO = ESituacao.CANCELADO
        //criar renegociado////////////////////////////////////////////////////
    }

    public enum ESituacaoTitulo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO
        //criar renegociado////////////////////////////////////////////////////
    }

    public enum ESituacaoTituloMovimento
    {
        CANCELADO = ESituacao.CANCELADO,
        BAIXADO_AUTOMÁTICO = ESituacao.BAIXADO_AUTOMÁTICO,
        BAIXADO_MANUAL = ESituacao.BAIXADO_MANUAL,
        BAIXADO_PELO_CONFEA = ESituacao.BAIXADO_PELO_CONFEA,
        BAIXADO_POR_SOLICITAÇÃO = ESituacao.BAIXADO_POR_SOLICITAÇÃO,
        BAIXADO_PELO_SISTEMA_LEGADO = ESituacao.BAIXADO_PELO_SISTEMA_LEGADO,
        BAIXADO_POR_RETORNO_ONLINE = ESituacao.BAIXADO_POR_RETORNO_ONLINE
    }

    public enum ESituacaoBaixaAnuidade
    {
        BAIXADO_AUTOMÁTICO = ESituacao.BAIXADO_AUTOMÁTICO,
        BAIXADO_MANUAL = ESituacao.BAIXADO_MANUAL,
        BAIXADO_PELO_CONFEA = ESituacao.BAIXADO_PELO_CONFEA,
        BAIXADO_POR_SOLICITAÇÃO = ESituacao.BAIXADO_POR_SOLICITAÇÃO
    }

    public enum ESituacaoBoleto
    {
        CANCELADO = ESituacao.CANCELADO, //////////////////////////////////////////////////////////// novo
        PENDENTE = ESituacao.PENDENTE,
        BAIXADO_AUTOMÁTICO = ESituacao.BAIXADO_AUTOMÁTICO,
        BAIXADO_MANUAL = ESituacao.BAIXADO_MANUAL,
        BAIXADO_PELO_CONFEA = ESituacao.BAIXADO_PELO_CONFEA,
        BAIXADO_POR_SOLICITAÇÃO = ESituacao.BAIXADO_POR_SOLICITAÇÃO,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO,
        BAIXADO_POR_RETORNO_ONLINE = ESituacao.BAIXADO_POR_RETORNO_ONLINE
    }

    public enum ESituacaoART
    {
        ATIVA = ESituacao.ATIVO,
        CONCLUÍDA = ESituacao.CONCLUÍDA,
        PENDENTE = ESituacao.PENDENTE,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO,
        BAIXADA = ESituacao.BAIXADA,
        CANCELADA = ESituacao.CANCELADO,
        NULA = ESituacao.NULA,
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        EM_ANÁLISE = ESituacao.EM_ANÁLISE,
        INDEFERIDO = ESituacao.INDEFERIDO,
    }

    public enum ESituacaoProcessoAtendimento
    {
        GERADO = ESituacao.GERADO,
        PRÉ_CADASTRO = ESituacao.PRÉ_CADASTRO,
        DISTRIBUÍDO = ESituacao.DISTRIBUÍDO,
        FINALIZADO = ESituacao.FINALIZADO,
        CANCELADO = ESituacao.CANCELADO,
        ARQUIVADO = ESituacao.ARQUIVADO
    }
    public enum ESituacaoProcessoConsulta
    {
        GERADO = ESituacao.GERADO,
        DISTRIBUÍDO = ESituacao.DISTRIBUÍDO,
        FINALIZADO = ESituacao.FINALIZADO,
        ARQUIVADO = ESituacao.ARQUIVADO
    }

    public enum ESituacaoAreaResponsavelProcessoAtendimento
    {
        DEFERIDO = ESituacao.DEFERIDO,
        INDEFERIDO = ESituacao.INDEFERIDO,
        AGUARDANDO_PARECER_DA_INSTÂNCIA = ESituacao.AGUARDANDO_PARECER_DA_INSTÂNCIA,
        TRAMITADO = ESituacao.TRAMITADO,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoRelato
    {
        DILIGÊNCIA_INTERNA = ESituacao.DILIGÊNCIA_INTERNA,
        DILIGÊNCIA_EXTERNA = ESituacao.DILIGÊNCIA_EXTERNA,
        DEFERIDO = ESituacao.DEFERIDO,
        INDEFERIDO = ESituacao.INDEFERIDO
    }

    public enum ESituacaoRelatoCamara
    {
        DILIGÊNCIA_INTERNA = ESituacao.DILIGÊNCIA_INTERNA,
        DEFERIDO = ESituacao.DEFERIDO,
        INDEFERIDO = ESituacao.INDEFERIDO,
        PEDIDO_VISTAS = ESituacao.PEDIDO_VISTAS
    }

    public enum ESituacaoRelatoPlenario
    {
        DEFERIDO = ESituacao.DEFERIDO,
        INDEFERIDO = ESituacao.INDEFERIDO
    }

    public enum ESituacaoAprovacaoAdReferendum
    {
        DEFERIR = ESituacao.DEFERIDO,
        INDEFERIR = ESituacao.INDEFERIDO,
        DILIGÊNCIA = ESituacao.DILIGÊNCIA,
        COLOCAR_EM_VOTAÇÃO_NA_CÂMARA = ESituacao.COLOCAR_EM_VOTAÇÃO_NA_CÂMARA,
        DEFINIR_UM_NOVO_RELATOR = ESituacao.DEFINIR_UM_NOVO_RELATOR
    }

    public enum ESituacaoRelatorAreaResponsavel
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoRelatoPessoaFisicaItem
    {
        DEFERIR = ESituacao.DEFERIDO,
        INDEFERIR = ESituacao.INDEFERIDO,
    }

    public enum ESituacaoRelatoPessoaJuridicaItem
    {
        DEFERIR = ESituacao.DEFERIDO,
        INDEFERIR = ESituacao.INDEFERIDO,
    }

    public enum ESituacaoProfissionalSistema
    {
        ATIVO = ESituacao.ATIVO,
        INATIVO = ESituacao.INATIVO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoEmpresaSistema
    {
        ATIVA = ESituacao.ATIVO,
        INATIVA = ESituacao.INATIVO
    }

    public enum ESituacaoRestricao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoINPC
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoInstrucaoAI
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReceituario
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoManifesto
    {
        AGUARDANDO_TRÂMITE = ESituacao.AGUARDANDO_TRÂMITE,
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoManifestoTarefa
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoManifestoTipo
    {
        ATIVO = ESituacao.ATIVO,
        INATIVO = ESituacao.INATIVO
    }

    public enum ESituacaoBlocoReceitaAgronomica
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoAtividadeFiscalizada
    {
        ATIVO = ESituacao.ATIVO,
        PENDENTE = ESituacao.PENDENTE,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoFaseExecucaoFiscalizada
    {
        ATIVO = ESituacao.ATIVO,
        PENDENTE = ESituacao.PENDENTE,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoIrregularidadeFiscalizada
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoFichaVisita
    {
        CONCLUÍDA = ESituacao.CONCLUÍDA,
        PENDENTE = ESituacao.PENDENTE,
        ARQUIVADO = ESituacao.ARQUIVADO,
        AGUARDANDO_ASSINATURA = ESituacao.AGUARDANDO_ASSINATURA,
        AGUARDANDO_DECISÃO_DA_CÂMARA = ESituacao.AGUARDANDO_DECISÃO,
        EM_ANÁLISE = ESituacao.EM_ANÁLISE,
        AGUARDANDO_VALIDAÇÃO = ESituacao.AGUARDANDO_VALIDAÇÃO
    }

    public enum ESituacaoTipoFinalidade
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoTipoServicoFinalidade
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoExpediente
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoAnuidade
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        ARQUIVADA = ESituacao.ARQUIVADO,
        CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA = ESituacao.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA,
        EM_RECUPERAÇÃO_DE_CRÉDITO = ESituacao.EM_RECUPERAÇÃO_DE_CRÉDITO,
        COBRANÇA_EM_DÍVIDA_ATIVA = ESituacao.COBRANÇA_EM_DÍVIDA_ATIVA,
        PRESCRITA = ESituacao.PRESCRITO
    }

    public enum ESituacaoSolicitacaoBaixaAnuidade
    {
        ATIVA = ESituacao.ATIVO,
        EXCLUÍDA = ESituacao.EXCLUÍDO,
        ARQUIVADA = ESituacao.ARQUIVADO
    }

    public enum ESituacaoSolicitacaoBaixaAnuidadeParcela
    {
        ATIVA = ESituacao.ATIVO,
        EXCLUÍDA = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao
    {
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        DEFERIDA = ESituacao.DEFERIDO,
        INDEFERIDA = ESituacao.INDEFERIDO
    }

    public enum ESituacaoSolicitacaoBaixaAnuidadeConsultaProfissional
    {
        ATIVA = ESituacao.ATIVO,
        EXCLUÍDA = ESituacao.EXCLUÍDO,
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        DEFERIDA = ESituacao.DEFERIDO,
        INDEFERIDA = ESituacao.INDEFERIDO,
        ARQUIVADA = ESituacao.ARQUIVADO
    }

    public enum ESituacaoSolicitacaoBaixaAnuidadeAprovar
    {
        DEFERIDA = ESituacao.DEFERIDO,
        INDEFERIDA = ESituacao.INDEFERIDO,
        ARQUIVADA = ESituacao.ARQUIVADO
    }

    public enum ESituacaoAnalisarDefesa
    {
        DEFERIR = ESituacao.DEFERIDO,
        INDEFERIR = ESituacao.INDEFERIDO,
        PRORROGAR = ESituacao.PRORROGADO
    }

    public enum ESituacaoDefesa
    {
        DEFERIDO = ESituacao.DEFERIDO,
        INDEFERIDO = ESituacao.INDEFERIDO,
        PRORROGADO = ESituacao.PRORROGADO
    }

    public enum ESituacaoMotivoFiscalizacao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoMotivoDefesaFiscalizacao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoMotivoArquivamentoFiscalizacao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoDenuncia
    {
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        AGUARDANDO_DISTRIBUIÇÃO = ESituacao.AGUARDANDO_DISTRIBUIÇÃO,
        ARQUIVADO = ESituacao.ARQUIVADO,
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoAnaliseDenuncia
    {
        DEFERIR = ESituacao.DEFERIDO,
        INDEFERIR = ESituacao.INDEFERIDO
    }

    public enum ESituacaoApontarDenunciaFiscalizacao
    {
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoAutoInfracao
    {
        AGUARDANDO_ASSINATURA = ESituacao.AGUARDANDO_ASSINATURA,
        GERADO = ESituacao.GERADO,
        ARQUIVADO = ESituacao.ARQUIVADO,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO,
        REGULARIZADO = ESituacao.REGULARIZADO,
        DEFESA_APRESENTADA = ESituacao.DEFESA_APRESENTADA,
        GERAR_PROCESSO = ESituacao.GERAR_PROCESSO,
        PROCESSO_GERADO = ESituacao.PROCESSO_GERADO
    }

    public enum ESituacaoAutoInfracaoAlterar
    {
        ARQUIVADO = ESituacao.ARQUIVADO,
        REGULARIZADO = ESituacao.REGULARIZADO,
        GERAR_PROCESSO = ESituacao.GERAR_PROCESSO
    }

    public enum ESituacaoAIComplementacaoDefesaInstrucao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
    }

    public enum ESituacaoPostagem
    {
        //LIDO_NO_ECREA = ESituacao.LIDO_NO_ECREA,
        NÃO_POSTADO = ESituacao.NÃO_POSTADO,
        INFORMADO_IDENTIFICAÇÃO_AR = ESituacao.INFORMADO_IDENTIFICAÇÃO_AR,
        ENVIADO_AOS_CORREIOS = ESituacao.ENVIADO_AOS_CORREIOS,
        RECEBIDO_AR = ESituacao.RECEBIDO_AR,
        DEVOLVIDO_COM_MOTIVO = ESituacao.DEVOLVIDO_COM_MOTIVO,
        PUBLICADO_EM_DIÁRIO_OFICIAL = ESituacao.PUBLICADO_EM_DIÁRIO_OFICIAL,
        DEVOLVIDO_APÓS_ENTREGA = ESituacao.DEVOLVIDO_APÓS_ENTREGA
    }

    public enum ESituacaoControlePostagemAutoInfracao
    {
        GERADO = ESituacao.GERADO,
        ARQUIVADO = ESituacao.ARQUIVADO,
        REGULARIZADO = ESituacao.REGULARIZADO,
        DEFESA_APRESENTADA = ESituacao.DEFESA_APRESENTADA,
        GERAR_PROCESSO = ESituacao.GERAR_PROCESSO
    }

    public enum ESituacaoControlePostagem
    {
        NÃO_POSTADO = ESituacao.NÃO_POSTADO,
        INFORMADO_IDENTIFICAÇÃO_AR = ESituacao.INFORMADO_IDENTIFICAÇÃO_AR,
        ENVIADO_AOS_CORREIOS = ESituacao.ENVIADO_AOS_CORREIOS,
        RECEBIDO_AR = ESituacao.RECEBIDO_AR,
        DEVOLVIDO_COM_MOTIVO = ESituacao.DEVOLVIDO_COM_MOTIVO
    }

    public enum ESituacaoAvaliacao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoFolhaPagamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoUrlCurriculo
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoIdiomaCurriculo
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoCursoCurriculo
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoIdioma
    {
        ATIVO = ESituacao.ATIVO,
        INATIVO = ESituacao.INATIVO
    }

    public enum ESituacaoEmail
    {
        ATIVO = ESituacao.ATIVO,
        PENDENTE = ESituacao.PENDENTE,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoProcessoAdministrativo
    {
        ATIVO = ESituacao.ATIVO,
        ANEXADO = ESituacao.ANEXADO,
        INTERROMPIDO = ESituacao.INTERROMPIDO,
        ARQUIVADO = ESituacao.ARQUIVADO
    }

    public enum ESituacaoDocumento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoProcessoAdmDocumento
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoProcessoAdmDocumentoCiencia
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoProcessoAdmTipoPublicacao
    {
        ATIVO = ESituacao.ATIVO,
        EXCLUÍDO = ESituacao.EXCLUÍDO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoProcessoAIDistribuicaoLote
    {
        AGUARDANDO_PROCESSAMENTO = ESituacao.AGUARDANDO_PROCESSAMENTO,
        PROCESSADA = ESituacao.PROCESSADA,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoProcessoAIDistribuicaoLoteProcesso
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoProcessoAIDistribuicaoLoteConselheiro
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoProcessoAutoInfracaoDistribuicao
    {
        AGUARDANDO_RELATO = ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO,
        AGUARDANDO_INSTRUÇÃO = ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO,
        AGUARDANDO_DISTRIBUIÇÃO = ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO,
        IMPEDIMENTO_OU_SUSPEIÇÃO = ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO
    }

    public enum ESituacaoProcessoAutoInfracao
    {
        GERADO = ESituacao.GERADO,
        ARQUIVADO = ESituacao.ARQUIVADO,
        RECURSO_APRESENTADO = ESituacao.RECURSO_APRESENTADO,
        JULGADO = ESituacao.JULGADO,
        AGUARDANDO_DISTRIBUIÇÃO = ESituacao.AGUARDANDO_DISTRIBUIÇÃO,
        AGUARDANDO_RELATO = ESituacao.AGUARDANDO_RELATO,
        AGUARDANDO_INSTRUÇÃO = ESituacao.AGUARDANDO_INSTRUÇÃO,
        AGUARDANDO_ASSINATURA = ESituacao.AGUARDANDO_ASSINATURA,
        AGUARDANDO_DECISÃO = ESituacao.AGUARDANDO_DECISÃO,
        APRESENTAR_RECURSO = ESituacao.APRESENTAR_RECURSO,
        EM_PAGAMENTO = ESituacao.EM_PAGAMENTO,
        DÍVIDA_ATIVA = ESituacao.DÍVIDA_ATIVA,
        PRESCRITO = ESituacao.PRESCRITO,
        REANÁLISE = ESituacao.REANÁLISE,
        ENCAMINHAR_PARA_DÍVIDA_ATIVA = ESituacao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
        REGULARIZADO = ESituacao.REGULARIZADO,
        AGUARDANDO_SOLICITAR_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA = ESituacao.AGUARDANDO_SOLICITAR_ASSINATURA,
        AGUARDANDO_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA = ESituacao.AGUARDANDO_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA,
        DEVOLVIDO_PELA_DÍVIDA_ATIVA = ESituacao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
        NULIDADE = ESituacao.NULIDADE,
        AGUARDANDO_RESPOSTA_DILIGÊNCIA = ESituacao.AGUARDANDO_RESPOSTA_DILIGÊNCIA,
        DILIGÊNCIA_RESPONDIDA = ESituacao.DILIGÊNCIA_RESPONDIDA,
        IMPEDIMENTO_OU_SUSPEIÇÃO = ESituacao.IMPEDIMENTO_OU_SUSPEIÇÃO,
        MULTA_QUITADA = ESituacao.MULTA_QUITADA,
        AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO = ESituacao.AGUARDANDO_ASSINATURA_DA_INSTRUÇÃO,
        INTERROMPIDO = ESituacao.INTERROMPIDO
    }

    public enum EAtualizarSituacaoProcessoAutoInfracao
    {
        ARQUIVADO = ESituacaoProcessoAutoInfracao.ARQUIVADO,
        APRESENTAR_RECURSO = ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO,
        ENCAMINHAR_PARA_DÍVIDA_ATIVA = ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
        PRESCRITO = ESituacaoProcessoAutoInfracao.PRESCRITO,
        REANÁLISE = ESituacaoProcessoAutoInfracao.REANÁLISE,
        DEVOLVIDO_PELA_DÍVIDA_ATIVA = ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
        NULIDADE = ESituacaoProcessoAutoInfracao.NULIDADE,
        DILIGÊNCIA_RESPONDIDA = ESituacaoProcessoAutoInfracao.DILIGÊNCIA_RESPONDIDA
    }

    public enum ESituacaoProcessoAIJulgamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoPerfil
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }


    public enum ESituacaoProcessoAIConfissaoDivida
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoProcessoAIRecurso
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoProcessoAIJulgamentoRelator
    {
        DECLARAR___SE_IMPEDIDO = ESituacao.DECLARAR___SE_IMPEDIDO,
        DILIGÊNCIA = ESituacao.DILIGÊNCIA
    }

    public enum ESituacaoCertidaoPessoaFisica
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        CONTRAPROVA = ESituacao.CONTRAPROVA,
        DESATUALIZADA = ESituacao.DESATUALIZADA,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoPesquisaCertidaoPessoaFisica
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        DESATUALIZADA = ESituacao.DESATUALIZADA
    }


    public enum ESituacaoSolicitacaoPFExclusaoResponsabilidade
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoProcessoPFExclusaoResponsabilidade
    {
        ATIVO = ESituacao.ATIVO,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoContaBancaria
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoReceitaAgroCredenciamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReceitaAgroCredenciamentoProfissional
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        NÃO_AUTORIZADO = ESituacao.NÃO_AUTORIZADO
    }

    public enum ESituacaoReceitaAgroExterna
    {
        PENDENTE = ESituacao.PENDENTE,
        PROCESSADA = ESituacao.PROCESSADA,
        AGUARDANDO_PROCESSAMENTO = ESituacao.AGUARDANDO_PROCESSAMENTO,
        ERRO_DE_VALIDAÇÃO = ESituacao.ERRO_DE_VALIDAÇÃO
    }

    public enum ESituacaoProcessoAdmPostagem
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoPublicacaoDiarioOficial
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoServicoAprovador
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoClassificacaoProcessoAdm
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoServicoAnexo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoSumarioAnexo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDividaAtiva
    {
        GERADO = ESituacao.GERADO,
        PRÉ_CADASTRO = ESituacao.PRÉ_CADASTRO,
        CDA_GERADA = ESituacao.CDA_GERADA,
        CADIN = ESituacao.CADIN,
        CARTA_DE_COBRANÇA_GERADA = ESituacao.CARTA_DE_COBRANÇA_GERADA,
        EM_PROTESTO = ESituacao.EM_PROTESTO,
        EXECUÇÃO_FISCAL = ESituacao.EXECUÇÃO_FISCAL,
        AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL = ESituacao.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL,
        PRESCRITO = ESituacao.PRESCRITO,
        ARQUIVADO = ESituacao.ARQUIVADO,
        DEVOLVIDO_PELA_DÍVIDA_ATIVA = ESituacao.DEVOLVIDO_PELA_DÍVIDA_ATIVA,
        AGUARDANDO_DATA_DO_PROTESTO = ESituacao.AGUARDANDO_DATA_DO_PROTESTO,
        AGUARDANDO_PRAZO_CADIN = ESituacao.AGUARDANDO_PRAZO_CADIN,
        AGUARDANDO_ASSINATURA_DA_CDA = ESituacao.AGUARDANDO_ASSINATURA_DA_CDA,
        EXCLUÍDA = ESituacao.EXCLUÍDO,
        REANÁLISE_REALIZADA = ESituacao.REANÁLISE_REALIZADA,
        NOTIFICAÇÃO_GERADA = ESituacao.NOTIFICAÇÃO_GERADA,
        AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO = ESituacao.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO,
        TERMO_DE_INSCRIÇÃO_GERADO = ESituacao.TERMO_DE_INSCRIÇÃO_GERADO
    }

    public enum ESituacaoDividaAtivaLivro
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoDividaAtivaExecutiva
    {
        EXECUÇÃO_FISCAL = ESituacao.EXECUÇÃO_FISCAL,
        AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL = ESituacao.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL,
        EMBARGADO = ESituacao.EMBARGADO,
        ARQUIVADO = ESituacao.ARQUIVADO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoExecucaoFiscalAcompanhamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDividaAtivaParcelaRescindida
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDividaAtivaAnuidade
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoPagamentoDividaAtivaCobranca
    {
        EM_PAGAMENTO = ESituacao.EM_PAGAMENTO,
        PAGO = ESituacao.PAGO,
        PAGO_EM_CARTÓRIO = ESituacao.PAGO_EM_CARTÓRIO,
        PAGO_EM_JUÍZO = ESituacao.PAGO_EM_JUÍZO,
        PARCELADO = ESituacao.PARCELADO,
        INADIMPLENTE = ESituacao.INADIMPLENTE
    }

    public enum ESituacaoPagamentoDividaAtivaExecutiva
    {
        EM_PAGAMENTO = ESituacao.EM_PAGAMENTO,
        PAGO = ESituacao.PAGO,
//        PAGO_EM_CARTÓRIO = ESituacao.PAGO_EM_CARTÓRIO,
        PAGO_EM_JUÍZO = ESituacao.PAGO_EM_JUÍZO,
        PARCELADO = ESituacao.PARCELADO,
        INADIMPLENTE = ESituacao.INADIMPLENTE
    }

    public enum ESituacaoPagamentoDividaAtivaCobrancaTermoConfissao
    {
        PAGO = ESituacao.PAGO,
        PARCELADO = ESituacao.PARCELADO,
        INADIMPLENTE = ESituacao.INADIMPLENTE
    }

    public enum ESituacaoDividaAtivaCobranca
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        EXCLUÍDA = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoDividaAtivaCobrancaControlePagamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoCertidaoDividaAtiva
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoOrgaoJulgador
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoCartorio
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }


    public enum ESituacaoDividaAtivaCobrancaPagamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDividaAtivaTermoConfissaoParcela
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoDividaAtivaAI
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDividaAtivaTermoConfissao
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        AGUARDANDO_SOLICITAR_ASSINATURA = ESituacao.AGUARDANDO_SOLICITAR_ASSINATURA,
        AGUARDANDO_ASSINATURA = ESituacao.AGUARDANDO_ASSINATURA,
        RESCINDIDO = ESituacao.RESCINDIDO,
        EM_DÍVIDA_ATIVA = ESituacao.EM_DÍVIDA_ATIVA
    }

    public enum ESituacaoAnuidadeCobranca
    {
        ASSINADO = ESituacao.ASSINADO,
        AGUARDANDO_ASSINATURA = ESituacao.AGUARDANDO_ASSINATURA,
        AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO = ESituacao.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO,
        ARQUIVADA = ESituacao.ARQUIVADO,
        CANCELADA = ESituacao.CANCELADO,
        ENCAMINHAR_PARA_DÍVIDA_ATIVA = ESituacao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
        ENCERRADA = ESituacao.ENCERRADA,
        EM_PAGAMENTO = ESituacao.EM_PAGAMENTO,
        EM_DÍVIDA_ATIVA = ESituacao.EM_DÍVIDA_ATIVA,
        GERADA = ESituacao.GERADO
    }

    public enum ESituacaoAnuidadeCobrancaFiltro
    {
        ASSINADO = ESituacaoAnuidadeCobranca.ASSINADO,
        AGUARDANDO_ASSINATURA = ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA,
        AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO = ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO,
        ARQUIVADA = ESituacaoAnuidadeCobranca.ARQUIVADA,
        ENCAMINHAR_PARA_DÍVIDA_ATIVA = ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
        ENCERRADA = ESituacaoAnuidadeCobranca.ENCERRADA,
        EM_PAGAMENTO = ESituacaoAnuidadeCobranca.EM_PAGAMENTO,
        EM_DÍVIDA_ATIVA = ESituacaoAnuidadeCobranca.EM_DÍVIDA_ATIVA
    }

    public enum ESituacaoAnuidadeCobrancaExercicio
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDividaAtivaValorEmolumentoCartorio
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoUnidadeAtividadeArt
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoFinalidadeArt
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoNivelOperacaoArt
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoAtividadeArt
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoTipoAfastamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoColaborador
    {
        ATIVO = ESituacao.ATIVO,
        INATIVO = ESituacao.INATIVO
    }

    public enum ESituacaoColaboradorAcesso
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoAfastamentoColaborador
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoArea
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoAreaRamal
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoCargo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoColaboradorAreaLotacao
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        FINALIZADA = ESituacao.FINALIZADO
    }

    public enum ESituacaoColaboradorAreaLotacaoRamal
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoColaboradorEnquadramentoFuncional
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoCertidaoPessoaJuridica
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        CONTRAPROVA = ESituacao.CONTRAPROVA,
        DESATUALIZADA = ESituacao.DESATUALIZADA
    }

    public enum ESituacaoRecuperacaoCredito
    {
        ATIVA = ESituacao.ATIVO,
        AGUARDANDO_ASSINATURA = ESituacao.AGUARDANDO_ASSINATURA,
        CANCELADA = ESituacao.CANCELADO,
        ENCAMINHAR_PARA_DÍVIDA_ATIVA = ESituacao.ENCAMINHAR_PARA_DÍVIDA_ATIVA,
        EM_DÍVIDA_ATIVA = ESituacao.EM_DÍVIDA_ATIVA,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoPagamentoRecuperacaoCredito
    {
        EM_PAGAMENTO = ESituacao.EM_PAGAMENTO,
        PAGO = ESituacao.PAGO,
        INADIMPLENTE = ESituacao.INADIMPLENTE
    }

    public enum ESituacaoRecuperacaoCreditoParcela
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoRecuperacaoCreditoParcelaTermo
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoBaixaRecuperacaoCredito
    {
        BAIXADO_AUTOMÁTICO = ESituacao.BAIXADO_AUTOMÁTICO,
        BAIXADO_MANUAL = ESituacao.BAIXADO_MANUAL
    }

    public enum ESituacaoRecuperacaoCreditoCalendario
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoRecuperacaoCreditoDividaAtiva
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        EXCLUÍDA = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoRecuperacaoCreditoAnuidade
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        EXCLUÍDA = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoPesquisaCertidaoPessoaJuridica
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        DESATUALIZADA = ESituacao.DESATUALIZADA
    }

    public enum ESituacaoAtividadeEconomicaPessoaJuridica
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoComponenteEmpresa
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoProfissionalTitulo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        INATIVO = ESituacao.INATIVO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoFaixaPontuacaoEmpresaEspecial
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoSalarioMinimo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoClassificacaoTarefa
    {
        EM_ANÁLISE = ESituacao.EM_ANÁLISE,
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        ENCERRADA = ESituacao.ENCERRADA,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoTarefa
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        ENCERRADA = ESituacao.ENCERRADA,
        NÃO_AUTORIZADA = ESituacao.NÃO_AUTORIZADO
    }

    public enum ESituacaoAcaoApontamento
    {
        CANCELADA = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        AGUARDANDO_RESPOSTA = ESituacao.AGUARDANDO_RESPOSTA,
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        ENCERRADA = ESituacao.ENCERRADA,
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        AUTORIZADA = ESituacao.AUTORIZADO,
        TRANSFERIDA = ESituacao.TRANSFERIDA,
        AGUARDANDO_FORNECEDOR = ESituacao.AGUARDANDO_FORNECEDOR,
        ENCERRADA_POR_FALTA_DE_INTERAÇÃO = ESituacao.ENCERRADA_POR_FALTA_DE_INTERAÇÃO,
        ENCERRADA_SEM_SOLUÇÃO_DO_PROBLEMA = ESituacao.ENCERRADA_SEM_SOLUÇÃO_DO_PROBLEMA,
        NÃO_AUTORIZADA = ESituacao.NÃO_AUTORIZADO
    }

    public enum ESituacaoAnotacaoTarefa
    {
        AGENDADO = ESituacao.AGENDADO,
        AGENDAR = ESituacao.AGENDAR,
        AGUARDANDO_CORREÇÃO = ESituacao.AGUARDANDO_CORREÇÃO,
        AGUARDANDO_PUBLICAÇÃO = ESituacao.AGUARDANDO_PUBLICAÇÃO,
        AGUARDANDO_TESTE = ESituacao.AGUARDANDO_TESTE,
        CONSULTA_DE_INFORMAÇÃO = ESituacao.CONSULTA_DE_INFORMAÇÃO,
        CORRIGIDO_PELO_ECREA = ESituacao.CORRIGIDO_PELO_ECREA,
        EM_TESTE = ESituacao.EM_TESTE,
        NÃO_ATENDIDO = ESituacao.NÃO_ATENDIDO,
        PUBLICADO = ESituacao.PUBLICADO,
        SCRIPT_DE_CORREÇÃO = ESituacao.SCRIPT_DE_CORREÇÃO,
        TESTADO = ESituacao.TESTADO,
        CORREÇÃO_RELATÓRIO = ESituacao.CORREÇÃO_RELATÓRIO,
        SIL________Não_iniciada = ESituacao.SIL________Não_iniciada,
        SIL________Em_andamento = ESituacao.SIL________Em_andamento,
        SIL________Finalizada = ESituacao.SIL________Finalizada,
        SIL________Impedimento = ESituacao.SIL________Impedimento
    }

    public enum ESituacaoSolicitacao
    {
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        AGUARDANDO_DOCUMENTAÇÃO = ESituacao.AGUARDANDO_DOCUMENTAÇÃO,
        AGUARDANDO_PAGAMENTO = ESituacao.AGUARDANDO_PAGAMENTO,
        DOCUMENTAÇÃO_RECEBIDA = ESituacao.DOCUMENTAÇÃO_RECEBIDA,
        DOCUMENTO_CONFIRMADO = ESituacao.DOCUMENTO_CONFIRMADO,
        DOCUMENTO_NÃO_CONFERE = ESituacao.DOCUMENTO_NÃO_CONFERE,
        PAGO = ESituacao.PAGO,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoProfissionalSistemaConselheiro
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        ENCERRADO = ESituacao.ENCERRADA,
        LICENCIADO = ESituacao.LICENCIADO,
        RENUNCIADO = ESituacao.RENUNCIADO
    }

    public enum ESituacaoProfissionalSistemaAnotacaoCurso
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaAlcadaAprovacao
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaAlcadaAprovacaoAprovador
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaEspeciePagamento
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoDiariaAutorizador
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaDeslocamentoTerrestre
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaSolicitacao
    {
        PENDENTE = ESituacao.PENDENTE,
        CANCELADA = ESituacao.CANCELADO,
        AGUARDANDO_APROVAÇÃO = ESituacao.AGUARDANDO_APROVAÇÃO,
        AGUARDANDO_COTAÇÃO = ESituacao.AGUARDANDO_COTAÇÃO,
        AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA = ESituacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA,
        REJEITADA = ESituacao.REJEITADA,
        AGUARDANDO_CORREÇÃO = ESituacao.AGUARDANDO_CORREÇÃO,
        AGUARDANDO_ASSINATURA = ESituacao.AGUARDANDO_ASSINATURA,
        BLOQUEADA = ESituacao.BLOQUEADA,
        AGUARDANDO_AUTORIZAÇÃO = ESituacao.AGUARDANDO_AUTORIZAÇÃO,
        GERAR_PROCESSO = ESituacao.GERAR_PROCESSO,
        AUTORIZADA = ESituacao.AUTORIZADO,
        INDEFERIDO = ESituacao.INDEFERIDO,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO,
        AGUARDANDO_PRESTAÇÃO_DE_CONTAS = ESituacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,
        AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS = ESituacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS,
        PRESTAÇÃO_DE_CONTAS_REJEITADA = ESituacao.PRESTAÇÃO_DE_CONTAS_REJEITADA,
        PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES = ESituacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES,
        DEVOLUÇÃO_DE_VALORES = ESituacao.DEVOLUÇÃO_DE_VALORES,
        FINALIZADA = ESituacao.FINALIZADO,
        REANÁLISE = ESituacao.REANÁLISE,
        AGUARDANDO_DOCUMENTAÇÃO = ESituacao.AGUARDANDO_DOCUMENTAÇÃO,
        DOCUMENTAÇÃO_RECEBIDA = ESituacao.DOCUMENTAÇÃO_RECEBIDA,
        AGUARDANDO_EMPENHO = ESituacao.AGUARDANDO_EMPENHO,
        AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO = ESituacao.AGUARDANDO_AUTORIZAÇÃO_PARA_PAGAMENTO,
        AGUARDANDO_CONFIRMAÇÃO = ESituacao.AGUARDANDO_CONFIRMAÇÃO
    }

    public enum ESituacaoDiariaSolicitacaoRoteiro
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoConfiguracaoModulo
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaSolicitacaoRoteiroCalculo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoUsuarioConfiguracaoNotificacao
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaSolicitacaoAprovacao
    {
        DEFERIDA = ESituacao.DEFERIDO,
        REJEITADA = ESituacao.REJEITADA,
        AGUARDANDO_CORREÇÃO = ESituacao.AGUARDANDO_CORREÇÃO
    }

    public enum ESituacaoDiariaMotivo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaSolicitacaoDisponibilidadeOrcamentaria
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaSolicitacaoSumarioAnexo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoDiariaPrestacaoConta
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaPrestacaoContaAnalise
    {
        DEFERIDA = ESituacao.DEFERIDO,
        REJEITADA = ESituacao.REJEITADA
    }

    public enum ESituacaoDiariaPrestacaoContaItem
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaDevolucaoValor
    {
        CANCELADA = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE,
        AGUARDANDO_ANÁLISE_DA_DEVOLUÇÃO_DE_VALORES = ESituacao.AGUARDANDO_ANÁLISE_DA_PRESTAÇÃO_DE_CONTAS,
        REJEITADA = ESituacao.REJEITADA,
        FINALIZADA = ESituacao.FINALIZADO
    }

    public enum ESituacaoDiariaDevolucaoValorItem
    {
        PENDENTE = ESituacao.PENDENTE,
        DEFERIDA = ESituacao.DEFERIDO,
        REJEITADA = ESituacao.REJEITADA
    }

    public enum ESituacaoDiariaSolicitacaoBloqueio
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoDiariaCotacao
    {
        AUTORIZADA = ESituacao.AUTORIZADO,
        RESERVAR_PASSAGEM = ESituacao.RESERVAR_PASSAGEM,
        PASSAGEM_RESERVADA = ESituacao.PASSAGEM_RESERVADA,
        PASSAGEM_ANALISADA = ESituacao.PASSAGEM_ANALISADA,
        AGUARDANDO_COTAÇÃO = ESituacao.AGUARDANDO_COTAÇÃO,
        AGUARDANDO_SELECIONAR_PASSAGEM = ESituacao.AGUARDANDO_SELECIONAR_PASSAGEM,
        PASSAGEM_EMITIDA = ESituacao.PASSAGEM_EMITIDA,
        AGUARDANDO_ANÁLISE_DA_PASSAGEM = ESituacao.AGUARDANDO_ANÁLISE_DA_PASSAGEM,
        AGUARDANDO_AUTORIZAÇÃO = ESituacao.AGUARDANDO_AUTORIZAÇÃO,
        COTAÇÃO_ENCERRADA = ESituacao.COTAÇÃO_ENCERRADA,
        CORREÇÃO_DO_PEDIDO_DE_DIÁRIA = ESituacao.CORREÇÃO_DO_PEDIDO_DE_DIÁRIA,
        REJEITADA = ESituacao.REJEITADA,
        NÃO_AUTORIZADA = ESituacao.NÃO_AUTORIZADO
    }

    public enum ESituacaoDiariaCotacaoPassagem
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaReembolso
    {
        AGUARDANDO_ANÁLISE = ESituacao.AGUARDANDO_ANÁLISE,
        AGUARDANDO_AUTORIZAÇÃO = ESituacao.AGUARDANDO_AUTORIZAÇÃO,
        REJEITADO = ESituacao.REJEITADA,
        AUTORIZADO = ESituacao.AUTORIZADO,
        INDEFERIDO = ESituacao.INDEFERIDO,
        FINALIZADO = ESituacao.FINALIZADO
    }

    public enum ESituacaoDiariaReembolsoAnalise
    {
        DEFERIDO = ESituacao.DEFERIDO,
        REJEITADO = ESituacao.REJEITADA
    }

    public enum ESituacaoDiariaReembolsoAutorizacao
    {
        AUTORIZADO = ESituacao.AUTORIZADO,
        INDEFERIDO = ESituacao.INDEFERIDO
    }

    public enum ESituacaoGeDoc
    {
        PENDENTE = ESituacao.PENDENTE,
        EM_ANÁLISE = ESituacao.EM_ANÁLISE,
        SUBSTITUÍDO = ESituacao.SUBSTITUÍDO,
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoGeDocNivelAcesso
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoGeDocPalavraChave
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoGeDocPalavra
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoGeDocAcessoRapido
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoDiariaDocumento
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoChavePix
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoAutorizacaoAnalistaTecnico
    {
        ATIVA = ESituacao.ATIVO,
        FINALIZADA = ESituacao.FINALIZADO
    }

    public enum ESituacaoProcessoAIJulgamentoInstrucaoTecnica
    {
        PENDENTE = ESituacao.PENDENTE,
        FINALIZADA = ESituacao.FINALIZADO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoMotivo
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniaoConfiguradorPauta
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniaoPauta
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniaoPautaItem
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniaoConvocacao
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO
    }

    public enum ESituacaoReuniaoConvocado
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniaoAta
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniao
    {
        INICIADA = ESituacao.INICIADA,
        CANCELADA = ESituacao.CANCELADO,
        AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM = ESituacao.AGUARDANDO_VERIFICAÇÃO_DE_QUÓRUM,
        EM_ANDAMENTO = ESituacao.EM_ANDAMENTO,
        ENCERRADA = ESituacao.ENCERRADA
    }

    public enum ESituacaoReuniaoParticipante
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniaoVotacaoParticipante
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO,
        NÃO_PARTICIPOU = ESituacao.NÃO_PARTICIPOU,
        VOTOU = ESituacao.VOTOU
    }

    public enum ESituacaoReuniaoVotacaoItem
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }


    public enum ESituacaoDecisaoReuniao
    {
        GERADA = ESituacao.GERADO,
        PENDENTE = ESituacao.PENDENTE
    }

    public enum ESituacaoReuniaoVotacao
    {
        CANCELADA = ESituacao.CANCELADO,
        EM_VOTAÇÃO = ESituacao.EM_VOTAÇÃO,
        AGUARDANDO_VOTAÇÃO = ESituacao.AGUARDANDO_VOTAÇÃO,
        ENCERRADA = ESituacao.ENCERRADA
    }

    public enum ESituacaoReuniaoItem
    {
        ATIVO = ESituacao.ATIVO,
        AGUARDANDO_VOTAÇÃO = ESituacao.AGUARDANDO_VOTAÇÃO,
        PEDIDO_VISTAS = ESituacao.PEDIDO_VISTAS,
        EM_VOTAÇÃO = ESituacao.EM_VOTAÇÃO,
        ENCERRADO = ESituacao.ENCERRADA,
        EXCLUÍDO = ESituacao.EXCLUÍDO
    }

    public enum ESituacaoQuorumParticipante
    {
        NÃO_PARTICIPOU = ESituacao.NÃO_PARTICIPOU,
        PRESENTE = ESituacao.PRESENTE
    }

    public enum ESituacaoCalendarioRenovacaoTerco
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoEntidadeClasseCalendarioRenovacaoTerco
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoReuniaoVotacaoOpcao
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoFeriadoAno
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoProfissionalSistemaJsonSincronizacaoMobile
    {
        ATIVO = ESituacao.ATIVO,
        CANCELADO = ESituacao.CANCELADO
    }

    public enum ESituacaoArtJsonSincronizacaoMobile
    {
        ATIVA = ESituacao.ATIVO,
        CANCELADA = ESituacao.CANCELADO
    }

    public enum ESituacaoArtProcessoPessoaJuridica
    {
        ATIVA = ESituacao.ATIVO,
        SUBSTITUÍDA = ESituacao.SUBSTITUÍDO,
        CANCELADA = ESituacao.CANCELADO,
        BAIXADA = ESituacao.BAIXADA,
    }
}