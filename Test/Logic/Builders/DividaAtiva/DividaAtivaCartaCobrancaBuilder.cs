namespace Test.Logic.Builders.DividaAtiva
{
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using System;
    using System.Collections.Generic;

    internal class DividaAtivaCartaCobrancaBuilder
    {
        private int _dividaAtivaCartaCobrancaID;
        private int? _processoAdmDocumentoID;
        private string _numeroAR;
        private DateTime? _dataRecebimentoAR;
        private DateTime? _dataPostagemAR;
        private int? _processoAdmPostagemID;
        private DateTime? _dataVencimento;
        private DateTime _dataEmissao;
        private DateTime? _dataConsultaExterna;
        private int? _enderecoCorrespondenciaID;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private ProcessoAdmPostagem _processoAdmPostagem;
        private Endereco _enderecoCorrespondencia;
        private readonly List<DividaAtivaCobranca> _cobrancas = new List<DividaAtivaCobranca>();

        internal static DividaAtivaCartaCobrancaBuilder CriarUmaNovaDividaAtivaCartaCobranca()
        {
            return new DividaAtivaCartaCobrancaBuilder();
        }

        internal DividaAtivaCartaCobrancaBuilder ComDividaAtivaCartaCobrancaID(int dividaAtivaCartaCobrancaID)
        {
            _dividaAtivaCartaCobrancaID = dividaAtivaCartaCobrancaID;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComEnderecoCorrespondenciaID(int enderecoCorrespondenciaID)
        {
            _enderecoCorrespondenciaID = enderecoCorrespondenciaID;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComEnderecoCorrespondencia(Endereco enderecoCorrespondencia)
        {
            _enderecoCorrespondencia = enderecoCorrespondencia;
            _enderecoCorrespondenciaID = enderecoCorrespondencia.EnderecoID;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComNumeroAR(string numeroAR)
        {
            _numeroAR = numeroAR;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComDataRecebimentoAR(DateTime dataRecebimentoAR)
        {
            _dataRecebimentoAR = dataRecebimentoAR;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComDataPostagemAR(DateTime dataPostagemAR)
        {
            _dataPostagemAR = dataPostagemAR;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComProcessoAdmPostagemID(int processoAdmPostagemID)
        {
            _processoAdmPostagemID = processoAdmPostagemID;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComProcessoAdmPostagem(ProcessoAdmPostagem processoAdmPostagem)
        {
            _processoAdmPostagem = processoAdmPostagem;
            _processoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComDataVencimento(DateTime dataVencimento)
        {
            _dataVencimento = dataVencimento;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComDataEmissao(DateTime dataEmissao)
        {
            _dataEmissao = dataEmissao;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder ComDataConsultaExterna(DateTime dataConsultaExterna)
        {
            _dataConsultaExterna = dataConsultaExterna;
            return this;
        }

        internal DividaAtivaCartaCobrancaBuilder AdicionarCobranca(DividaAtivaCobranca dividaAtivaCobranca)
        {
            _cobrancas.Add(dividaAtivaCobranca);
            return this;
        }

        internal DividaAtivaCartaCobranca Criar()
        {
            return new DividaAtivaCartaCobranca
            {
                Cobrancas = _cobrancas,
                DataConsultaExterna = _dataConsultaExterna,
                DataRecebimentoAR = _dataRecebimentoAR,
                DataVencimento = _dataVencimento,
                DataEmissao = _dataEmissao,
                DividaAtivaCartaCobrancaID = _dividaAtivaCartaCobrancaID,
                NumeroAR = _numeroAR,
                ProcessoAdmDocumento = _processoAdmDocumento,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                DataPostagemAR = _dataPostagemAR,
                ProcessoAdmPostagemID = _processoAdmPostagemID,
                ProcessoAdmPostagem = _processoAdmPostagem,
                EnderecoCorrespondenciaID = _enderecoCorrespondenciaID,
                EnderecoCorrespondencia = _enderecoCorrespondencia
            };
        }
    }
}