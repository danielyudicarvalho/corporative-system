namespace Application.Logic.Cadastro.Feriado
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Interfaces.Modules.Cadastro.Feriado;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Feriado;
    using static System.DateTime;

    public class FeriadoApplication : BaseApplication<Feriado>, IFeriadoApplication
    {
        private readonly IFeriadoRepository _repository;
        private readonly IFeriadoAnoRepository _feriadoAnoRepository;
        private readonly IFeriadoService _service;

        public FeriadoApplication(IFeriadoRepository repository, IFeriadoAnoRepository feriadoAnoRepository, IFeriadoService service)
        {
            _repository = repository;
            _feriadoAnoRepository = feriadoAnoRepository;
            _service = service;
        }

        public List<SelectListItem> ObterFeriadosAtivosSemMesDiaSelectListItem()
        {
            return _repository.ObterFeriadosAtivosSemMesDia().OrderBy(f => f.Nome).Select(f => new SelectListItem { Text = f.Nome, Value = f.FeriadoID.ToString() }).ToList();
        }

        public void CancelarFeriadoAno(int feriadoID, int feriadoAnoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarFeriadoAno(feriadoID, feriadoAnoID, usuarioLogado);
        }

        public InserirFeriadoAnoViewModel InserirFeriadoAno(InserirFeriadoAnoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirFeriadoAno(viewModel.NovoFeriadoID ?? 0, viewModel.Data ?? MinValue, viewModel.Justificativa, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<SelectListItem> ObterAnosUtilizadosSelectListItem()
        {
            return _feriadoAnoRepository.ObterTodos().Select(f => f.Ano).Distinct().OrderBy(ano => ano).Select(ano => new SelectListItem { Text = ano.ToString(), Value = ano.ToString() }).ToList();
        }

        public List<SelectListItem> ObterDiasUtilizadosSelectListItem()
        {
            return _feriadoAnoRepository.ObterTodos().Select(f => f.Dia).Distinct().OrderBy(dia => dia).Select(dia => new SelectListItem { Text = dia.ToString(), Value = dia.ToString() }).ToList();
        }

        public List<SelectListItem> ObterMesesUtilizadosSelectListItem()
        {
            return _feriadoAnoRepository.ObterTodos().Select(f => f.Mes).ToList().Distinct().OrderBy(mes => mes).Select(mes => new SelectListItem { Text = mes.Descricao(), Value = ((int)mes).ToString() }).ToList();
        }

        public DateTime ObterDiaUtilMaisProximo(DateTime data)
        {
            return _repository.ObterDiaUtilMaisProximo(data);
        }
    }
}