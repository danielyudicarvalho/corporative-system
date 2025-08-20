namespace Test.Logic.Builders.GestaoPessoal.Colaborador
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using System;

    internal class ColaboradorAfastamentoBuilder
    {


        private int colaboradorAfastamentoID;
        private int colaboradorID;
        private int tipoAfastamentoColaboradorID;
        private ESituacaoAfastamentoColaborador situacaoValorID;
        private DateTime dataInicio;
        private DateTime? dataPrevisaoTermino;
        private DateTime? dataTermino;
        private int usuarioCadastroID;
        private DateTime dataCadastro;
        private DateTime? dataAtualizacao;
        private int? usuarioAtualizacaoID;
        private TipoAfastamentoColaborador tipoAfastamento;

        internal static ColaboradorAfastamentoBuilder CriarUmNovoAfastamento() 
        {
            return new ColaboradorAfastamentoBuilder();
        }

        internal ColaboradorAfastamentoBuilder ComColaboradorAfastamentoID(int colaboradorAfastamentoID)
        {
            this.colaboradorAfastamentoID = colaboradorAfastamentoID;
            return this;
        }

        internal ColaboradorAfastamentoBuilder ComColaboradorID(int colaboradorID)
        {
            this.colaboradorID = colaboradorID;
            return this;
        }

        internal ColaboradorAfastamentoBuilder ComSituacaoValorID(ESituacaoAfastamentoColaborador situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        internal ColaboradorAfastamentoBuilder ComDataInicio(DateTime dataInicio)
        {
            this.dataInicio = dataInicio;
            return this;
        }

        internal ColaboradorAfastamentoBuilder ComDataPrevisaoTermino(DateTime dataPrevisaoTermino)
        {
            this.dataPrevisaoTermino = dataPrevisaoTermino;
            return this;
        }


        internal ColaboradorAfastamentoBuilder ComDataTermino(DateTime dataTermino)
        {
            this.dataTermino = dataTermino;
            return this;
        }

        internal ColaboradorAfastamentoBuilder ComTipoAfastamentoColaboradorID(int tipoAfastamentoColaboradorID)
        {

            this.tipoAfastamentoColaboradorID = tipoAfastamentoColaboradorID;
            return this;
        }


        internal ColaboradorAfastamentoBuilder ComTipoAfastamento(TipoAfastamentoColaborador tipoAfastamento)
        {
            this.tipoAfastamento = tipoAfastamento;
            tipoAfastamentoColaboradorID = tipoAfastamento.TipoAfastamentoColaboradorID;
            return this;
        }



        internal ColaboradorAfastamento Criar()
        {
            return new ColaboradorAfastamento
            {
                ColaboradorAfastamentoID = colaboradorAfastamentoID,
                ColaboradorID = colaboradorID,
                TipoAfastamentoColaboradorID = tipoAfastamentoColaboradorID,
                TipoAfastamento = tipoAfastamento,
                DataInicio = dataInicio,
                DataAtualizacao = dataAtualizacao,
                DataPrevisaoTermino = dataPrevisaoTermino,
                DataTermino = dataTermino,
                DataCadastro = dataCadastro,
                SituacaoValorID = situacaoValorID,
                UsuarioCadastroID = usuarioCadastroID,
                UsuarioAtualizacaoID = usuarioAtualizacaoID
            };



        }
    }
}
