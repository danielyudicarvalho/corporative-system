namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System;
    using System.Collections.Generic;

    internal class ProfissionalSistemaConselheiroBuilder
    {
        private int _profissionalSistemaConselheiroID;
        private int? _profissionalSistemaConselheiroOrigemID;
        private int? _profissionalSistemaConselheiroEfetivoID;
        private int _profissionalSistemaID;
        private int _calendarioRenovacaoTercoID;
        private int _areaID;
        private EModalidadeCurso _modalidadeCursoValorID;
        private ESituacaoProfissionalSistemaConselheiro _situacaoValorID;
        private int _pessoaJuridicaID;
        private ETipoEmpresa _tipoEmpresaValorID;
        private string _cnpj;
        private string _nome;
        private string _razaoSocial;
        private DateTime _dataInicioMandato;
        private DateTime? _dataFinalMandato;
        private int? _profissionalSistemaConselheiroLicenciamentoValidoID;
        private int? _motivoID;
        private string _justificativa;
        private ProfissionalSistema _profissional;
        private Area _area;
        private PessoaJuridica _pessoaJuridica;
        private ProfissionalSistemaConselheiro _conselheiroEfetivo;
        private ProfissionalSistemaConselheiro _conselheiroOrigem;
        private CalendarioRenovacaoTerco _calendarioRenovacaoTerco;
        private ProfissionalSistemaConselheiroLicenciamento _licenciamentoValido;
        private Motivo _motivo;
        private readonly List<ProfissionalSistemaConselheiro> _suplentes = new List<ProfissionalSistemaConselheiro>();
        private readonly List<ProfissionalSistemaConselheiroLicenciamento> _licenciamentos = new List<ProfissionalSistemaConselheiroLicenciamento>();

        internal static ProfissionalSistemaConselheiroBuilder CriarUmNovoConselheiro()
        {
            return new ProfissionalSistemaConselheiroBuilder();
        }

        internal ProfissionalSistemaConselheiroBuilder ComProfissionalSistemaConselheiroID(int profissionalSistemaConselheiroID)
        {
            _profissionalSistemaConselheiroID = profissionalSistemaConselheiroID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComProfissionalSistemaConselheiroOrigemID(int profissionalSistemaConselheiroOrigemID)
        {
            _profissionalSistemaConselheiroOrigemID = profissionalSistemaConselheiroOrigemID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComProfissionalSistemaConselheiroEfetivoID(int profissionalSistemaConselheiroEfetivoID)
        {
            _profissionalSistemaConselheiroEfetivoID = profissionalSistemaConselheiroEfetivoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            _profissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComCalendarioRenovacaoTercoID(int calendarioRenovacaoTercoID)
        {
            _calendarioRenovacaoTercoID = calendarioRenovacaoTercoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComModalidadeCurso(EModalidadeCurso modalidadeCursoValorID)
        {
            _modalidadeCursoValorID = modalidadeCursoValorID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComSituacao(ESituacaoProfissionalSistemaConselheiro situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComPessoaJuridicaID(int pessoaJuridicaID)
        {
            _pessoaJuridicaID = pessoaJuridicaID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComTipoEmpresa(ETipoEmpresa tipoEmpresaValorID)
        {
            _tipoEmpresaValorID = tipoEmpresaValorID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComCNPJ(string cnpj)
        {
            _cnpj = cnpj;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComRazaoSocial(string razaoSocial)
        {
            _razaoSocial = razaoSocial;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComDataInicioMandato(DateTime dataInicioMandato)
        {
            _dataInicioMandato = dataInicioMandato;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComDataFinalMandato(DateTime dataFinalMandato)
        {
            _dataFinalMandato = dataFinalMandato;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComProfissional(ProfissionalSistema profissional)
        {
            _profissional = profissional;
            _profissionalSistemaID = profissional.PessoaID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComArea(Area area)
        {
            _area = area;
            _areaID = area.AreaID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComPessoaJuridica(PessoaJuridica pessoaJuridica)
        {
            _pessoaJuridica = pessoaJuridica;
            _pessoaJuridicaID = pessoaJuridica.PessoaID;
            _cnpj = _cnpj ?? pessoaJuridica.CpfCnpj;
            _nome = _nome ?? pessoaJuridica.Nome;
            _razaoSocial = _razaoSocial ?? pessoaJuridica.RazaoSocial;
            _tipoEmpresaValorID = _tipoEmpresaValorID > 0 ? _tipoEmpresaValorID : pessoaJuridica.TipoEmpresaValorID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComConselheiroEfetivo(ProfissionalSistemaConselheiro conselheiroEfetivo)
        {
            _conselheiroEfetivo = conselheiroEfetivo;
            _profissionalSistemaConselheiroEfetivoID = conselheiroEfetivo.ProfissionalSistemaConselheiroID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComConselheiroOrigem(ProfissionalSistemaConselheiro conselheiroOrigem)
        {
            _conselheiroOrigem = conselheiroOrigem;
            _profissionalSistemaConselheiroOrigemID = conselheiroOrigem.ProfissionalSistemaConselheiroID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComCalendarioRenovacaoTerco(CalendarioRenovacaoTerco calendarioRenovacaoTerco)
        {
            _calendarioRenovacaoTerco = calendarioRenovacaoTerco;
            _calendarioRenovacaoTercoID = calendarioRenovacaoTerco.CalendarioRenovacaoTercoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder AdicionarSuplente(ProfissionalSistemaConselheiro suplente)
        {
            _suplentes.Add(suplente);
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComProfissionalSistemaConselheiroLicenciamentoValidoID(int profissionalSistemaConselheiroLicenciamentoValidoID)
        {
            _profissionalSistemaConselheiroLicenciamentoValidoID = profissionalSistemaConselheiroLicenciamentoValidoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComLicenciamentoValido(ProfissionalSistemaConselheiroLicenciamento licenciamentoValido)
        {
            _licenciamentoValido = licenciamentoValido;
            _profissionalSistemaConselheiroLicenciamentoValidoID = licenciamentoValido.ProfissionalSistemaConselheiroLicenciamentoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder CoMmotivoID(int motivoID)
        {
            _motivoID = motivoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder CoMmotivo(Motivo motivo)
        {
            _motivo = motivo;
            _motivoID = motivo.MotivoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal ProfissionalSistemaConselheiroBuilder AdicionarLicenciamento(ProfissionalSistemaConselheiroLicenciamento licenciamento)
        {
            _licenciamentos.Add(licenciamento);
            return this;
        }

        internal ProfissionalSistemaConselheiro Criar()
        {
            return new ProfissionalSistemaConselheiro
            {
                CNPJ = _cnpj,
                Area = _area,
                AreaID = _areaID,
                CalendarioRenovacaoTerco = _calendarioRenovacaoTerco,
                CalendarioRenovacaoTercoID = _calendarioRenovacaoTercoID,
                ConselheiroEfetivo = _conselheiroEfetivo,
                ConselheiroOrigem = _conselheiroOrigem,
                DataFinalMandato = _dataFinalMandato,
                DataInicioMandato = _dataInicioMandato,
                ModalidadeCursoValorID = _modalidadeCursoValorID,
                Nome = _nome,
                PessoaJuridica = _pessoaJuridica,
                PessoaJuridicaID = _pessoaJuridicaID,
                Profissional = _profissional,
                ProfissionalSistemaConselheiroEfetivoID = _profissionalSistemaConselheiroEfetivoID,
                ProfissionalSistemaConselheiroID = _profissionalSistemaConselheiroID,
                ProfissionalSistemaConselheiroOrigemID = _profissionalSistemaConselheiroOrigemID,
                ProfissionalSistemaID = _profissionalSistemaID,
                RazaoSocial = _razaoSocial,
                SituacaoValorID = _situacaoValorID,
                Suplentes = _suplentes,
                TipoEmpresaValorID = _tipoEmpresaValorID,
                LicenciamentoValido = _licenciamentoValido,
                ProfissionalSistemaConselheiroLicenciamentoValidoID = _profissionalSistemaConselheiroLicenciamentoValidoID,
                Justificativa = _justificativa,
                Licenciamentos = _licenciamentos,
                Motivo = _motivo,
                MotivoID = _motivoID
            };
        }
    }
}