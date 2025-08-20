namespace Test.Logic.Builders.SistemaLegado.Art
{
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    using System;
    using System.Collections.Generic;

    internal class ArtSistemaLegadoBuilder
    {
        private long _artID;
        private string _numeroArt;
        private DateTime _dataART;
        private byte _situacaoAtual;
        private string _contratante;
        private string _cpfCnpjContratante;
        private string _nomeProprietario;
        private string _cpfCnpjProprietario;
        private ETipoArtGalera _tipoArt;
        private EModeloARTGalera _modeloArt;
        private int _profissionalID;
        private string _sistema;
        private DateTime _dataSituacao;
        private DateTime _dataBaixa;
        private DateTime _dataCadastro;
        private decimal _valorPago;
        private string _logradouroObra;
        private string _bairroObra;
        private string _cepObra;
        private string _numeroArtVinculada;
        private string _observacao;
        private int _empresaID;
        private string _numeroRegistroEmpresaSistema;
        private string _numeroRegistroVistoProfissionalSistema;
        private ETipoRegistroArtSistemaLegado _tipoRegistro;
        private ETipoParticipacaoArtSistemaLegado _tipoParticipacao;
        private ETipoVinculoArtSistemaLegado _tipoVinculo;
        private decimal _valorContrato;
        private string _telefoneObra;
        private long _cidadeEnderecoObra;
        private string _telefoneProprietario;
        private string _telefoneContratante;
        private string _cepContratante;
        private long _cidadeContratante;
        private string _bairroContratante;
        private string _enderecoContratante;
        private string _emailProfissionalSistema;
        private string _telefoneProfissionalSistema;
        private DateTime _dataPagamento;
        private long _tituloProfissionalSistema;
        private ESetorArtSistemaLegado _setor;
        private EAutarquiaArtSistemaLegado _autarquia;
        private int _entidade;
        private EAtribuicaoArtSistemaLegado _atribuicao;
        private decimal _areaTotal;
        private string _motivoSituacaoAtual;
        private string _objetoContrato;
        private string _honorario;
        private string _codigoVerificacao;
        private int? _usuarioCadastroeCrea;
        private string _nomeUsuarioCadastroeCrea;
        private int? _usuarioAtualizacaoeCrea;
        private string _nomeUsuarioAtualizacaoeCrea;
        private DateTime? _dataAtualizacaoeCrea;
        private ArtWebGaleraPoco _artWeb;
        private ProfissionalSistemaLegado _profissional;
        private EmpresaSistemaLegado _empresaContratada;
        private TituloProfissionalSistemaLegado _titulo;
        private ArtCidadeSistemaLegado _municipioContratante;
        private ArtCidadeSistemaLegado _municipioEnderecoObra;
        private ArtEntidadeSistemaLegado _entidadeClasse;
        private readonly List<ArtAtividadeSistemaLegado> _atividades = new List<ArtAtividadeSistemaLegado>();

        internal static ArtSistemaLegadoBuilder CriarUmaNovaArt()
        {
            return new ArtSistemaLegadoBuilder();
        }

        internal ArtSistemaLegadoBuilder ComArtID(long artID)
        {
            _artID = artID;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComNumeroArt(string numeroArt)
        {
            _numeroArt = numeroArt;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComDataART(DateTime dataART)
        {
            _dataART = dataART;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComSituacaoAtual(ESituacaoArtGalera situacaoAtual)
        {
            _situacaoAtual = (byte)situacaoAtual;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComContratante(string contratante)
        {
            _contratante = contratante;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComCpfCnpjContratante(string cpfCnpjContratante)
        {
            _cpfCnpjContratante = cpfCnpjContratante;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComNomeProprietario(string nomeProprietario)
        {
            _nomeProprietario = nomeProprietario;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComCpfCnpjProprietario(string cpfCnpjProprietario)
        {
            _cpfCnpjProprietario = cpfCnpjProprietario;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTipoArt(ETipoArtGalera tipoArt)
        {
            _tipoArt = tipoArt;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComModeloArt(EModeloARTGalera modeloArt)
        {
            _modeloArt = modeloArt;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComProfissionalID(int profissionalID)
        {
            _profissionalID = profissionalID;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComSistema(string sistema)
        {
            _sistema = sistema;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComDataSituacao(DateTime dataSituacao)
        {
            _dataSituacao = dataSituacao;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComDataBaixa(DateTime dataBaixa)
        {
            _dataBaixa = dataBaixa;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComValorPago(decimal valorPago)
        {
            _valorPago = valorPago;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComLogradouroObra(string logradouroObra)
        {
            _logradouroObra = logradouroObra;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComBairroObra(string bairroObra)
        {
            _bairroObra = bairroObra;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComCepObra(string cepObra)
        {
            _cepObra = cepObra;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComNumeroArtVinculada(string numeroArtVinculada)
        {
            _numeroArtVinculada = numeroArtVinculada;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComObservacao(string observacao)
        {
            _observacao = observacao;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComEmpresaID(int empresaID)
        {
            _empresaID = empresaID;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComNumeroRegistroEmpresaSistema(string numeroRegistroEmpresaSistema)
        {
            _numeroRegistroEmpresaSistema = numeroRegistroEmpresaSistema;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComNumeroRegistroVistoProfissionalSistema(string numeroRegistroVistoProfissionalSistema)
        {
            _numeroRegistroVistoProfissionalSistema = numeroRegistroVistoProfissionalSistema;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTipoRegistro(ETipoRegistroArtSistemaLegado tipoRegistro)
        {
            _tipoRegistro = tipoRegistro;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTipoParticipacao(ETipoParticipacaoArtSistemaLegado tipoParticipacao)
        {
            _tipoParticipacao = tipoParticipacao;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTipoVinculo(ETipoVinculoArtSistemaLegado tipoVinculo)
        {
            _tipoVinculo = tipoVinculo;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComValorContrato(decimal valorContrato)
        {
            _valorContrato = valorContrato;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTelefoneObra(string telefoneObra)
        {
            _telefoneObra = telefoneObra;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComCidadeEnderecoObra(int cidadeEnderecoObra)
        {
            _cidadeEnderecoObra = cidadeEnderecoObra;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTelefoneProprietario(string telefoneProprietario)
        {
            _telefoneProprietario = telefoneProprietario;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTelefoneContratante(string telefoneContratante)
        {
            _telefoneContratante = telefoneContratante;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComCepContratante(string cepContratante)
        {
            _cepContratante = cepContratante;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComCidadeContratante(int cidadeContratante)
        {
            _cidadeContratante = cidadeContratante;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComBairroContratante(string bairroContratante)
        {
            _bairroContratante = bairroContratante;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComEnderecoContratante(string enderecoContratante)
        {
            _enderecoContratante = enderecoContratante;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComEmailProfissionalSistema(string emailProfissionalSistema)
        {
            _emailProfissionalSistema = emailProfissionalSistema;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTelefoneProfissionalSistema(string telefoneProfissionalSistema)
        {
            _telefoneProfissionalSistema = telefoneProfissionalSistema;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComDataPagamento(DateTime dataPagamento)
        {
            _dataPagamento = dataPagamento;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTituloProfissionalSistema(long tituloProfissionalSistema)
        {
            _tituloProfissionalSistema = tituloProfissionalSistema;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComSetor(ESetorArtSistemaLegado setor)
        {
            _setor = setor;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComAutarquia(EAutarquiaArtSistemaLegado autarquia)
        {
            _autarquia = autarquia;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComEntidade(int entidade)
        {
            _entidade = entidade;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComAtribuicao(EAtribuicaoArtSistemaLegado atribuicao)
        {
            _atribuicao = atribuicao;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComAreaTotal(decimal areaTotal)
        {
            _areaTotal = areaTotal;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComMotivoSituacaoAtual(string motivoSituacaoAtual)
        {
            _motivoSituacaoAtual = motivoSituacaoAtual;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComObjetoContrato(string objetoContrato)
        {
            _objetoContrato = objetoContrato;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComHonorario(string honorario)
        {
            _honorario = honorario;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComArtWeb(ArtWebGaleraPoco artWeb)
        {
            _artWeb = artWeb;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComProfissional(ProfissionalSistemaLegado profissional)
        {
            _profissional = profissional;
            _profissionalID = profissional.ProfissionalPocoID;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComEmpresaContratada(EmpresaSistemaLegado empresaContratada)
        {
            _empresaContratada = empresaContratada;
            _empresaID = empresaContratada.EmpresaPocoID;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComTitulo(TituloProfissionalSistemaLegado titulo)
        {
            _titulo = titulo;
            _tituloProfissionalSistema = titulo.Codigo;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComMunicipioContratante(ArtCidadeSistemaLegado municipioContratante)
        {
            _municipioContratante = municipioContratante;
            _cidadeContratante = municipioContratante.Codigo;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComMunicipioEnderecoObra(ArtCidadeSistemaLegado municipioEnderecoObra)
        {
            _municipioEnderecoObra = municipioEnderecoObra;
            _cidadeEnderecoObra = municipioEnderecoObra.Codigo;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComEntidadeClasse(ArtEntidadeSistemaLegado entidadeClasse)
        {
            _entidadeClasse = entidadeClasse;
            _entidade = entidadeClasse.Sequencia;
            return this;
        }

        internal ArtSistemaLegadoBuilder AdicionarAtividadeTecnica(ArtAtividadeSistemaLegado atividadeTecnica)
        {
            _atividades.Add(atividadeTecnica);
            return this;
        }

        internal ArtSistemaLegadoBuilder ComCodigoVerificacao(string codigoVerificacao)
        {
            _codigoVerificacao = codigoVerificacao;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComUsuarioCadastroeCrea(int usuarioCadastroeCrea)
        {
            _usuarioCadastroeCrea = usuarioCadastroeCrea;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComNomeUsuarioCadastroeCrea(string nomeUsuarioCadastroeCrea)
        {
            _nomeUsuarioCadastroeCrea = nomeUsuarioCadastroeCrea;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComUsuarioAtualizacaoeCrea(int usuarioAtualizacaoeCrea)
        {
            _usuarioAtualizacaoeCrea = usuarioAtualizacaoeCrea;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComNomeUsuarioAtualizacaoeCrea(string nomeUsuarioAtualizacaoeCrea)
        {
            _nomeUsuarioAtualizacaoeCrea = nomeUsuarioAtualizacaoeCrea;
            return this;
        }

        internal ArtSistemaLegadoBuilder ComDataAtualizacaoeCrea(DateTime dataAtualizacaoeCrea)
        {
            _dataAtualizacaoeCrea = dataAtualizacaoeCrea;
            return this;
        }

        internal ArtSistemaLegado Criar()
        {
            return new ArtSistemaLegado
            {
                AreaTotal = _areaTotal,
                ArtID = _artID,
                ArtWeb = _artWeb,
                Atividades = _atividades,
                Atribuicao = _atribuicao,
                Autarquia = _autarquia,
                BairroContratante = _bairroContratante,
                BairroObra = _bairroObra,
                CepContratante = _cepContratante,
                CepObra = _cepObra,
                CidadeContratante = _cidadeContratante,
                CidadeEnderecoObra = _cidadeEnderecoObra,
                Contratante = _contratante,
                CpfCnpjContratante = _cpfCnpjContratante,
                CpfCnpjProprietario = _cpfCnpjProprietario,
                DataART = _dataART,
                DataBaixa = _dataBaixa,
                DataCadastro = _dataCadastro,
                DataPagamento = _dataPagamento,
                DataSituacao = _dataSituacao,
                EmailProfissionalSistema = _emailProfissionalSistema,
                EmpresaContratada = _empresaContratada,
                EmpresaID = _empresaID,
                EnderecoContratante = _enderecoContratante,
                Entidade = _entidade,
                EntidadeClasse = _entidadeClasse,
                Honorario = _honorario,
                LogradouroObra = _logradouroObra,
                ModeloArt = _modeloArt,
                MotivoSituacaoAtual = _motivoSituacaoAtual,
                MunicipioContratante = _municipioContratante,
                MunicipioEnderecoObra = _municipioEnderecoObra,
                NomeProprietario = _nomeProprietario,
                NumeroArt = _numeroArt,
                NumeroArtVinculada = _numeroArtVinculada,
                NumeroRegistroEmpresaSistema = _numeroRegistroEmpresaSistema,
                NumeroRegistroVistoProfissionalSistema = _numeroRegistroVistoProfissionalSistema,
                ObjetoContrato = _objetoContrato,
                Observacao = _observacao,
                Profissional = _profissional,
                ProfissionalID = _profissionalID,
                Setor = _setor,
                Sistema = _sistema,
                SituacaoAtual = _situacaoAtual,
                TelefoneContratante = _telefoneContratante,
                TelefoneObra = _telefoneObra,
                TelefoneProfissionalSistema = _telefoneProfissionalSistema,
                TelefoneProprietario = _telefoneProprietario,
                TipoArt = _tipoArt,
                TipoParticipacao = _tipoParticipacao,
                TipoRegistro = _tipoRegistro,
                TipoVinculo = _tipoVinculo,
                Titulo = _titulo,
                TituloProfissionalSistema = _tituloProfissionalSistema,
                ValorContrato = _valorContrato,
                ValorPago = _valorPago,
                CodigoVerificacao = _codigoVerificacao,
                DataAtualizacaoeCrea = _dataAtualizacaoeCrea,
                NomeUsuarioAtualizacaoeCrea = _nomeUsuarioAtualizacaoeCrea,
                NomeUsuarioCadastroeCrea = _nomeUsuarioCadastroeCrea,
                UsuarioAtualizacaoeCrea = _usuarioAtualizacaoeCrea,
                UsuarioCadastroeCrea = _usuarioCadastroeCrea
            };
        }
    }
}