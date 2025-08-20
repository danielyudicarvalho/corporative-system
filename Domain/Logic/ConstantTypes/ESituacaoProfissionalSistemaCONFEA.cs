namespace Domain.Logic.ConstantTypes
{
    public enum ESituacaoProfissionalSistemaCONFEA
    {
        /// <summary>
        /// Estado inicial do registro do profissional no Sistema de Informações Confea/Crea - SIC. Esse estado persiste enquanto o cadastro do profissional não estiver completo (preenchimento de titulação, endereço, anuidades). Uma vez que deixe de ser inativo, o profissional nunca retorna a essa situação.
        /// </summary>
        Inativo = 1,
        /// <summary>
        /// 2. Ativo – Estado do profissional com vínculo ativo com o sistema. É a única situação em que o profissional pode interagir com o sistema (atuar como profissional, emitir ART, etc).
        /// </summary>
        Ativo = 2,
        /// <summary>
        /// 3. Interrompido – Estado em que o profissional não pretende exercer sua profissão (Disposto no Art. 30 da Resolução 1.007/03).
        /// </summary>
        Interrompido = 3,
        /// <summary>
        /// 4. Suspenso – Estado em que o profissional recebeu uma penalidade e não poderá exercer a profissão por um determinado período. Decorrido o tempo da punição, o profissional poderá retornar para a situação ativo (Disposto no Art. 38 da Resolução 1.007/03).
        /// </summary>
        Suspenso = 4,
        /// <summary>
        /// 5. Cancelado (Falta de pagamento de anuidade) – Estado em que o profissional recebeu uma penalidade por deixar de efetuar o pagamento da anuidade durante dois anos consecutivos (Disposto no Art. 42 da Resolução 1.007/03).
        /// </summary>
        Cancelado_____Falta_de_pagamento_de_anuidade_________ = 5,
        /// <summary>
        ///6. Cancelado (Má conduta pública e escândalos praticados) – Estado em que o profissional recebeu uma penalidade por má conduta pública e escândalos praticados (Disposto no Art. 42 da Resolução 1.007/03). 
        /// </summary>
        Cancelado_____Má_conduta_pública_e_escândalos_praticados_________ = 6,
        /// <summary>
        /// 7. Cancelado (Falecimento) – Estado em que o profissional perde o registro em função de seu falecimento (Disposto no Art. 45 da Resolução 1.007/03).
        /// </summary>
        Cancelado_____Falecimento_________ = 7,
        /// <summary>
        /// 8. Cancelado (Condenação em última instância) – Estado em que o profissional recebeu uma penalidade por condenação em última instância em virtude de crime considerado infamante (Disposto no Art. 42 da Resolução 1.007/03).
        /// </summary>
        Cancelado_____Condenação_em_última_instância_________ = 8,
        /// <summary>
        /// 10. Cancelado (Condenação em última instância) – Estado em que o profissional recebeu uma penalidade por condenação em última instância em virtude de crime considerado infamante (Disposto no Art. 42 da Resolução 1.007/03).
        /// </summary>
        _Cancelado_____Condenação_em_última_instância_________ = 10,
        /// <summary>
        /// 12. Migrado CFT Industriais – Estado em que o profissional foi migrado para o Conselho Federal dos Técnicos Industriais (Lei nº 13.639/18).
        /// </summary>
        Migrado_CFT_Industriais = 12,
        Migrado_CFTA = 13
    }
}

