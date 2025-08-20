namespace Test.Logic.Builders.Processo.Atendimento
{

    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
 


    internal class AprovacaoAdReferendumBuilder
    {
        private int _aprovacaoAdReferendumID;
        private ESituacaoAprovacaoAdReferendum _situacaoValorID;
        private string _motivo;
        private int? _pessoaAreaIDNovoRelator;
        private PessoaArea _novoRelator;

        internal static AprovacaoAdReferendumBuilder CriarUmaNovaAprovacaoAdReferendum()
        {
            return new AprovacaoAdReferendumBuilder();
        }

        internal AprovacaoAdReferendumBuilder ComAprovacaoAdReferendumID(int aprovacaoAdReferendumID)
        {
            _aprovacaoAdReferendumID = aprovacaoAdReferendumID;
            return this;
        }

        internal AprovacaoAdReferendumBuilder ComSituacaoAprovacaoAdReferendum(ESituacaoAprovacaoAdReferendum situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }
        internal AprovacaoAdReferendumBuilder ComMotivo(string motivo)
        {
            _motivo = motivo;
            return this;
        }

        internal AprovacaoAdReferendumBuilder ComPessoaAreaIDNovoRelator(int pessoaAreaIDNovoRelator)
        {
            _pessoaAreaIDNovoRelator = pessoaAreaIDNovoRelator;
            return this;
        }

        internal AprovacaoAdReferendumBuilder ComNovoRelator(PessoaArea novoRelator)
        {
            _novoRelator = novoRelator;
            return this;
        }

        internal AprovacaoAdReferendum Criar()
        {
            return new AprovacaoAdReferendum
            {
                AprovacaoAdReferendumID = _aprovacaoAdReferendumID,
                Motivo = _motivo,
                NovoRelator = _novoRelator,
                PessoaAreaIDNovoRelator = _pessoaAreaIDNovoRelator,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}
