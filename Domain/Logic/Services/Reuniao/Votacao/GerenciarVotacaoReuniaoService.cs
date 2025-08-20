namespace Domain.Logic.Services.Reuniao.Votacao
{
    using ConstantTypes.Reuniao;
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public partial class ReuniaoService
    {
        public Reuniao ObterParaColocarEmVotacao(Guid codigo)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (reuniao.EhValido)
                reuniao.VerificaSePodeColocarEmVotacao();

            return reuniao;
        }

        public Reuniao ColocarEmVotacao(Guid codigo, ETipoVotacaoReuniao tipoVotacao, List<int> itens, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            if (itens == null || !itens.Any())
            {
                reuniao.AdicionarQuebraDeRegra("Informe ao menos um item para colocar em votação!");
                return reuniao;
            }

            reuniao.ColocarEmVotacao(tipoVotacao, itens, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Os itens foram colocados em votação!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível colocar os itnes em votação!");

            return reuniao;
        }

        public Reuniao CancelarVotacao(Guid codigo, int reuniaoVotacaoID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.CancelarVotacao(reuniaoVotacaoID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Votação cancelada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível cancelar a votação!");

            return reuniao;
        }

        public Reuniao CancelarItemVotacao(Guid codigo, int reuniaoVotacaoItemID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.CancelarItemVotacao(reuniaoVotacaoItemID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Item da Votação cancelada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível cancelar o item da votação!");

            return reuniao;
        }

        public Reuniao AdicionarOpcaoVotacao(Guid codigo, string descricao, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.AdicionarOpcaoVotacao(descricao, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"Opção {descricao} adicionada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível adicionar a opção {descricao}!");

            return reuniao;
        }

        public Reuniao CancelarOpcaoVotacao(Guid codigo, int reuniaoVotacaoOpcaoID, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.CancelarOpcaoVotacao(reuniaoVotacaoOpcaoID, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var descricao = reuniao.ObterUltimaVotacaoComSituacao(ConstantTypes.ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO)?.Opcoes?.FirstOrDefault(o => o.ReuniaoVotacaoOpcaoID == reuniaoVotacaoOpcaoID)?.Descricao;
            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"Opção {descricao} cancelada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível cancelar a opção {descricao}!");

            return reuniao;
        }

        public Reuniao EncerrarVotacao(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.EncerrarVotacao(usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Votação encerrada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi encerrar a votação!");

            return reuniao;
        }
    }
}