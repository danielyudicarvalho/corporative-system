namespace Application.ViewModel.Cadastro.Componentes.Telefone
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [Serializable]
    public class TelefoneViewModel
    {
        public TelefoneViewModel()
        {
            Guid = Guid.NewGuid();
        }

        public Guid Guid { get; set; }
        public int TelefoneID { get; set; }

        [DisplayName("Tipo de Telefone:"), Required(ErrorMessage = "Informe o Tipo de Telefone!")]
        public ETipoTelefone? TipoTelefoneValorID { get; set; }

        [DisplayName("DDD:"), Required(ErrorMessage = "Informe o DDD!")]
        public ECodigoDDD? DDD { get; set; }

        [StringLength(9, ErrorMessage = "O Número deve ter no mínimo 8 e no máximo 9 caracteres!", MinimumLength = 8)]
        [DisplayName("Número:"), Required(ErrorMessage = "Informe o Número!")]
        public string Numero { get; set; }

        [DisplayName("Operadora:")]
        public EOperadora? OperadoraValorID { get; set; }

        [DisplayName("Contato:")]
        public string Contato { get; set; }

        private List<Telefone> telefones;
        public List<Telefone> Telefones
        {
            get { return telefones ?? (telefones = new List<Telefone>()); }
            set { telefones = value; }
        }
    }
}