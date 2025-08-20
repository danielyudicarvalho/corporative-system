namespace Test.Logic.Builders.Fiscalizacao
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System;
    using System.Collections.Generic;

    internal class DefesaRecursoBuilder
    {
        private int _defesaRecursoID;
        private string _nomeAutuadoNotificado;
        private string _cpfCnpjAutuadoNotificado;
        private string _justificativa;
        private string _email;
        private string _nome;
        private string _cpfCnpj;
        private string _numeroRegistro;
        private ETipoResponsavelDefesaFiscalizacao? _tipoRegistroValorID;
        private EUF? _ufRegistroID;
        private int? _profissionalPessoaID;
        private int? _empresaPessoaID;
        private DateTime _dataDefesa;
        private int? _usuarioCadastroID;
        private long _protocoloID;
        private ProfissionalSistema _profissional;
        private EmpresaSistema _empresa;
        private Protocolo _protocolo;
        private readonly List<ArtRrtDefesaRecurso> _artsRrts = new List<ArtRrtDefesaRecurso>();
        private readonly List<DefesaComunicadoFiscalizacao> _defesasComunicados = new List<DefesaComunicadoFiscalizacao>();
        private readonly List<DefesaAutoInfracao> _defesasAutosInfracao = new List<DefesaAutoInfracao>();
        private readonly List<ProcessoAIRecurso> _recursosProcessoAutoInfracao = new List<ProcessoAIRecurso>();
        private readonly List<Anexo> _anexos = new List<Anexo>();

        internal static DefesaRecursoBuilder CriarUmaNovaDefesaRecurso()
        {
            return new DefesaRecursoBuilder();
        }

        internal DefesaRecursoBuilder ComDefesaRecursoID(int defesaRecursoID)
        {
            _defesaRecursoID = defesaRecursoID;
            return this;
        }

        internal DefesaRecursoBuilder ComNomeAutuadoNotificado(string nomeAutuadoNotificado)
        {
            _nomeAutuadoNotificado = nomeAutuadoNotificado;
            return this;
        }

        internal DefesaRecursoBuilder ComCpfCnpjAutuadoNotificado(string cpfCnpjAutuadoNotificado)
        {
            _cpfCnpjAutuadoNotificado = cpfCnpjAutuadoNotificado;
            return this;
        }

        internal DefesaRecursoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal DefesaRecursoBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal DefesaRecursoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal DefesaRecursoBuilder ComCpfCnpj(string cpfCnpj)
        {
            _cpfCnpj = cpfCnpj;
            return this;
        }

        internal DefesaRecursoBuilder ComNumeroRegistro(string numeroRegistro)
        {
            _numeroRegistro = numeroRegistro;
            return this;
        }

        internal DefesaRecursoBuilder ComTipoRegistro(ETipoResponsavelDefesaFiscalizacao tipoRegistroValorID)
        {
            _tipoRegistroValorID = tipoRegistroValorID;
            return this;
        }

        internal DefesaRecursoBuilder ComUFRegistro(EUF ufRegistroID)
        {
            _ufRegistroID = ufRegistroID;
            return this;
        }

        internal DefesaRecursoBuilder ComProfissionalPessoaID(int profissionalPessoaID)
        {
            _profissionalPessoaID = profissionalPessoaID;
            return this;
        }

        internal DefesaRecursoBuilder ComProfissionalPessoa(ProfissionalSistema profissional)
        {
            _profissional = profissional;
            _profissionalPessoaID = profissional.PessoaID;
            return this;
        }

        internal DefesaRecursoBuilder ComEmpresaPessoaID(int empresaPessoaID)
        {
            _empresaPessoaID = empresaPessoaID;
            return this;
        }

        internal DefesaRecursoBuilder ComEmpresaPessoa(EmpresaSistema empresaSistema)
        {
            _empresa = empresaSistema;
            return this;
        }

        internal DefesaRecursoBuilder ComDataDefesa(DateTime dataDefesa)
        {
            _dataDefesa = dataDefesa;
            return this;
        }

        internal DefesaRecursoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DefesaRecursoBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal DefesaRecursoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal DefesaRecursoBuilder AdicionarArtRrt(ArtRrtDefesaRecurso artRrtDefesaRecurso)
        {
            _artsRrts.Add(artRrtDefesaRecurso);
            return this;
        }

        internal DefesaRecursoBuilder AdicionarDefesaComunicadoFiscalizacao(DefesaComunicadoFiscalizacao defesaComunicadoFiscalizacao)
        {
            _defesasComunicados.Add(defesaComunicadoFiscalizacao);
            return this;
        }

        internal DefesaRecursoBuilder AdicionarDefesaAutoInfracao(DefesaAutoInfracao defesaAutoInfracao)
        {
            _defesasAutosInfracao.Add(defesaAutoInfracao);
            return this;
        }

        internal DefesaRecursoBuilder AdicionarProcessoAIRecurso(ProcessoAIRecurso processoAIRecurso)
        {
            _recursosProcessoAutoInfracao.Add(processoAIRecurso);
            return this;
        }

        internal DefesaRecursoBuilder AdicionarAnexo(Anexo anexo)
        {
            _anexos.Add(anexo);
            return this;
        }

        internal DefesaRecurso Criar()
        {
            return new DefesaRecurso
            {
                Anexos = _anexos,
                ArtsRrts = _artsRrts,
                CpfCnpjAutuadoNotificado = _cpfCnpjAutuadoNotificado,
                CpfCnpj = _cpfCnpj,
                DataDefesa = _dataDefesa,
                DefesaRecursoID = _defesaRecursoID,
                DefesasAutosInfracao = _defesasAutosInfracao,
                DefesasComunicados = _defesasComunicados,
                Email = _email,
                RecursosProcessoAutoInfracao = _recursosProcessoAutoInfracao,
                Empresa = _empresa,
                EmpresaPessoaID = _empresaPessoaID,
                Justificativa = _justificativa,
                Nome = _nome,
                NomeAutuadoNotificado = _nomeAutuadoNotificado,
                NumeroRegistro = _numeroRegistro,
                Profissional = _profissional,
                ProfissionalPessoaID = _profissionalPessoaID,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                TipoRegistroValorID = _tipoRegistroValorID,
                UFRegistroID = _ufRegistroID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}