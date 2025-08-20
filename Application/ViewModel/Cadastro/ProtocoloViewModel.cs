namespace Application.ViewModel.Cadastro
{
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;

    public class ProtocoloViewModel
    {
        public ProtocoloViewModel()
        {
            ProtocolosFilhos = new List<ProtocoloViewModel>();
        }

        public long ProtocoloID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string Tipo { get; set; }
        public long? ProtocoloPaiID { get; set; }

        public ProtocoloViewModel ProtocoloPai { get; set; }
        public List<ProtocoloViewModel> ProtocolosFilhos { get; set; }

        public ETipoProtocolo TipoProtocoloValorID { get; set; }
        public string ProtocoloFormatado { get; set; }
        public ETipoProtocolo TipoProtocolo { get; set; }
    }
}