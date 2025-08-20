namespace Core.Logic.ConstantTypes.Financeiro
{
    public enum ETipoCriterioCobranca
    {
        Registro_PJ = 1,
        Visto_de_Registro_PJ = 2,
        Emissão_de_Certidão_de_Registro_e_Quitação_de_Pessoa_Jurídica_ = 3,
        Emissão_de_Certidão_de_Quaisquer_Outros_Documentos_e_Anotações_ = 4,
        Requerimento_de_Registro_de_Obra_Intelectual_ = 5,
        Anuidade_PJ = 6, /// PJ
        Registro_Profissional________Nível_Técnico = 7, //PJ - TÉCNICO DE NÍVEL MÉDIO
        Registro_Profissional________Nível_Superior = 8, // PJ - GRADUAÇÃO
        Visto_de_Registro_PF = 9,
        Expedição_de_Carteira_de_Identidade_Profissional_ = 10,
        Expedição_de_2ª_Via_ou_Substituição_de_Carteira_de_Identidade_Profissional = 11,
        Emissão_de_Certidão_de_Registro_ou_Quitação_de_Pessoa_Física = 12,
        Emissão_de_Certidão_até_20_ARTs = 13,
        Emissão_de_Certidão_Acima_de_20_ARTs = 14,
        Emissão_de_CAT_Sem_Registro_de_Atestado_até_20_ARTs = 15,
        Emissão_de_CAT_Sem_Registro_de_Atestado_Acima_de_20_ARTs = 16,
        Emissão_de_CAT_Com_Registro_de_Atestado = 17,
        Emissão_de_Certidão_de_Quaisquer_Outros_Documentos_e_Anotações = 18,
        Análise_de_Requerimento_de_Regularização_de_Obra_ou_Serviço_ou_Incorporação_de_Atividade_Concluída_no_País_ou_no_Exterior_ao_Acervo_Técnico_por_Contrato_ = 19,
        Requerimento_de_Registro_de_Obra_Intelectual = 20,
        Anuidade_PF________Nível_Técnico = 21, // PF - TÉCNICO DE NÍVEL MÉDIO
        Anuidade_PF________Nível_Superior = 22, // PF - GRADUAÇÃO
        ART_Cargo_ou_Função = 23,
        ART_Coautoria = 24,
        ART_Corresponsabilidade = 25,
        ART_Substituição = 26,
        ART_Vinculada = 27,
        ART_Taxa_Mínima = 28,
        ART_Obra_ou_Serviço = 29,
        ART_Obra_ou_Serviço_de_Rotina_Por_Contrato = 30,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_A________Grau_Mínimo = 31,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_A________Grau_Máximo = 32,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_B________Grau_Mínimo = 33,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_B________Grau_Máximo = 34,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_C________Grau_Mínimo = 35,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_C________Grau_Máximo = 36,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_D________Grau_Mínimo = 37,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_D________Grau_Máximo = 38,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_E________Grau_Mínimo = 39,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_E________Grau_Máximo = 40,
        ART_Equipe = 41,
        Registro_de_Atestado________Deferimento = 42,
        Solicitação_de_Análise_de_ART_a_Posteriori = 43,
        Registro_de_Atestado________Solicitação = 44,
        Baixa_de_ART________Solicitação = 45,
        Solicitação_de_Desconto_por_Tempo_de_Registro_Provisório_para_Registro_Definitivo = 46,
        Interrupção_de_Registro________Solicitação = 47,
        Alteração_de_Dados_Cadastrais________Solicitação = 48,
        Comunicação_de_Falecimento = 49,
        Visto_Profissional________Solicitação = 50,
        Desconto_Portador_de_Doença_Grave________Solicitação = 51,
        Cancelamento_de_ART________Solicitação = 52,
        Registro_de_Instituição_de_Ensino = 53,
        Registro_de_Instituição_de_Classe = 54,
        Cancelamento_de_Registro_de_Pessoa_Jurídica________Solicitação = 55,
        Renovação_de_Registro________Empresa_Especial = 56,
        Inclusão_de_Responsável_Técnico = 57,
        Exclusão_de_Responsável_Técnico = 58,
        Alteração_Contratual________Solicitação = 59,
        Anuidade_PJ________Solicitação_Registro = 60,
        Primeira_Anuidade_PF________Nível_Técnico = 61, //Anuidade_PF________Nível_Técnico________Solicitação_Registro = 61,
        Primeira_Anuidade_PF________Nível_Superior = 62, //Anuidade_PF________Nível_Superior________Solicitação_Registro = 62,
        Excepcionalidade = 63,
        Regularização_Pessoa_Física = 64,
        Regularização_Pessoa_Jurídica = 65,
        Expedição_de_Carteira_de_Identidade_Profissional________Solicitação_Anotação_de_Curso = 66,
        Renegociação_Anuidade_PJ = 69,
        Renegociação_Anuidade_PF________Nível_Técnico = 70,
        Renegociação_Anuidade_PF________Nível_Superior = 71,
        Taxa_de_utilização_de_auditório_PF = 72,
        Taxa_de_utilização_de_auditório_PJ = 73,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_A________Grau_Mínimo = 74,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_A________Grau_Máximo = 75,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_B________Grau_Mínimo = 76,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_B________Grau_Máximo = 77,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_C________Grau_Mínimo = 78,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_C________Grau_Máximo = 79,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_D________Grau_Mínimo = 80,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_D________Grau_Máximo = 81,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_E________Grau_Mínimo = 82,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_E________Grau_Máximo = 83,
        INPC = 84, // FISICA
        INPC_ = 85, // JURIDICA
        Dívida_Ativa_em_Fase_Administrativa_PJ_Tributária_____Anuidades_________ = 86,
        Dívida_Ativa_em_Fase_Administrativa_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________ = 87,
        Dívida_Ativa_em_Fase_Executiva_PJ_Tributária_____Anuidades_________ = 88,
        Dívida_Ativa_em_Fase_Executiva_PJ_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________ = 89,
        Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________ = 90,
        Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________ = 91,
        Dívida_Ativa_em_Fase_Executiva_PF_Tributária_____Anuidades_________ = 92,
        Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________ = 93
    }

    public enum ETipoCriterioCobrancaAnuidade
    {
        Anuidade_PJ = ETipoCriterioCobranca.Anuidade_PJ,
        Anuidade_PF________Nível_Técnico = ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico,
        Anuidade_PF________Nível_Superior = ETipoCriterioCobranca.Anuidade_PF________Nível_Superior,
        Renegociação_Anuidade_PJ = ETipoCriterioCobranca.Renegociação_Anuidade_PJ,
        Renegociação_Anuidade_PF________Nível_Técnico = ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico,
        Renegociação_Anuidade_PF________Nível_Superior = ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior,
        Primeira_Anuidade_PF________Nível_Técnico = ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico, 
        Primeira_Anuidade_PF________Nível_Superior = ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior,
        Anuidade_PJ________Solicitação_Registro = ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro
    }

    public enum ETipoCriterioCobrancaAutoInfracaoPF
    {
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_A________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_A________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_A________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_A________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_B________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_B________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_B________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_B________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_C________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_C________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_C________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_C________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_D________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_D________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_D________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_D________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_E________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_E________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_E________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PF________Alínea_E________Grau_Máximo,

    }


    public enum ETipoCriterioCobrancaAutoInfracaoPJ
    {
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_A________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_A________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_A________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_A________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_B________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_B________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_B________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_B________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_C________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_C________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_C________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_C________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_D________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_D________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_D________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_D________Grau_Máximo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_E________Grau_Mínimo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_E________Grau_Mínimo,
        Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_E________Grau_Máximo = ETipoCriterioCobranca.Multa_Por_Exercício_Ilegal_da_Profissão________PJ________Alínea_E________Grau_Máximo,
    }
}