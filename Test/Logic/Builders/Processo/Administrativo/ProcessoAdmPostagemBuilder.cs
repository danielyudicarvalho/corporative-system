using Domain.Logic.Entities.Postagem;

namespace Test.Logic.Builders.Processo.Administrativo
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAdmPostagemBuilder
    {
        private int _processoAdmPostagemID;
        private int _processoAdministrativoID;
        private int _areaCadastroID;
        private int? _ultimoControlePostagemID;
        private int _pessoaID;
        private DateTime _dataLimite;
        private ETipoPublicacaoDiarioOficial? _tipoPublicacaoDiarioOficialValorID;
        private int? _processoAdmDocumentoDiarioOficialID;
        private DateTime? _dataPublicacao;
        private int? _edicao;
        private int? _secao;
        private int? _pagina;
        private string _link;
        private int? _processoAdmDocumentoID;
        private ESituacaoProcessoAdmPostagem _situacaoValorID;
        private ESituacaoPostagem _situacaoPostagemValorID;
        private ProcessoAdministrativo _processoAdministrativo;
        private ControlePostagem _ultimoControlePostagem;
        private Pessoa _pessoa;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private ProcessoAdmDocumento _processoAdmDocumentoDiarioOficial;
        private Area _areaCadastro;
        private readonly List<ControlePostagem> _controleDePostagens = new List<ControlePostagem>();
        private readonly List<ProcessoAIJulgamento> _processoAIJulgamentos = new List<ProcessoAIJulgamento>();

        internal static ProcessoAdmPostagemBuilder CriarUmNovoProcessoAdmPostagem()
        {
            return new ProcessoAdmPostagemBuilder();
        }

        internal ProcessoAdmPostagemBuilder ComProcessoAdmPostagemID(int processoAdmPostagemID)
        {
            _processoAdmPostagemID = processoAdmPostagemID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComAreaCadastroID(int areaCadastroID)
        {
            _areaCadastroID = areaCadastroID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComAreaCadastro(Area areaCadastro)
        {
            _areaCadastro = areaCadastro;
            _areaCadastroID = areaCadastro.AreaID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComUltimoControlePostagemID(int ultimoControlePostagemID)
        {
            _ultimoControlePostagemID = ultimoControlePostagemID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComUltimoControlePostagem(ControlePostagem ultimoControlePostagem)
        {
            _ultimoControlePostagem = ultimoControlePostagem;
            _ultimoControlePostagemID = ultimoControlePostagem.ControlePostagemID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComPessoaID(int pessoaID)
        {
            _pessoaID = pessoaID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComPessoa(Pessoa pessoa)
        {
            _pessoa = pessoa;
            return this;
        }

        internal ProcessoAdmPostagemBuilder AdicionarProcessoAIJulgamento(ProcessoAIJulgamento processoAIJulgamento)
        {
            _processoAIJulgamentos.Add(processoAIJulgamento);
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComDataLimite(DateTime dataLimite)
        {
            _dataLimite = dataLimite;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial tipoPublicacaoDiarioOficialValorID)
        {
            _tipoPublicacaoDiarioOficialValorID = tipoPublicacaoDiarioOficialValorID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComDataPublicacao(DateTime dataPublicacao)
        {
            _dataPublicacao = dataPublicacao;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComEdicao(int edicao)
        {
            _edicao = edicao;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComSecao(int secao)
        {
            _secao = secao;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComPagina(int pagina)
        {
            _pagina = pagina;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComLink(string link)
        {
            _link = link;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComSituacao(ESituacaoProcessoAdmPostagem situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComSituacaoPostagem(ESituacaoPostagem situacaoPostagemValorID)
        {
            _situacaoPostagemValorID = situacaoPostagemValorID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder AdicionarControlePostagem(ControlePostagem controlePostagem)
        {
            _controleDePostagens.Add(controlePostagem);
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComProcessoAdmDocumentoDiarioOficialID(int processoAdmDocumentoDiarioOficialID)
        {
            _processoAdmDocumentoDiarioOficialID = processoAdmDocumentoDiarioOficialID;
            return this;
        }

        internal ProcessoAdmPostagemBuilder ComProcessoAdmDocumentoDiarioOficial(ProcessoAdmDocumento processoAdmDocumentoDiarioOficial)
        {
            _processoAdmDocumentoDiarioOficial = processoAdmDocumentoDiarioOficial;
            _processoAdmDocumentoDiarioOficialID = processoAdmDocumentoDiarioOficial.ProcessoAdmDocumentoID;
            return this;
        }

        internal ProcessoAdmPostagem Criar()
        {
            return new ProcessoAdmPostagem
            {
                ControleDePostagens = _controleDePostagens,
                AreaCadastroID = _areaCadastroID,
                AreaCadastro = _areaCadastro,
                DataPublicacao = _dataPublicacao,
                DataLimite = _dataLimite,
                Edicao = _edicao,
                Link = _link,
                Pagina = _pagina,
                Pessoa = _pessoa,
                PessoaID = _pessoaID,
                ProcessoAdmDocumento = _processoAdmDocumento,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                ProcessoAdmPostagemID = _processoAdmPostagemID,
                ProcessoAdministrativo = _processoAdministrativo,
                ProcessoAdministrativoID = _processoAdministrativoID,
                Secao = _secao,
                SituacaoPostagemValorID = _situacaoPostagemValorID,
                SituacaoValorID = _situacaoValorID,
                TipoPublicacaoDiarioOficialValorID = _tipoPublicacaoDiarioOficialValorID,
                UltimoControlePostagem = _ultimoControlePostagem,
                UltimoControlePostagemID = _ultimoControlePostagemID,
                ProcessoAIJulgamentos = _processoAIJulgamentos,
                ProcessoAdmDocumentoDiarioOficial = _processoAdmDocumentoDiarioOficial,
                ProcessoAdmDocumentoDiarioOficialID = _processoAdmDocumentoDiarioOficialID
            };
        }
    }
}