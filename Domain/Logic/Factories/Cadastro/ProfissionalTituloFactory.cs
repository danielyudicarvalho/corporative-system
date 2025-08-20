using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Domain.Logic.Factories.Cadastro
{
    using ConstantTypes;
    using Entities.Cadastro;
    using Interfaces.Factories.Cadastro;

    public class ProfissionalTituloFactory : IProfissionalTituloFactory
    {
        private ProfissionalTitulo _profissionalTitulo;

        public ProfissionalTitulo ProfissionalTituloValido
        {
            get
            {
                MontarProfissionalTituloBasico();
                return _profissionalTitulo;
            }
        }


        private void MontarProfissionalTituloBasico()
        {
            _profissionalTitulo = new ProfissionalTitulo { SituacaoValorID = ESituacaoProfissionalTitulo.ATIVO, TituloProfissional = new TituloProfissional() };
        }
    }
}