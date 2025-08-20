namespace Domain.Logic.Entities.Cadastro.Postagem
{
    using Arquivo;
    using ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ReceberAR
    {
        public int ControlePostagemID { get; set; }
        public bool RecebeuAR { get; set; }
        public DateTime? DataRecebimento { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public List<int> MotivosDevolucao { get; set; } = new List<int>();
        public Anexo Anexo { get; set; }

        public bool InformouAnexo()
        {
            return Anexo != null && Anexo.Arquivo.Length > 0;
        }

        public bool MotivoExigeAnexo()
        {
            return MotivosDevolucao != null && MotivosDevolucao.Any(m => m != (int)EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios);
        }

        public bool MotivoNaoPermiteAnexo()
        {
            return MotivosDevolucao != null && MotivosDevolucao.Any(m => m == (int)EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios);
        }
    }
}