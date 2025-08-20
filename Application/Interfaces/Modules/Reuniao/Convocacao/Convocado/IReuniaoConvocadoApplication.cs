namespace Application.Interfaces.Modules.Reuniao.Convocacao.Convocado
{
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using Application.ViewModel.Reuniao.Convocacao.Convocado;
    using Architecture;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Pessoa;
    public interface IReuniaoConvocadoApplication : IBaseApplication<ReuniaoConvocado>
    {
        VisualizarConvocacaoConvocadoReuniaoViewModel ObterPorID(Guid id);
        List<PessoaFisicaViewModel> ObterConvocadosPorNome(string nome);
        List<PessoaFisicaViewModel> ObterConvocadosPorEmail(string email);
        VisualizarConvocacaoConvocadoReuniaoViewModel RegistrarLeitura(Guid id, UsuarioLogado usuarioLogado);
        VisualizarConvocacaoConvocadoReuniaoViewModel RegistrarPresensa(Guid id, UsuarioLogado usuarioLogado);
        JustificarAusenciaReuniaoConvocacaoViewModel  RegistrarAusencia(JustificarAusenciaReuniaoConvocacaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
    }
}