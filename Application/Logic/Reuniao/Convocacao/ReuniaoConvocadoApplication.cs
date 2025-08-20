namespace Application.Logic.Reuniao.Convocacao
{
    using System;
    using Application.ViewModel.Reuniao.Convocacao.Convocado;
    using Architecture;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao;
    using global::AutoMapper;
    using Interfaces.Modules.Reuniao.Convocacao.Convocado;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Pessoa;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Convocacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    public class ReuniaoConvocadoApplication : BaseApplication<ReuniaoConvocado>, IReuniaoConvocadoApplication
    {
        private readonly IReuniaoConvocadoRepository _repository;
        private readonly IParticipanteReuniaoConvocacaoService participanteReuniaoConvocacaoService;

        public ReuniaoConvocadoApplication(IReuniaoConvocadoRepository repository, IParticipanteReuniaoConvocacaoService participanteReuniaoConvocacaoService)
        {
            _repository = repository;
            this.participanteReuniaoConvocacaoService = participanteReuniaoConvocacaoService;
        }

        public VisualizarConvocacaoConvocadoReuniaoViewModel ObterPorID(Guid id)
        {
            return Mapper.Map<VisualizarConvocacaoConvocadoReuniaoViewModel>(_repository.ObterPorGuid(id));
        }

        public List<PessoaFisicaViewModel> ObterConvocadosPorNome(string nome)
        {
            return Mapper.Map<List<PessoaFisicaViewModel>>(_repository.ObterConvocadosPorNome(nome));
        }

        public List<PessoaFisicaViewModel> ObterConvocadosPorEmail(string email)
        {
            return Mapper.Map<List<PessoaFisicaViewModel>>(_repository.ObterConvocadosPorEmail(email));
        }

        public VisualizarConvocacaoConvocadoReuniaoViewModel RegistrarLeitura(Guid id, UsuarioLogado usuarioLogado)
        {
           participanteReuniaoConvocacaoService.RegistrarLeitura(id, usuarioLogado);
           return ObterPorID(id);
        }

        public JustificarAusenciaReuniaoConvocacaoViewModel RegistrarAusencia(JustificarAusenciaReuniaoConvocacaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var convocacao = participanteReuniaoConvocacaoService.RegistrarAusencia(viewModel.Id, viewModel.Justificativa, Mapper.Map<Anexo>(viewModel.Anexo),nomeBanco, usuarioLogado);
            viewModel.AdicionarMensagens(convocacao.ObterMensagens());
            viewModel.EhValido = convocacao.EhValido;
            return viewModel;
        }

        public VisualizarConvocacaoConvocadoReuniaoViewModel RegistrarPresensa(Guid id, UsuarioLogado usuarioLogado)
        {
            var convocacao = participanteReuniaoConvocacaoService.RegistrarPresenca(id, usuarioLogado);
            var viewModel = ObterPorID(id);
            viewModel.AdicionarMensagens(convocacao.ObterMensagens());
            viewModel.EhValido = convocacao.EhValido;
            return viewModel;
        }
    }
}