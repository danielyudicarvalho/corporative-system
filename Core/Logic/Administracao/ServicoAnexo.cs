using Core.Logic.ConstantTypes.Administracao;
using Core.Logic.ConstantTypes.Cadastro;

namespace Core.Logic.Administracao
{
    using ConstantTypes;

    public class ServicoAnexo
    {
        public int ServicoID { get; set; }
        public ETipoAnexoServico TipoAnexoValorID { get; set; }
        public ETipoSexo? TipoSexoValorID { get; set; }
        public bool EhMultiplo { get; set; }
        public bool TemData { get; set; }
        public string LabelData { get; set; }
        public bool Opcional { get; set; }
        public bool AnexoItem { get; set; }

        public virtual Servico Servico { get; set; }
    }
}
