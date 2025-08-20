namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.Collections.Generic;

    internal class ProcessoAIInstanciaJulgadoraBuilder
    {
        private int _processoAIInstanciaJulgadoraID;
        private string _descricao;
        private int? _areaID;
        private ESituacao _situacaoValorID;
        private ETipoInstanciaJulgadora _tipoInstanciaJulgadoraValorID;
        private int? _processoAIProximaInstanciaJulgadoraID;
        private Area _area;
        private ProcessoAIInstanciaJulgadora _processoAIProximaInstanciaJulgadora;
        private readonly List<Valor> _niveis = new List<Valor>();
        private readonly IList<Cargo> cargos = new List<Cargo>();

        internal static ProcessoAIInstanciaJulgadoraBuilder CriarUmNovoProcessoAIInstanciaJulgadora()
        {
            return new ProcessoAIInstanciaJulgadoraBuilder();
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComProcessoAIInstanciaJulgadoraID(int processoAIInstanciaJulgadoraID)
        {
            _processoAIInstanciaJulgadoraID = processoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora tipoInstanciaJulgadoraValorID)
        {
            _tipoInstanciaJulgadoraValorID = tipoInstanciaJulgadoraValorID;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComProcessoAIProximaInstanciaJulgadoraID(int processoAIProximaInstanciaJulgadoraID)
        {
            _processoAIProximaInstanciaJulgadoraID = processoAIProximaInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder ComProximaInstanciaJulgadora(ProcessoAIInstanciaJulgadora processoAIProximaInstanciaJulgadora)
        {
            _processoAIProximaInstanciaJulgadora = processoAIProximaInstanciaJulgadora;
            _processoAIProximaInstanciaJulgadoraID = processoAIProximaInstanciaJulgadora.ProcessoAIInstanciaJulgadoraID;
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder AdicionarNivel(Valor nivel)
        {
            _niveis.Add(nivel);
            return this;
        }

        internal ProcessoAIInstanciaJulgadoraBuilder AdicionarCargo(Cargo cargo)
        {
            cargos.Add(cargo);
            return this;
        }

        internal ProcessoAIInstanciaJulgadora Criar()
        {
            return new ProcessoAIInstanciaJulgadora
            {
                TipoInstanciaJulgadoraValorID = _tipoInstanciaJulgadoraValorID,
                Area = _area,
                AreaID = _areaID,
                Descricao = _descricao,
                ProcessoAIInstanciaJulgadoraID = _processoAIInstanciaJulgadoraID,
                SituacaoValorID = _situacaoValorID,
                ProcessoAIProximaInstanciaJulgadora = _processoAIProximaInstanciaJulgadora,
                ProcessoAIProximaInstanciaJulgadoraID = _processoAIProximaInstanciaJulgadoraID,
                Niveis = _niveis,
                Cargos = cargos
            };
        }
    }
}