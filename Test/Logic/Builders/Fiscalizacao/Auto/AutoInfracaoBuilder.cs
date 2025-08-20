namespace Test.Logic.Builders.Fiscalizacao.Auto
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Postagem;
    using System;
    using System.Collections.Generic;

    internal class AutoInfracaoBuilder
    {
        private int _autoInfracaoID;
        private int _irregularidadeAtividadeID;
        private long _protocoloID;
        private int _fiscalPessoaID;
        private bool _ehDoSistema;
        private int? _pessoaAutuadoID;
        private string _nomeAutuado;
        private string _cpfCnpj;
        private string _email;
        private int _enderecoAutuadoFiscalizacaoID;
        private int? _enderecoObraServicoFiscalizacaoID;
        private string _enderecoPropriedadeRural;
        private Guid _numero;
        private bool _ehGrauMaximo;
        private ESituacaoAutoInfracao _situacaoValorID;
        private ESituacaoPostagem _situacaoPostagemValorID;
        private DateTime? _dataEnvio;
        private DateTime _dataCadastro;
        private int? _autoInfracaoPaiID;
        private int? _controlePostagemAutoInfracaoID;
        private int? _comunicadoFiscalizacaoID;
        private bool _emailEnviado;
        private int? _tituloID;
        private int _criterioCobrancaID;
        private DateTime? _dataLeituraECrea;
        private int? _usuarioLeituraECreaID;
        private string _justificativaArquivamento;
        private int? _motivoFiscalizacaoID;
        private DateTime _dataAutuacao;
        private EModalidadeCurso? _modalidadeValorID;
        private Anexo _anexo;
        private AutoInfracao _autoInfracaoPai;
        private IrregularidadeAtividadeResponsavelFichaVisita _irregularidadeAtividadeResponsavelFichaVisita;
        private Protocolo _protocolo;
        private PessoaFisica _fiscal;
        private Pessoa _pessoaAutuada;
        private EnderecoFiscalizacao _enderecoAutuado;
        private EnderecoFiscalizacao _enderecoObra;
        private ComunicadoFiscalizacao _comunicadoFiscalizacao;
        private Titulo _tituloFinanceiro;
        private CriterioCobranca _criterioCobranca;
        private Usuario _usuarioLeituraECrea;
        private MotivoFiscalizacao _motivoFiscalizacao;
        private ControlePostagem _ultimoControlePostagem;
        private readonly List<ControlePostagem> _controlesPostagem = new List<ControlePostagem>();
        private readonly List<HistoricoAutoInfracao> _historicos = new List<HistoricoAutoInfracao>();
        private readonly List<Area> _areasModalidade = new List<Area>();
        private readonly List<DefesaAutoInfracao> _defesas = new List<DefesaAutoInfracao>();
        private readonly List<AutoInfracao> _autoInfracaoFilhos = new List<AutoInfracao>();
        private readonly IList<AutoInfracaoInstrucao> instrucoes = new List<AutoInfracaoInstrucao>();
        private readonly IList<AutoInfracaoComplementacao> complementacoes = new List<AutoInfracaoComplementacao>();

        internal static AutoInfracaoBuilder CriarUmNovoAutoInfracao()
        {
            return new AutoInfracaoBuilder();
        }

        internal AutoInfracaoBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal AutoInfracaoBuilder AdicionarAreaModalidade(Area areaModalidade)
        {
            _areasModalidade.Add(areaModalidade);
            return this;
        }

        internal AutoInfracaoBuilder AdicionarAutoInfracaoFilho(AutoInfracao autoInfracaoFilho)
        {
            _autoInfracaoFilhos.Add(autoInfracaoFilho);
            return this;
        }

        internal AutoInfracaoBuilder ComAutoInfracaoID(int autoInfracaoID)
        {
            _autoInfracaoID = autoInfracaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComAutoInfracaoPai(AutoInfracao autoInfracaoPai)
        {
            _autoInfracaoPai = autoInfracaoPai;
            _autoInfracaoPaiID = autoInfracaoPai.AutoInfracaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComAutoInfracaoPaiID(int autoInfracaoPaiID)
        {
            _autoInfracaoPaiID = autoInfracaoPaiID;
            return this;
        }

        internal AutoInfracaoBuilder ComComunicadoFiscalizacao(ComunicadoFiscalizacao comunicadoFiscalizacao)
        {
            _comunicadoFiscalizacao = comunicadoFiscalizacao;
            _comunicadoFiscalizacaoID = comunicadoFiscalizacao.ComunicadoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComComunicadoFiscalizacaoID(int comunicadoFiscalizacaoID)
        {
            _comunicadoFiscalizacaoID = comunicadoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComControlePostagemAutoInfracaoID(int controlePostagemAutoInfracaoID)
        {
            _controlePostagemAutoInfracaoID = controlePostagemAutoInfracaoID;
            return this;
        }

        internal AutoInfracaoBuilder AdicionarControlePostagem(ControlePostagem controlePostagem)
        {
            _controlesPostagem.Add(controlePostagem);
            return this;
        }

        internal AutoInfracaoBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal AutoInfracaoBuilder ComCriterioCobranca(CriterioCobranca criterioCobranca)
        {
            _criterioCobranca = criterioCobranca;
            _criterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            return this;
        }

        internal AutoInfracaoBuilder ComCriterioCobrancaID(int criterioCobrancaID)
        {
            _criterioCobrancaID = criterioCobrancaID;
            return this;
        }

        internal AutoInfracaoBuilder ComDataEnvio(DateTime dataEnvio)
        {
            _dataEnvio = dataEnvio;
            return this;
        }

        internal AutoInfracaoBuilder ComDataLeituraECrea(DateTime dataLeituraECrea)
        {
            _dataLeituraECrea = dataLeituraECrea;
            return this;
        }

        internal AutoInfracaoBuilder AdicionarDefesa(DefesaAutoInfracao defesaAutoInfracao)
        {
            _defesas.Add(defesaAutoInfracao);
            return this;
        }

        internal AutoInfracaoBuilder EhDoSistema()
        {
            _ehDoSistema = true;
            return this;
        }

        internal AutoInfracaoBuilder ComGrauMaximo()
        {
            _ehGrauMaximo = true;
            return this;
        }

        internal AutoInfracaoBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal AutoInfracaoBuilder ComEmailEnviado()
        {
            _emailEnviado = true;
            return this;
        }

        internal AutoInfracaoBuilder ComEnderecoAutuado(EnderecoFiscalizacao enderecoAutuado)
        {
            _enderecoAutuado = enderecoAutuado;
            _enderecoAutuadoFiscalizacaoID = enderecoAutuado.EnderecoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComEnderecoAutuadoFiscalizacaoID(int enderecoAutuadoFiscalizacaoID)
        {
            _enderecoAutuadoFiscalizacaoID = enderecoAutuadoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComEnderecoObra(EnderecoFiscalizacao enderecoObra)
        {
            _enderecoObra = enderecoObra;
            _enderecoObraServicoFiscalizacaoID = enderecoObra.EnderecoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComEnderecoObraServicoFiscalizacaoID(int enderecoObraServicoFiscalizacaoID)
        {
            _enderecoObraServicoFiscalizacaoID = enderecoObraServicoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComEnderecoPropriedadeRural(string enderecoPropriedadeRural)
        {
            _enderecoPropriedadeRural = enderecoPropriedadeRural;
            return this;
        }

        internal AutoInfracaoBuilder ComFiscal(PessoaFisica fiscal)
        {
            _fiscal = fiscal;
            _fiscalPessoaID = fiscal.PessoaID;
            return this;
        }

        internal AutoInfracaoBuilder ComFiscalPessoaID(int fiscalPessoaID)
        {
            _fiscalPessoaID = fiscalPessoaID;
            return this;
        }

        internal AutoInfracaoBuilder AdicionarHistorico(HistoricoAutoInfracao historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal AutoInfracaoBuilder ComIrregularidadeAtividadeID(int irregularidadeAtividadeID)
        {
            _irregularidadeAtividadeID = irregularidadeAtividadeID;
            return this;
        }

        internal AutoInfracaoBuilder ComIrregularidadeAtividadeResponsavelFichaVisita(IrregularidadeAtividadeResponsavelFichaVisita irregularidadeAtividadeResponsavelFichaVisita)
        {
            _irregularidadeAtividadeResponsavelFichaVisita = irregularidadeAtividadeResponsavelFichaVisita;
            _irregularidadeAtividadeID = irregularidadeAtividadeResponsavelFichaVisita.IrregularidadeAtividadeID;
            return this;
        }

        internal AutoInfracaoBuilder ComJustificativaArquivamento(string justificativaArquivamento)
        {
            _justificativaArquivamento = justificativaArquivamento;
            return this;
        }

        internal AutoInfracaoBuilder ComMotivoFiscalizacao(MotivoFiscalizacao motivoFiscalizacao)
        {
            _motivoFiscalizacao = motivoFiscalizacao;
            _motivoFiscalizacaoID = motivoFiscalizacao.MotivoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComMotivoFiscalizacaoID(int motivoFiscalizacaoID)
        {
            _motivoFiscalizacaoID = motivoFiscalizacaoID;
            return this;
        }

        internal AutoInfracaoBuilder ComNomeAutuado(string nomeAutuado)
        {
            _nomeAutuado = nomeAutuado;
            return this;
        }

        internal AutoInfracaoBuilder ComNumero(Guid numero)
        {
            _numero = numero;
            return this;
        }

        internal AutoInfracaoBuilder ComPessoaAutuada(Pessoa pessoaAutuada)
        {
            _pessoaAutuada = pessoaAutuada;
            _pessoaAutuadoID = pessoaAutuada.PessoaID;
            return this;
        }

        internal AutoInfracaoBuilder ComPessoaAutuadoID(int pessoaAutuadoID)
        {
            _pessoaAutuadoID = pessoaAutuadoID;
            return this;
        }

        internal AutoInfracaoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal AutoInfracaoBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal AutoInfracaoBuilder ComSituacaoPostagemValorID(ESituacaoPostagem situacaoPostagemValorID)
        {
            _situacaoPostagemValorID = situacaoPostagemValorID;
            return this;
        }

        internal AutoInfracaoBuilder ComSituacaoValorID(ESituacaoAutoInfracao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal AutoInfracaoBuilder ComTituloFinanceiro(Titulo tituloFinanceiro)
        {
            _tituloFinanceiro = tituloFinanceiro;
            _tituloID = tituloFinanceiro.TituloID;
            return this;
        }

        internal AutoInfracaoBuilder ComTituloID(int tituloID)
        {
            _tituloID = tituloID;
            return this;
        }

        internal AutoInfracaoBuilder ComUltimoControlePostagem(ControlePostagem ultimoControlePostagem)
        {
            _ultimoControlePostagem = ultimoControlePostagem;
            _controlePostagemAutoInfracaoID = ultimoControlePostagem.ControlePostagemID;
            return this;
        }

        internal AutoInfracaoBuilder ComUsuarioLeituraECrea(Usuario usuarioLeituraECrea)
        {
            _usuarioLeituraECrea = usuarioLeituraECrea;
            _usuarioLeituraECreaID = usuarioLeituraECrea.UsuarioID;
            return this;
        }

        internal AutoInfracaoBuilder ComUsuarioLeituraECreaID(int usuarioLeituraECreaID)
        {
            _usuarioLeituraECreaID = usuarioLeituraECreaID;
            return this;
        }

        internal AutoInfracaoBuilder ComDataAutuacao(DateTime dataAutuacao)
        {
            _dataAutuacao = dataAutuacao;
            return this;
        }

        internal AutoInfracaoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal AutoInfracaoBuilder ComModalidade(EModalidadeCurso modalidadeValorID)
        {
            _modalidadeValorID = modalidadeValorID;
            return this;
        }

        internal AutoInfracaoBuilder ComInstrucao(AutoInfracaoInstrucao instrucao)
        {
            instrucoes.Add(instrucao);
            return this;
        }

        internal AutoInfracaoBuilder ComComplementacao(AutoInfracaoComplementacao complementacao)
        {
            complementacoes.Add(complementacao);
            return this;
        }

        internal AutoInfracao Criar()
        {
            return new AutoInfracao
            {
                Anexo = _anexo,
                AreasModalidade = _areasModalidade,
                AutoInfracaoFilhos = _autoInfracaoFilhos,
                AutoInfracaoID = _autoInfracaoID,
                AutoInfracaoPai = _autoInfracaoPai,
                AutoInfracaoPaiID = _autoInfracaoPaiID,
                ComunicadoFiscalizacao = _comunicadoFiscalizacao,
                ComunicadoFiscalizacaoID = _comunicadoFiscalizacaoID,
                ControlePostagemAutoInfracaoID = _controlePostagemAutoInfracaoID,
                ControlesPostagem = _controlesPostagem,
                CpfCnpj = _cpfCnpj,
                CriterioCobranca = _criterioCobranca,
                CriterioCobrancaID = _criterioCobrancaID,
                DataEnvio = _dataEnvio,
                DataLeituraECrea = _dataLeituraECrea,
                Defesas = _defesas,
                EhDoSistema = _ehDoSistema,
                EhGrauMaximo = _ehGrauMaximo,
                Email = _email,
                EmailEnviado = _emailEnviado,
                EnderecoAutuado = _enderecoAutuado,
                EnderecoAutuadoFiscalizacaoID = _enderecoAutuadoFiscalizacaoID,
                EnderecoObra = _enderecoObra,
                EnderecoObraServicoFiscalizacaoID = _enderecoObraServicoFiscalizacaoID,
                EnderecoPropriedadeRural = _enderecoPropriedadeRural,
                Fiscal = _fiscal,
                FiscalPessoaID = _fiscalPessoaID,
                Historicos = _historicos,
                IrregularidadeAtividadeID = _irregularidadeAtividadeID,
                IrregularidadeAtividadeResponsavelFichaVisita = _irregularidadeAtividadeResponsavelFichaVisita,
                JustificativaArquivamento = _justificativaArquivamento,
                MotivoFiscalizacao = _motivoFiscalizacao,
                MotivoFiscalizacaoID = _motivoFiscalizacaoID,
                NomeAutuado = _nomeAutuado,
                Numero = _numero,
                PessoaAutuada = _pessoaAutuada,
                PessoaAutuadoID = _pessoaAutuadoID,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                SituacaoPostagemValorID = _situacaoPostagemValorID,
                SituacaoValorID = _situacaoValorID,
                TituloFinanceiro = _tituloFinanceiro,
                TituloID = _tituloID,
                UltimoControlePostagem = _ultimoControlePostagem,
                UsuarioLeituraECrea = _usuarioLeituraECrea,
                UsuarioLeituraECreaID = _usuarioLeituraECreaID,
                DataCadastro = _dataCadastro,
                DataAtualizacao = _dataAutuacao,
                ModalidadeValorID = _modalidadeValorID,
                Instrucoes = instrucoes,
                Complementacoes = complementacoes
            };
        }
    }
}