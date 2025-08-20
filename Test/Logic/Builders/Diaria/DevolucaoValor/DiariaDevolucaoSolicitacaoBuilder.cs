namespace Test.Logic.Builders.Diaria.DevolucaoValor
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Diaria;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Entities.Diaria.SolicitacaoDevolucao;
    using System;
    using System.Collections.Generic;

    internal class DiariaDevolucaoValorBuilder
    {
        private int _diariaDevolucaoValorID;
        private int _diariaSolicitacaoID;
        private decimal _valor;
        private int _diariaMotivoDevolucaoID;
        private string _justificativa;
        private DateTime _prazoDevolucao;
        private ESituacaoDiariaDevolucaoValor _situacaoValorID;
        private DateTime _dataCadastro;
        private int _usuarioCadastroID;
        private DiariaSolicitacao _solicitacao;
        private DiariaMotivo _motivoDevolucao;
        private DiariaDevolucaoValorItem itemValido;

        private readonly List<DiariaDevolucaoValorItem> _itens = new List<DiariaDevolucaoValorItem>();

        internal static DiariaDevolucaoValorBuilder CriarUmaNovaDiariaDevolucaoSolicitacao()
        {
            return new DiariaDevolucaoValorBuilder();
        }

        internal DiariaDevolucaoValorBuilder ComDiariaDevolucaoSolicitacaoID(int diariaDevolucaoSolicitacaoID)
        {
            _diariaDevolucaoValorID = diariaDevolucaoSolicitacaoID;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComDiariaSolicitacaoID(int diariaSolicitacaoID)
        {
            _diariaSolicitacaoID = diariaSolicitacaoID;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComSolicitacao(DiariaSolicitacao solicitacao)
        {
            _solicitacao = solicitacao;
            _diariaSolicitacaoID = solicitacao.DiariaSolicitacaoID;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComValor(decimal valor)
        {
            _valor = valor;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComDiariaMotivoDevolucaoID(int diariaMotivoDevolucaoID)
        {
            _diariaMotivoDevolucaoID = diariaMotivoDevolucaoID;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComMotivoDevolucao(DiariaMotivo motivoDevolucao)
        {
            _motivoDevolucao = motivoDevolucao;
            _diariaMotivoDevolucaoID = motivoDevolucao.DiariaMotivoID;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComPrazoDevolucao(DateTime prazoDevolucao)
        {
            _prazoDevolucao = prazoDevolucao;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComSituacao(ESituacaoDiariaDevolucaoValor situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DiariaDevolucaoValorBuilder ComItemValido(DiariaDevolucaoValorItem item)
        {
            itemValido = item;
            AdicionarItem(item);
            return this;
        }

        internal DiariaDevolucaoValorBuilder AdicionarItem(DiariaDevolucaoValorItem item)
        {
            _itens.Add(item);
            return this;
        }

        internal DiariaDevolucaoValor Criar()
        {
            return new DiariaDevolucaoValor
            {
                DiariaDevolucaoValorID = _diariaDevolucaoValorID,
                DiariaMotivoDevolucaoID = _diariaMotivoDevolucaoID,
                DiariaSolicitacaoID = _diariaSolicitacaoID,
                Itens = _itens,
                Justificativa = _justificativa,
                MotivoDevolucao = _motivoDevolucao,
                PrazoDevolucao = _prazoDevolucao,
                SituacaoValorID = _situacaoValorID,
                Solicitacao = _solicitacao,
                Valor = _valor,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                DevolucaoItemValida = itemValido
            };
        }
    }
}