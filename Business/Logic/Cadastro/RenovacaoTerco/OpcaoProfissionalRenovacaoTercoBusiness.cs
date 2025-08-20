namespace Business.Logic.Cadastro.RenovacaoTerco
{
    using Repository.Logic.Modules.Cadastro.RenovacaoTerco;
    using Repository.Logic.Modules.ICadastro.RenovacaoTerco;

    public class OpcaoProfissionalRenovacaoTercoBusiness
    {
        private readonly IOpcaoProfissionalRenovacaoTercoRepository _repository;

        public OpcaoProfissionalRenovacaoTercoBusiness()
        {
            _repository = new OpcaoProfissionalRenovacaoTercoRepository();
        }

        public bool OptouPeloTituloPorCalendario(int profissionalSistemaID, int calendarioRenovacaoTercoID)
        {
            return _repository.OptouPeloTituloPorCalendario(profissionalSistemaID, calendarioRenovacaoTercoID);
        }

        public bool OptouPelaEntidadeClassePorCalendario(int profissionalSistemaID, int calendarioRenovacaoTercoID)
        {
            return _repository.OptouPelaEntidadeClassePorCalendario(profissionalSistemaID, calendarioRenovacaoTercoID);
        }
    }
}