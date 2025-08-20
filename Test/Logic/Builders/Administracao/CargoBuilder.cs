namespace Test.Logic.Builders.Administracao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using System.Collections.Generic;

    internal class CargoBuilder
    {
        private int _cargoID;
        private string _nome;
        private ETipoBeneficiario _tipoBeneficiarioDiariaValorID;
        private ESituacaoCargo _situacaoValorID;
        private bool pertenceEstruturaBasica;
        private bool requerRegistroCREA;
        private readonly List<PessoaArea> _pessoasAreas = new List<PessoaArea>();
        private readonly List<AreaCargo> _areas = new List<AreaCargo>();
        private readonly List<ColaboradorEnquadramentoFuncional> _enquadramentos = new List<ColaboradorEnquadramentoFuncional>();
        private readonly List<Valor> _tiposConselho = new List<Valor>();

        internal static CargoBuilder CriarUmNovoCargo()
        {
            return new CargoBuilder();
        }

        internal CargoBuilder ComCargoEnum(ECargo cargo)
        {
            _cargoID = cargo.ToInt16();
            _nome = cargo.Descricao();
            return this;
        }

        internal CargoBuilder ComCargoID(int cargoID)
        {
            _cargoID = cargoID;
            return this;
        }

        internal CargoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal CargoBuilder PertenceEstruturaBasica()
        {
            pertenceEstruturaBasica = true;
            return this;
        }

        internal CargoBuilder RequerRegistroNoCREA()
        {
            requerRegistroCREA = true;
            return this;
        }

        internal CargoBuilder ComSituacao(ESituacaoCargo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal CargoBuilder AdicionarPessoaArea(PessoaArea pessoaArea)
        {
            _pessoasAreas.Add(pessoaArea);
            return this;
        }

        internal CargoBuilder AdicionarArea(Area area)
        {
            _areas.Add(new AreaCargo{Area = area }); 
            return this;
        }

        internal CargoBuilder AdicionarEnquadramento(ColaboradorEnquadramentoFuncional enquadramento)
        {
            _enquadramentos.Add(enquadramento);
            return this;
        }

        internal CargoBuilder AdicionarTipoConselho(Valor tipoConselho)
        {
            _tiposConselho.Add(tipoConselho);
            return this;
        }

        internal CargoBuilder ComTipoBeneficiarioDiaria(ETipoBeneficiario tipoBeneficiarioDiariaValorID)
        {
            _tipoBeneficiarioDiariaValorID = tipoBeneficiarioDiariaValorID;
            return this;
        }

        internal Cargo Criar()
        {
            return new Cargo
            {
                Areas = _areas,
                CargoID = _cargoID,
                Enquadramentos = _enquadramentos,
                Nome = _nome,
                PessoasAreas = _pessoasAreas,
                SituacaoValorID = _situacaoValorID,
                TiposConselho = _tiposConselho,
                TipoBeneficiarioDiariaValorID = _tipoBeneficiarioDiariaValorID,
                PertenceEstruturaBasica = pertenceEstruturaBasica,
                RequerRegistroCREA = requerRegistroCREA
            };
        }
    }
}