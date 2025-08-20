namespace Test.Logic.Builders.Cadastro.PessoaJuridica.EmpresaSistema
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;

    internal class QuadroTecnicoBuilder
    {
        private int _quadroTecnicoID;
        private int _profissionalPessoaID;
        private int _empresaPessoaID;
        private ESituacao _situacaoValorID;
        private DateTime _dataInicio;
        private DateTime? _dataFinal;
        private DateTime _dataCadastro;
        private string _numeroART;
        private int? _artID;
        private int _usuarioCadastroID;
        private Art _art;
        private ProfissionalSistema _profissionalSistema;
        private EmpresaSistema _empresaSistema;

        //private DateTime? DataAtualizacao;
        //private int UsuarioCadastroID ;
        //private int? UsuarioAtualizacaoID ;
        //private int? empresaSistemaMovimentoID;
        //private int? responsavelTecnicoProcessoPessoaJuridicaID;
        //private int? processoID;

        internal static QuadroTecnicoBuilder CriarUmNovoQuadroTecnico()
        {
            return new QuadroTecnicoBuilder();
        }

        internal QuadroTecnicoBuilder ComQuadroTecnicoID(int quadroTecnicoID)
        {
            _quadroTecnicoID = quadroTecnicoID;
            return this;
        }

        internal QuadroTecnicoBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            _profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        internal QuadroTecnicoBuilder ComEmpresaPessoaID(int empresaPessoaID)
        {
            _empresaPessoaID = empresaPessoaID;
            return this;
        }

        internal QuadroTecnicoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal QuadroTecnicoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal QuadroTecnicoBuilder ComDataFinal(DateTime dataFinal)
        {
            _dataFinal = dataFinal;
            return this;
        }

        internal QuadroTecnicoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal QuadroTecnicoBuilder ComNumeroART(string numeroART)
        {
            _numeroART = numeroART;
            return this;
        }

        internal QuadroTecnicoBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal QuadroTecnicoBuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            _numeroART = art.Numero;
            return this;
        }

        internal QuadroTecnicoBuilder ComProfissionalSistema(ProfissionalSistema profissionalSistema)
        {
            _profissionalSistema = profissionalSistema;
            _profissionalPessoaID = profissionalSistema.PessoaID;
            return this;
        }

        internal QuadroTecnicoBuilder ComEmpresaSistema(EmpresaSistema empresaSistema)
        {
            _empresaSistema = empresaSistema;
            _empresaPessoaID = empresaSistema.PessoaID;
            return this;
        }

        internal QuadroTecnicoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal QuadroTecnico Criar()
        {
            return new QuadroTecnico
            {
                QuadroTecnicoID = _quadroTecnicoID,
                ProfissionalPessoaID = _profissionalPessoaID,
                EmpresaPessoaID = _empresaPessoaID,
                SituacaoValorID = _situacaoValorID,
                DataInicio = _dataInicio,
                DataFinal = _dataFinal,
                DataCadastro = _dataCadastro,
                NumeroART = _numeroART,
                ArtID = _artID,
                Art = _art,
                ProfissionalSistema = _profissionalSistema,
                EmpresaSistema = _empresaSistema,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}