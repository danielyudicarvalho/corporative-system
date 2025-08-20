namespace Test.Logic.Builders.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System;

    internal class ProfissionalSistemaConselheiroLicenciamentoBuilder
    {
        private int _profissionalSistemaConselheiroLicenciamentoID;
        private int _profissionalSistemaConselheiroID;
        private int? _profissionalSistemaConselheiroLicenciamentoPaiID;
        private DateTime _dataInicio;
        private DateTime _dataFinal;
        private DateTime? _dataRetorno;
        private int? _motivoID;
        private string _justificativa;
        private ProfissionalSistemaConselheiro _conselheiro;
        private Motivo _motivo;
        private ProfissionalSistemaConselheiroLicenciamento _licenciamentoPai;

        internal static ProfissionalSistemaConselheiroLicenciamentoBuilder CriarUmNovoLicenciamento()
        {
            return new ProfissionalSistemaConselheiroLicenciamentoBuilder();
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComProfissionalSistemaConselheiroLicenciamentoID(int profissionalSistemaConselheiroLicenciamentoID)
        {
            _profissionalSistemaConselheiroLicenciamentoID = profissionalSistemaConselheiroLicenciamentoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComProfissionalSistemaConselheiroID(int profissionalSistemaConselheiroID)
        {
            _profissionalSistemaConselheiroID = profissionalSistemaConselheiroID;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComConselheiro(ProfissionalSistemaConselheiro conselheiro)
        {
            _conselheiro = conselheiro;
            _profissionalSistemaConselheiroID = conselheiro.ProfissionalSistemaConselheiroID;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComDataInicio(DateTime dataInicio)
        {
            _dataInicio = dataInicio;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComDataFinal(DateTime dataFinal)
        {
            _dataFinal = dataFinal;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComDataRetorno(DateTime dataRetorno)
        {
            _dataRetorno = dataRetorno;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder CoMmotivoID(int motivoID)
        {
            _motivoID = motivoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder CoMmotivo(Motivo motivo)
        {
            _motivo = motivo;
            _motivoID = motivo.MotivoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComProfissionalSistemaConselheiroLicenciamentoPaiID(int profissionalSistemaConselheiroLicenciamentoPaiID)
        {
            _profissionalSistemaConselheiroLicenciamentoPaiID = profissionalSistemaConselheiroLicenciamentoPaiID;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamentoBuilder ComLicenciamentoPai(ProfissionalSistemaConselheiroLicenciamento licenciamentoPai)
        {
            _licenciamentoPai = licenciamentoPai;
            _profissionalSistemaConselheiroLicenciamentoPaiID = licenciamentoPai.ProfissionalSistemaConselheiroLicenciamentoID;
            return this;
        }

        internal ProfissionalSistemaConselheiroLicenciamento Criar()
        {
            return new ProfissionalSistemaConselheiroLicenciamento
            {
                DataInicio = _dataInicio,
                DataFinal = _dataFinal,
                DataRetorno = _dataRetorno,
                ProfissionalSistemaConselheiroID = _profissionalSistemaConselheiroID,
                Conselheiro = _conselheiro,
                ProfissionalSistemaConselheiroLicenciamentoID = _profissionalSistemaConselheiroLicenciamentoID,
                Motivo = _motivo,
                MotivoID = _motivoID,
                Justificativa = _justificativa,
                ProfissionalSistemaConselheiroLicenciamentoPaiID = _profissionalSistemaConselheiroLicenciamentoPaiID,
                LicenciamentoPai = _licenciamentoPai
            };
        }
    }
}