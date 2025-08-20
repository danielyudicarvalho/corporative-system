namespace Domain.Logic.ConstantTypes.Atendimento
{
    public enum ETipoCertidaoPJ
    {
        Registro_de_Pessoa_Jurídica = 341,
        //Empresa_Especial = 342,
        //Cadastro_de_Agrotóxico = 343,
        //Consórcio = 344,
        Registro_Temporário_para_Execução_de_Obra__Serviço = 346,
        Registro_Temporário_para_Participação_em_Licitações = 347,
        Acervo_Operacional = 1110
    }

    public enum ETipoCertidaoPJConsulta
    {
        Registro_de_Pessoa_Jurídica = ETipoCertidaoPJ.Registro_de_Pessoa_Jurídica,
        //Empresa_Especial = ETipoCertidaoPJ.Empresa_Especial,
        //Cadastro_de_Agrotóxico = ETipoCertidaoPJ.Cadastro_de_Agrotóxico,
        //Consórcio = ETipoCertidaoPJ.Consórcio,
        Registro_Temporário_para_Participação_em_Licitações = ETipoCertidaoPJ.Registro_Temporário_para_Participação_em_Licitações,
        Registro_Temporário_para_Execução_de_Obra__Serviço = ETipoCertidaoPJ.Registro_Temporário_para_Execução_de_Obra__Serviço,
        Acervo_Operacional = ETipoCertidaoPJ.Acervo_Operacional
    }
}
