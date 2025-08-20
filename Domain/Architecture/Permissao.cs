using System;
using Domain.Logic.ConstantTypes.Autenticacao;

namespace Domain.Architecture
{
    [Serializable]
    public class Permissao
    {
        public string Controller { get; set; }
        public string Action { get; set; }
        public EOperacao Operacao { get; set; }
    }
}