namespace Domain.Logic.ConstantTypes.Diaria
{
    /// <summary>
    /// Enum para definir o tipo de trecho de passagem aérea
    /// </summary>
    public enum ETipoTrechoPassagem
    {
        /// <summary>
        /// Ida e volta - trecho completo (comportamento atual)
        /// </summary>
        Ida_e_Volta = 1000,
        
        /// <summary>
        /// Apenas ida - quando o CREA-MS custeia somente o trecho de ida
        /// </summary>
        Apenas_Ida = 1001,
        
        /// <summary>
        /// Apenas volta - quando o CREA-MS custeia somente o trecho de volta
        /// </summary>
        Apenas_Volta = 1002
    }
}