using Domain.Logic.ConstantTypes.Autenticacao;
using Domain.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModel.Autenticacao.Perfil
{
    public class ResultadoConsultaPerfilViewModel
    {
        public int PerfilID { get; set; }
        public string Nome { get; set; }
        public ESituacaoPerfil SituacaoID { get; set; }
        public int Peso { get; set; }
        public EGrupoPerfil GrupoPerfilID { get; set; }
        public bool ValidaHorarioAcesso { get; set; }
        public bool ValidaAfastamento { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

    }
}
