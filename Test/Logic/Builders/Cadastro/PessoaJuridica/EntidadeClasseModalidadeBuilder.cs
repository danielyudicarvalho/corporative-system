namespace Test.Logic.Builders.Cadastro.PessoaJuridica
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;

    internal class EntidadeClasseModalidadeBuilder
    {
        private int _entidadeClasseModalidadeID;
        private int _pessoaJuridicaID;
        private EModalidadeCurso _modalidadeCursoValorID;
        private ESituacao _situacaoValorID;
        private PessoaJuridica _entidadeClasse;

        internal static EntidadeClasseModalidadeBuilder CriarUmaNovaEntidadeClasseModalidade()
        {
            return new EntidadeClasseModalidadeBuilder();
        }

        internal EntidadeClasseModalidadeBuilder ComEntidadeClasseModalidadeID(int entidadeClasseModalidadeID)
        {
            _entidadeClasseModalidadeID = entidadeClasseModalidadeID;
            return this;
        }

        internal EntidadeClasseModalidadeBuilder ComPessoaJuridicaID(int pessoaJuridicaID)
        {
            _pessoaJuridicaID = pessoaJuridicaID;
            return this;
        }

        internal EntidadeClasseModalidadeBuilder ComEntidadeClasse(PessoaJuridica entidadeClasse)
        {
            _entidadeClasse = entidadeClasse;
            _pessoaJuridicaID = entidadeClasse.PessoaID;
            return this;
        }

        internal EntidadeClasseModalidadeBuilder ComModalidade(EModalidadeCurso modalidadeCursoValorID)
        {
            _modalidadeCursoValorID = modalidadeCursoValorID;
            return this;
        }

        internal EntidadeClasseModalidadeBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal EntidadeClasseModalidade Criar()
        {
            return new EntidadeClasseModalidade
            {
                EntidadeClasse = _entidadeClasse,
                EntidadeClasseModalidadeID = _entidadeClasseModalidadeID,
                ModalidadeCursoValorID = _modalidadeCursoValorID,
                PessoaJuridicaID = _pessoaJuridicaID,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}