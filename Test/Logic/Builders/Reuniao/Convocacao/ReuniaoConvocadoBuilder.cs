namespace Test.Logic.Builders.Reuniao.Convocacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using System;
    using System.Collections.Generic;

    internal class ReuniaoConvocadoBuilder
    {
        private Guid _id;
        private int _reuniaoConvocadoID;
        private int _reuniaoConvocacaoID;
        private int? _reuniaoConvocadoEfetivoID;
        private int? _cargoID;
        private int? _pessoaFisicaID;
        private string _nome;
        private string _email;
        private int? _usuarioID;
        private string _descricao;
        private DateTime? _dataEnvio;
        private DateTime? _dataLeitura;
        private string _justificativa;
        private int? _sumarioAnexoID;
        private int? _usuarioEnvioID;
        private ESituacaoReuniaoConvocado _situacaoValorID;
        private ETipoConfirmacaoPresenca? _tipoConfirmacaoValorID;
        private ReuniaoConvocacao _convocacao;
        private ReuniaoConvocado _convocadoEfetivo;
        private Cargo _cargo;
        private PessoaFisica _pessoaFisica;
        private Usuario _usuarioEnvio;
        private SumarioAnexo _sumarioAnexo;
        private Usuario _usuario;
        private readonly List<ReuniaoConvocadoHistorico> _historicos = new List<ReuniaoConvocadoHistorico>();

        internal static ReuniaoConvocadoBuilder CriarUmNovoConvocado()
        {
            return new ReuniaoConvocadoBuilder();
        }

        internal ReuniaoConvocadoBuilder ComId(Guid id)
        {
            _id = id;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComReuniaoConvocadoID(int reuniaoConvocadoID)
        {
            _reuniaoConvocadoID = reuniaoConvocadoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComReuniaoConvocacaoID(int reuniaoConvocacaoID)
        {
            _reuniaoConvocacaoID = reuniaoConvocacaoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComCargoID(int cargoID)
        {
            _cargoID = cargoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComReuniaoConvocadoEfetivoID(int reuniaoConvocadoEfetivoID)
        {
            _reuniaoConvocadoEfetivoID = reuniaoConvocadoEfetivoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComConvocadoEfetivo(ReuniaoConvocado convocadoEfetivo)
        {
            _convocadoEfetivo = convocadoEfetivo;
            _reuniaoConvocadoEfetivoID = convocadoEfetivo.ReuniaoConvocadoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComPessoaFisicaID(int pessoaFisicaID)
        {
            _pessoaFisicaID = pessoaFisicaID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComNome(string nome)
        {
            _nome = nome;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComEmail(string email)
        {
            _email = email;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComDataEnvio(DateTime dataEnvio)
        {
            _dataEnvio = dataEnvio;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComDataLeitura(DateTime dataLeitura)
        {
            _dataLeitura = dataLeitura;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComJustificativa(string justificativa)
        {
            _justificativa = justificativa;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComUsuarioEnvioID(int usuarioEnvioID)
        {
            _usuarioEnvioID = usuarioEnvioID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComTipoConfirmacaoPresenca(ETipoConfirmacaoPresenca tipoConfirmacaoValorID)
        {
            _tipoConfirmacaoValorID = tipoConfirmacaoValorID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComSituacao(ESituacaoReuniaoConvocado situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComConvocacao(ReuniaoConvocacao convocacao)
        {
            _convocacao = convocacao;
            _reuniaoConvocacaoID = convocacao.ReuniaoConvocacaoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComCargo(Cargo cargo)
        {
            _cargo = cargo;
            _cargoID = cargo.CargoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComPessoaFisica(PessoaFisica pessoaFisica)
        {
            _pessoaFisica = pessoaFisica;
            _pessoaFisicaID = pessoaFisica.PessoaID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComUsuarioEnvio(Usuario usuarioEnvio)
        {
            _usuarioEnvio = usuarioEnvio;
            _usuarioEnvioID = usuarioEnvio.UsuarioID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal ReuniaoConvocadoBuilder ComSumarioAnexo(SumarioAnexo sumarioAnexo)
        {
            _sumarioAnexo = sumarioAnexo;
            _sumarioAnexoID = sumarioAnexo.SumarioAnexoID;
            return this;
        }

        internal ReuniaoConvocadoBuilder AdicionarHistorico(ReuniaoConvocadoHistorico historico)
        {
            _historicos.Add(historico);
            return this;
        }

        internal ReuniaoConvocado Criar()
        {
            return new ReuniaoConvocado
            {
                SituacaoValorID = _situacaoValorID,
                Cargo = _cargo,
                CargoID = _cargoID,
                Convocacao = _convocacao,
                DataEnvio = _dataEnvio,
                DataLeitura = _dataLeitura,
                Descricao = _descricao,
                Email = _email,
                Historicos = _historicos,
                Id = _id,
                Justificativa = _justificativa,
                Nome = _nome,
                PessoaFisica = _pessoaFisica,
                PessoaFisicaID = _pessoaFisicaID,
                ReuniaoConvocacaoID = _reuniaoConvocacaoID,
                ReuniaoConvocadoID = _reuniaoConvocadoID,
                UsuarioEnvio = _usuarioEnvio,
                UsuarioEnvioID = _usuarioEnvioID,
                SumarioAnexo = _sumarioAnexo,
                SumarioAnexoID = _sumarioAnexoID,
                Usuario = _usuario,
                UsuarioID = _usuarioID,
                TipoConfirmacaoValorID = _tipoConfirmacaoValorID,
                ReuniaoConvocadoEfetivoID = _reuniaoConvocadoEfetivoID,
                ConvocadoEfetivo = _convocadoEfetivo
            };
        }
    }
}