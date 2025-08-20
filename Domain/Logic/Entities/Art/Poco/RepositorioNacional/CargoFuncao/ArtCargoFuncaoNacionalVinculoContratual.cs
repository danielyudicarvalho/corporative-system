namespace Domain.Logic.Entities.Art.Poco.RepositorioNacional.CargoFuncao
{
    using ConstantTypes.Art.RepositorioNacional;
    using ConstantTypes.Atendimento;

    public class ArtCargoFuncaoNacionalVinculoContratual
    {
        public ArtCargoFuncaoNacionalVinculoContratual(VinculoContratual vinculoContratual)
        {
            tipoVinculo = ObterTipoVinculo(vinculoContratual.TipoVinculoValorID);
            unidadeAdministrativa = vinculoContratual.UnidadeAdministrativa?.Descricao;
            identificacao = vinculoContratual.DesignacaoCargoFuncao;
        }

        public int tipoVinculo { get; set; }
        public string unidadeAdministrativa { get; set; }
        public string identificacao { get; set; }

        public int ObterTipoVinculo(ETipoVinculo tipoVinculo)
        {
            var valor = 0;

            switch (tipoVinculo)
            {
                case ETipoVinculo.EMPREGADO:
                    valor = (int) EVinculoContratualArtNacional.Empregado;
                    break;
                case ETipoVinculo.EMPREGADO_PÚBLICO:
                    valor = (int) EVinculoContratualArtNacional.Empregado_público;
                    break;
                case ETipoVinculo.PRESTADOR_DE_SERVIÇOS:
                    valor = (int) EVinculoContratualArtNacional.Prestador_de_serviços;
                    break;
                case ETipoVinculo.SERVIDOR_PÚBLICO:
                    valor = (int) EVinculoContratualArtNacional.Servidor_público;
                    break;
                case ETipoVinculo.SÓCIO:
                    valor = (int) EVinculoContratualArtNacional.Sócio;
                    break;
            }

            return valor;
        }
    }
}