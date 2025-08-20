namespace Test.Logic.Builders.Diaria.Solicitacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using System;

    internal class DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder
    {
        private int _diariaSolicitacaoDisponibilidadeOrcamentariaID;
        private int _diariaSolicitacaoID;
        private int _diariaSolicitacaoAnexoID;
        private bool _possuiDisponibilidade;
        private int? _diariaMotivoRejeicaoID;
        private string _observacao;
        private ESituacaoDiariaSolicitacaoDisponibilidadeOrcamentaria _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DiariaSolicitacao _solicitacao;
        private DiariaMotivo _diariaMotivoRejeicao;
        private DiariaSolicitacaoAnexo _solicitacaoAnexo;

        internal static DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder CriarUmaNovaDiariaSolicitacaoDisponibilidadeOrcamentaria()
        {
            return new DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder();
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComDiariaSolicitacaoDisponibilidadeOrcamentariaID(int diariaSolicitacaoDisponibilidadeOrcamentariaID)
        {
            _diariaSolicitacaoDisponibilidadeOrcamentariaID = diariaSolicitacaoDisponibilidadeOrcamentariaID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComSolicitacao(DiariaSolicitacao diariaSolicitacao)
        {
            _solicitacao = diariaSolicitacao;
            _diariaSolicitacaoID = diariaSolicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder PossuindoDisponibilidade()
        {
            _possuiDisponibilidade = true;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComDiariaMotivoRejeicaoID(int diariaMotivoRejeicaoID)
        {
            _diariaMotivoRejeicaoID = diariaMotivoRejeicaoID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComDiariaMotivoRejeicao(DiariaMotivo diariaMotivoRejeicao)
        {
            _diariaMotivoRejeicao = diariaMotivoRejeicao;
            _diariaMotivoRejeicaoID = diariaMotivoRejeicao.DiariaMotivoID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComDiariaSolicitacaoAnexoID(int diariaSolicitacaoAnexoID)
        {
            _diariaSolicitacaoAnexoID = diariaSolicitacaoAnexoID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComSolicitacaoAnexo(DiariaSolicitacaoAnexo solicitacaoAnexo)
        {
            _solicitacaoAnexo = solicitacaoAnexo;
            _diariaSolicitacaoAnexoID = solicitacaoAnexo.DiariaSolicitacaoAnexoID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComSituacao(ESituacaoDiariaSolicitacaoDisponibilidadeOrcamentaria situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaSolicitacaoDisponibilidadeOrcamentaria Criar()
        {
            return new DiariaSolicitacaoDisponibilidadeOrcamentaria
            {
                DataCadastro = _dataCadastro,
                DiariaMotivoRejeicao = _diariaMotivoRejeicao,
                DiariaMotivoRejeicaoID = _diariaMotivoRejeicaoID,
                DiariaSolicitacaoDisponibilidadeOrcamentariaID = _diariaSolicitacaoDisponibilidadeOrcamentariaID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                Observacao = _observacao,
                PossuiDisponibilidade = _possuiDisponibilidade,
                SituacaoValorID = _situacaoValorID,
                Solicitacao = _solicitacao,
                SolicitacaoAnexo = _solicitacaoAnexo,
                DiariaSolicitacaoAnexoID = _diariaSolicitacaoAnexoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}