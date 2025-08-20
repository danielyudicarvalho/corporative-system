using Application.Interfaces.Architecture;
using Application.ViewModel.Autenticacao.Perfil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Modules.Autenticacao.Perfil
{
    public interface IConsultaPerfilApplication : IBasePaginacaoApplication<PesquisarPerfilViewModel>
    {
    }
}
