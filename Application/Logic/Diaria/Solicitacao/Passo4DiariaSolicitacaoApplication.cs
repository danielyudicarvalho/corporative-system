namespace Application.Logic.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using global::AutoMapper;
    using System;
    using System.Linq;
    using ViewModel.Cadastro.Arquivo.Anexo;
    using ViewModel.Diaria.Solicitacao.Passo;

    public partial class DiariaSolicitacaoApplication
    {
        public Passo4ComplementoViewModel ObterParaAlterarComplemento(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaAlterar(diariaSolicitacaoID);

            var viewModel = Mapper.Map<Passo4ComplementoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            if (!viewModel.DeveInformarJustificativaComplemento)
                viewModel.DeveInformarJustificativaComplemento = _service.DeveInformarJustificativaComplemento(diariaSolicitacaoID);

            viewModel.QtdDiasSolicitacao = _configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Limite_início_permanência_solicitação)?.Inteiro ?? 0;
            viewModel.QtdDiasPrevisaoVoo = _configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Limite_data_previsão_voo)?.Inteiro ?? 0;
            return viewModel;
        }

        public Passo4ComplementoViewModel InformarComplemento(Passo4ComplementoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarComplemento(Mapper.Map<DiariaSolicitacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovoAnexoViewModel AdicionarAnexoComplemento(Passo4ComplementoViewModel viewModel, NovoAnexoViewModel anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarAnexoComplemento(viewModel.DiariaSolicitacaoID, Mapper.Map<Anexo>(anexo), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (!viewModel.EhValido) return anexo;

            anexo.ArquivoID = Entidade.Anexos.Last(a => a.SituacaoValorID == ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE && !a.Cancelado).SumarioAnexo.ArquivoID;
            return anexo;
        }

        public Passo4ComplementoViewModel MarcarAnexoParaSerCancelado(int diariaSolicitacaoID, Guid arquivoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MarcarAnexoParaSerCancelado(diariaSolicitacaoID, arquivoID, usuarioLogado);

            var viewModel = Mapper.Map<Passo4ComplementoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}