namespace Domain.Logic.ConstantTypes.Atendimento
{
    public enum ETipoCertidaoPF
    {
        Registro_de_Pessoa_Física = 331,
        Acervo_Técnico_sem_registro = 332,
        Acervo_Técnico_com_registro = 333,
        Georreferenciamento = 334,
        Ética = 335
    }

    public enum ETipoCertidaoPFConsulta
    {
        Registro_de_Pessoa_Física = ETipoCertidaoPF.Registro_de_Pessoa_Física,
        Acervo_Técnico_sem_registro = ETipoCertidaoPF.Acervo_Técnico_sem_registro,
        Georreferenciamento = ETipoCertidaoPF.Georreferenciamento,
        //Ética = ETipoCertidaoPF.Ética
    }
}
