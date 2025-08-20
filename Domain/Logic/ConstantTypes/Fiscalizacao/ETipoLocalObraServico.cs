namespace Domain.Logic.ConstantTypes.Fiscalizacao
{
    /**
     * Tipo local da Obra 
     * Table: MotivoFiscalizacao
     * ID: MotivoFiscalizacaoID 
     * Foreign key: TipoMotivoFiscalizacaoVarlorID = Valor.ValorID = 526
     */
    public enum ETipoLocalObraServico
    {
        Lavoura = 9,
        Cartório = 11,
        Revendas_de_Defensivos_Agricolas = 46,
        Receituário_Agronômico = 49,
        Decisão_de_Câmara_Especializada___________Plenário = 56
    }
}