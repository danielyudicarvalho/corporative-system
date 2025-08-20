using System;
using System.Collections.Generic;

namespace Core.Logic.Cadastro.Postagem
{
    public class ReceberAR
    {
        public ReceberAR()
        {
            MotivosDevolucao = new List<int>();
            Anexos = new List<Anexo>();
        }

        public int ControlePostagemID { get; set; }

        public bool? RecebeuAR { get; set; }
        public DateTime? DataRecebimento{ get; set; }
        public DateTime? DataDevolucao { get; set; }

        public List<int> MotivosDevolucao { get; set; }
        public List<Anexo> Anexos { get; set; }
    }
}