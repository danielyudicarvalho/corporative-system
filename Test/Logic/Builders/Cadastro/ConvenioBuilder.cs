namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Collections.Generic;

    internal class ConvenioBuilder
    {
        private int _convenioID;
        private int _pessoaID;
        private string _numero;
        private ETipoAcaoInstitucional _tipoAcaoInstitucionalValorID;
        private int? _empresaContratadaID;
        private decimal? _valorReferenciaContrato;
        private DateTime _dataInicio;
        private DateTime? _dataFinal;
        private string _observacao;
        private ESituacao _situacaoValorID;
        private int _usuarioCadastroID;
        private int? _usuarioAtualizacaoID;
        private DateTime _dataCadastro;
        private DateTime? _dataAtualizacao;
        private Anexo _anexo;
        private EmpresaSistema _empresaContratada;
        private Pessoa _pessoa;
        private readonly List<ObraServicoArt> _obrasServicos = new List<ObraServicoArt>();
        private readonly List<ObraServicoArtMultiplaMensal> _multiplasMensais = new List<ObraServicoArtMultiplaMensal>();

        internal static ConvenioBuilder CriarUmNovoConvenio()
        {
            return new ConvenioBuilder();
        }

        internal ConvenioBuilder ComConvenioID(int convenioID)
        {
            _convenioID = convenioID;
            return this;
        }

        internal ConvenioBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ConvenioBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            _pessoaID = pessoa.PessoaID;
            return this;
        }

        internal ConvenioBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal ConvenioBuilder ComTipoAcaoInstitucional(ETipoAcaoInstitucional tipoAcaoInstitucionalValorID)
        {
            _tipoAcaoInstitucionalValorID = tipoAcaoInstitucionalValorID;
            return this;
        }

        internal ConvenioBuilder ComEmpresaContratadaID(int empresaContratadaID)
        {
            _empresaContratadaID = empresaContratadaID;
            return this;
        }

        internal ConvenioBuilder ComEmpresaContratada(EmpresaSistema empresaContratada)
        {
            _empresaContratada = empresaContratada;
            _empresaContratadaID = empresaContratada.PessoaID;
            return this;
        }

        internal ConvenioBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal ConvenioBuilder ComValorReferenciaContrato(decimal valorReferenciaContrato)
        {
            _valorReferenciaContrato = valorReferenciaContrato;
            return this;
        }

        internal ConvenioBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal ConvenioBuilder ComDataFinal(DateTime dataFinal)
        {
            _dataFinal = dataFinal;
            return this;
        }

        internal ConvenioBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal ConvenioBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ConvenioBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ConvenioBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ConvenioBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ConvenioBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ConvenioBuilder AdicionarArtObraServico(ObraServicoArt artObraServico)
        {
            _obrasServicos.Add(artObraServico);
            return this;
        }

        internal ConvenioBuilder AdicionarArtObraServico(ObraServicoArtMultiplaMensal artMultiplaMensal)
        {
            _multiplasMensais.Add(artMultiplaMensal);
            return this;
        }

        internal Convenio Criar()
        {
            return new Convenio
            {
                Anexo = _anexo,
                ArtsMultiplaMensais = _multiplasMensais,
                ArtsObraServico = _obrasServicos,
                ConvenioID = _convenioID,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                DataFinal = _dataFinal,
                DataInicio = _dataInicio,
                EmpresaContratada = _empresaContratada,
                EmpresaContratadaID = _empresaContratadaID,
                Numero = _numero,
                Observacao = _observacao,
                Pessoa = _pessoa,
                PessoaID = _pessoaID,
                SituacaoValorID = _situacaoValorID,
                TipoAcaoInstitucionalValorID = _tipoAcaoInstitucionalValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID,
                ValorReferenciaContrato = _valorReferenciaContrato
            };
        }
    }
}