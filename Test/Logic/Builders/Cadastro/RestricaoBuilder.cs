namespace Test.Logic.Builders.Cadastro
{
    using System.Collections.Generic;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;
    internal class RestricaoBuilder
    {
        private int _restricaoID;
        private int? _pessoaID;
        private string _numeroDocumento;
        private DateTime _dataInicio;
        private DateTime? _dataFinal;
        private string _observacao;
        private int? _tituloProfissionalID;
        private ESituacaoRestricao _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private Pessoa _pessoa;
        private TituloProfissional _tituloProfissional;
        private Anexo _anexo;
        private readonly IList<Valor> tipos = new List<Valor>();

        internal static RestricaoBuilder CriarUmaNovaRestricao()
        {
            return new RestricaoBuilder();
        }

        internal RestricaoBuilder ComRestricaoID(int restricaoID)
        {
            _restricaoID = restricaoID;
            return this;
        }

        internal RestricaoBuilder ComTipoRestricao(ETipoRestricao tipoRestricaoValorID)
        {
            tipos.Add(new Valor{ValorID = tipoRestricaoValorID.ToInt16(),Descricao = tipoRestricaoValorID.Descricao()});
            return this;
        }

        internal RestricaoBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal RestricaoBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            return this;
        }

        internal RestricaoBuilder ComNumeroDocumento(string numeroDocumento)
        {
            _numeroDocumento = numeroDocumento;
            return this;
        }

        internal RestricaoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal RestricaoBuilder ComDataFinal(DateTime dataFinal)
        {
            _dataFinal = dataFinal;
            return this;
        }

        internal RestricaoBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal RestricaoBuilder ComTituloProfissionalID(int tituloProfissionalID)
        {
            _tituloProfissionalID = tituloProfissionalID;
            return this;
        }

        internal RestricaoBuilder ComTituloProfissional(TituloProfissional tituloProfissional)
        {
            _tituloProfissional = tituloProfissional;
            return this;
        }

        internal RestricaoBuilder ComSituacao(ESituacaoRestricao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal RestricaoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal RestricaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal RestricaoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal RestricaoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal RestricaoBuilder ComValor(Valor valor)
        {

            tipos.Add(valor);
            return this;
        }

        internal RestricaoBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal Restricao Criar()
        {
            return new Restricao
            {
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                DataFinal = _dataFinal,
                DataInicio = _dataInicio,
                NumeroDocumento = _numeroDocumento,
                Observacao = _observacao,
                Pessoa = _pessoa,
                PessoaID = _pessoaID,
                RestricaoID = _restricaoID,
                SituacaoValorID = _situacaoValorID,
                Tipos =  tipos,
                TituloProfissional = _tituloProfissional,
                TituloProfissionalID = _tituloProfissionalID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID,
                Anexo = _anexo
            };
        }
    }
}