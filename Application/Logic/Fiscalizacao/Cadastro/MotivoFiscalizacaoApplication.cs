using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Application.Architecture;
using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
using Application.ViewModel.Fiscalizacao.Cadastro.MotivoFiscalizacao;
using AutoMapper;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;

namespace Application.Logic.Fiscalizacao.Cadastro
{
    public class MotivoFiscalizacaoApplication : BaseApplication<MotivoFiscalizacao>,IMotivoFiscalizacaoApplication
    {
        private readonly IMotivoFiscalizacaoRepository repository;
        public MotivoFiscalizacaoApplication(IMotivoFiscalizacaoRepository repository)
        {
            this.repository = repository;
        }

        public IEnumerable<MotivoFiscalizacaoViewModel> ObterAtivosPorTipo(ETipoMotivoFiscalizacao tipoMotivoFiscalizacao)
        {
            return Mapper.Map<IEnumerable<MotivoFiscalizacaoViewModel>>(repository.ObterAtivos(tipoMotivoFiscalizacao));
        }

        public IEnumerable<SelectListItem> ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao tipoMotivoFiscalizacao)
        {
            return repository.ObterAtivos(tipoMotivoFiscalizacao).Select(m=>new SelectListItem {Text =m.Descricao,Value = m.MotivoFiscalizacaoID.ToString()});
        }

        public IEnumerable<SelectListItem> ObterSelectListItemsAtivosMapaFiscalizacao()
        {
            return repository.ObterOsMotivosQuePodeVisualizarNoMapa().Select(m => new SelectListItem { Text = m.Descricao, Value = m.MotivoFiscalizacaoID.ToString() });
        }


    }
}
