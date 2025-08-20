namespace Application.Logic.Reuniao.Convocacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Convocacao;
    using global::AutoMapper;
    using Interfaces.Modules.Reuniao.Convocacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Reuniao.Convocacao;
    using ViewModel.Reuniao.Convocacao.Convocado;
    using ViewModel.Reuniao.Pauta.Visualizar;
    using static System.DateTime;

    public class ReuniaoConvocacaoApplication : BaseApplication<ReuniaoConvocacao>, IReuniaoConvocacaoApplication
    {
        private readonly IReuniaoConvocacaoService _service;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IMensagemPadraoService _mensagemPadraoService;
        private readonly IAreaRepository _areaRepository;

        public ReuniaoConvocacaoApplication(IReuniaoConvocacaoService service, IProfissionalSistemaRepository profissionalSistemaRepository, IMensagemPadraoService mensagemPadraoService, IAreaRepository areaRepository)
        {
            _service = service;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            _mensagemPadraoService = mensagemPadraoService;
            _areaRepository = areaRepository;
        }

        public GerarOuAlterarConvocacaoViewModel ObterPautaParaGerarConvocacao(int reuniaoPautaID, string enderecoDaAplicacao)
        {
            var pauta = _service.ObterPautaParaGerarConvocacao(reuniaoPautaID);

            var viewModel = Mapper.Map<GerarOuAlterarConvocacaoViewModel>(pauta);
            viewModel.AdicionarMensagens(pauta.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            var tipoMensagemPadrao = new[] { EFinalidadeReuniao.Comissão, EFinalidadeReuniao.Diretoria, EFinalidadeReuniao.Câmara_especializada }.Contains(pauta.Agenda.FinalidadeValorID) ? ETipoMensagemPadrao.Convocação_Reunião_de_Câmara : pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária ? ETipoMensagemPadrao.Convocação_Reunião_Sessão_Plenária : 0;
            var parametros = new List<object>
            {
                enderecoDaAplicacao,
                $"{Today.Day} de {((EMes)Today.Month).Descricao()} de {Today.Year}",
                pauta.Agenda.Numero,
                pauta.Agenda.TipoReuniaoValorID.Descricao()
            };
            ProfissionalSistema presidenteOuVicePresidente = null;

            if (tipoMensagemPadrao == ETipoMensagemPadrao.Convocação_Reunião_Sessão_Plenária || EFinalidadeReuniao.Diretoria == pauta.Agenda.FinalidadeValorID)
            {
                presidenteOuVicePresidente = _profissionalSistemaRepository.ObterPresidenteOuVicePresidenteEmExercicio();
                viewModel.Presidente = Mapper.Map<AdicionarConvocadoIntegranteViewModel>(presidenteOuVicePresidente);
            }

            if (tipoMensagemPadrao == ETipoMensagemPadrao.Convocação_Reunião_de_Câmara)
            {
                var area = pauta.Agenda.Area ?? _areaRepository.ObterPorID((int)EArea.DIRETORIA);
                var coordenadorOuCoordenadorAdjunto = _profissionalSistemaRepository.ObterCoordenadorOuCoordenadorAdjuntoEmExercicio(area.AreaID);

                parametros.Add($"{area.Descricao}-{area.Sigla}");
                parametros.Add($"{pauta.Agenda.DataHoraInicio.Day} de {((EMes)pauta.Agenda.DataHoraInicio.Month).Descricao().ToLower()} de {pauta.Agenda.DataHoraInicio.Year}");
                parametros.Add($"{pauta.Agenda.DataHoraInicio.Hour.ToString().PadLeft(2, '0')}h{pauta.Agenda.DataHoraInicio.Minute.ToString().PadLeft(2, '0')}");
                parametros.Add(coordenadorOuCoordenadorAdjunto?.Nome);
                parametros.Add(coordenadorOuCoordenadorAdjunto?.PessoasAreasValidas.FirstOrDefault(pa => new[] { (int)ECargo.COORDENADOR, (int)ECargo.COORDENADOR_ADJUNTO }.Contains((int)pa.CargoID))?.Cargo?.Nome);
            }
            else if (tipoMensagemPadrao == ETipoMensagemPadrao.Convocação_Reunião_Sessão_Plenária)
            {
                parametros.Add($"{pauta.Agenda.DataHoraInicio.Day} de {((EMes)pauta.Agenda.DataHoraInicio.Month).Descricao().ToLower()} de {pauta.Agenda.DataHoraInicio.Year}");
                parametros.Add($"{pauta.Agenda.DataHoraInicio.Hour.ToString().PadLeft(2, '0')}h{pauta.Agenda.DataHoraInicio.Minute.ToString().PadLeft(2, '0')}");
                parametros.Add(string.Join(", ", presidenteOuVicePresidente?.TitulosValidos?.ToList().Select(t => t.TituloProfissional.Abreviacao)));
                parametros.Add(presidenteOuVicePresidente?.Nome);
                parametros.Add(presidenteOuVicePresidente?.PessoasAreasValidas.FirstOrDefault(pa => new[] { (int)ECargo.PRESIDENTE, (int)ECargo._1º_VICE___PRESIDENTE, (int)ECargo._2º_VICE___PRESIDENTE }.Contains((int)pa.CargoID))?.Cargo?.Nome);
            }

            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(tipoMensagemPadrao, parametros.ToArray());
            if (!mensagemPadrao.EhValido)
            {
                viewModel.AdicionarQuebrasDeRegra(mensagemPadrao.ObterMensagens());
                return viewModel;
            }

            viewModel.Texto = mensagemPadrao.MensagemFormatada;
            return viewModel;
        }

        public GerarOuAlterarConvocacaoViewModel Gerar(GerarOuAlterarConvocacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Gerar(viewModel.ReuniaoPautaID, viewModel.Texto, Mapper.Map<List<ReuniaoConvocado>>(viewModel.ConvocadosAdicionados) ?? new List<ReuniaoConvocado>(), viewModel.ObterListaConselheirosOuIntegrantesSelecionados(), viewModel.Presidente?.Selecionado ?? false ? viewModel.Presidente.PessoaAreaID : (int?)null, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public GerarOuAlterarConvocacaoViewModel ObterParaAlterar(int reuniaoConvocacaoID)
        {
            Entidade = _service.ObterParaAlterar(reuniaoConvocacaoID);

            var viewModel = Mapper.Map<GerarOuAlterarConvocacaoViewModel>(Entidade);

            if (viewModel.EhValido && Entidade.Pauta.Agenda.FinalidadeValorID == EFinalidadeReuniao.Plenária)
            {
                var presidenteOuVicePresidente = _profissionalSistemaRepository.ObterPresidenteOuVicePresidenteEmExercicio();
                viewModel.Presidente = Mapper.Map<AdicionarConvocadoIntegranteViewModel>(presidenteOuVicePresidente);
                viewModel.Presidente.Selecionado = Entidade.ConvocadosAtivos.Any(c => c.PessoaFisicaID == viewModel.Presidente.PessoaID);
            }

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerarOuAlterarConvocacaoViewModel Alterar(GerarOuAlterarConvocacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Alterar(viewModel.ReuniaoConvocacaoID, viewModel.Texto, Mapper.Map<List<ReuniaoConvocado>>(viewModel.ConvocadosAdicionados) ?? new List<ReuniaoConvocado>(), viewModel.ObterListaConselheirosOuIntegrantesSelecionados(), viewModel.Presidente?.Selecionado ?? false ? viewModel.Presidente.PessoaAreaID : (int?)null, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public void AdicionarConvocado(AdicionarConvocadoConvocacaoGeradaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarConvocados(viewModel.ReuniaoConvocacaoID, (viewModel.Convocado?.PessoaFisicaID.HasValue ?? false) || !string.IsNullOrWhiteSpace(viewModel.Convocado?.Nome) ? Mapper.Map<ReuniaoConvocado>(viewModel.Convocado) : null, viewModel.ObterListaConselheirosOuIntegrantesSelecionados(), viewModel.Presidente?.Selecionado ?? false ? viewModel.Presidente.PessoaAreaID : (int?)null, usuarioLogado);
        }

        public VisualizarReuniaoPautaViewModel CancelarConvocado(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarConvocado(reuniaoConvocacaoID, id, usuarioLogado);

            var visualizarPautaViewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade.Pauta);
            visualizarPautaViewModel.EhValido = Entidade.EhValido;
            visualizarPautaViewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return visualizarPautaViewModel;
        }

        public VisualizarReuniaoPautaViewModel Enviar(int reuniaoConvocacaoID, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Enviar(reuniaoConvocacaoID, enderecoDaAplicacao, usuarioLogado);

            var visualizarPautaViewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade.Pauta);
            visualizarPautaViewModel.EhValido = Entidade.EhValido;
            visualizarPautaViewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return visualizarPautaViewModel;
        }

        public ReenviarConvocacaoConvocadoViewModel ObterConvocadoParaReenviarConvocacao(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado)
        {
            var convocado = _service.ObterConvocadoParaReenviarConvocacao(reuniaoConvocacaoID, id, usuarioLogado);

            var viewModel = Mapper.Map<ReenviarConvocacaoConvocadoViewModel>(convocado);
            viewModel.AdicionarMensagens(convocado.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoPautaViewModel Reenviar(ReenviarConvocacaoConvocadoViewModel viewModel, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Reenviar(viewModel.ReuniaoConvocacaoID, viewModel.Id, viewModel.Email,viewModel.Texto, enderecoDaAplicacao, usuarioLogado);

            var visualizarPautaViewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade.Pauta);
            visualizarPautaViewModel.EhValido = Entidade.EhValido;
            visualizarPautaViewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return visualizarPautaViewModel;
        }

        public VisualizarReuniaoPautaViewModel SolicitarConvocacaoSuplente(int reuniaoConvocacaoID, Guid id, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SolicitarConvocacaoSuplente(reuniaoConvocacaoID, id, enderecoDaAplicacao, usuarioLogado);

            var visualizarPautaViewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade.Pauta);
            visualizarPautaViewModel.EhValido = Entidade.EhValido;
            visualizarPautaViewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return visualizarPautaViewModel;
        }

        public AdicionarConvocadoConvocacaoGeradaViewModel ObterParaAdicionarConvocado(int reuniaoConvocacaoID)
        {
            Entidade = _service.ObterPorID(reuniaoConvocacaoID);

            var viewModel = Mapper.Map<AdicionarConvocadoConvocacaoGeradaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            if (!new[] { EFinalidadeReuniao.Diretoria, EFinalidadeReuniao.Plenária }.Contains(Entidade.Pauta.Agenda.FinalidadeValorID)) return viewModel;

            var presidenteOuVicePresidente = _profissionalSistemaRepository.ObterPresidenteOuVicePresidenteEmExercicio();
            if (presidenteOuVicePresidente == null || Entidade.ConvocadosAtivos.Any(c => c.PessoaFisicaID == presidenteOuVicePresidente.PessoaID)) return viewModel;

            viewModel.Presidente = Mapper.Map<AdicionarConvocadoIntegranteViewModel>(presidenteOuVicePresidente);
            return viewModel;
        }
    }
}