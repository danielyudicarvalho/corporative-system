namespace Test.Logic.Builders.Cadastro.Postagem
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.Correios;

    internal class MotivoDevolucaoARBuilder
    {
        private int _motivoDevolucaoARID;
        private string _descricao;
        private bool _visivel;

        internal static MotivoDevolucaoARBuilder CriarUmNovoMotivoDevolucaoAR()
        {
            return new MotivoDevolucaoARBuilder();
        }

        internal MotivoDevolucaoARBuilder ComMotivoDevolucaoARID(EMotivoDevolucaoAR motivo)
        {
            _motivoDevolucaoARID = (int)motivo;
            _descricao = motivo.Descricao();
            return this;
        }

        internal MotivoDevolucaoARBuilder ComMotivoDevolucaoARID(int motivoDevolucaoARID)
        {
            _motivoDevolucaoARID = motivoDevolucaoARID;
            return this;
        }

        internal MotivoDevolucaoARBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal MotivoDevolucaoARBuilder SendoVisivel()
        {
            _visivel = true;
            return this;
        }

        internal MotivoDevolucaoAR Criar()
        {
            return new MotivoDevolucaoAR
            {
                Descricao = _descricao,
                MotivoDevolucaoARID = _motivoDevolucaoARID,
                Visivel = _visivel
            };
        }
    }
}