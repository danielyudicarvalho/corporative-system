namespace Test.Logic.Builders.Reuniao.Votacao
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using System;
    using System.Collections.Generic;

    internal class ReuniaoParticipanteBuilder
    {
        private int _reuniaoParticipanteID;
        private int _reuniaoID;
        private Guid _codigo;
        public bool _ehEfetivo;
        private int? _reuniaoParticipanteEfetivoID;
        private int? _profissionalSistemaConselheiroID;
        private int? _pessoaAreaID;
        private int? _reuniaoConvocadoID;
        private EAcaoParticipanteReuniao _acaoValorID;
        private int _usuarioID;
        private DateTime? _dataConfirmacaoPresenca;
        private ESituacaoQuorumParticipante? _situacaoQuorumValorID;
        private ESituacaoReuniaoParticipante _situacaoValorID;
        private Reuniao _reuniao;
        private ReuniaoParticipante _efetivo;
        private ProfissionalSistemaConselheiro _conselheiro;
        private PessoaArea _pessoaArea;
        private ReuniaoConvocado _convocado;
        private Usuario _usuario;
        private readonly List<ReuniaoItem> _itensVistas = new List<ReuniaoItem>();

        internal static ReuniaoParticipanteBuilder CriarUmNovoParticipanteReuniao()
        {
            return new ReuniaoParticipanteBuilder();
        }

        internal ReuniaoParticipanteBuilder ComReuniaoParticipanteID(int reuniaoParticipanteID)
        {
            _reuniaoParticipanteID = reuniaoParticipanteID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComReuniaoID(int reuniaoID)
        {
            _reuniaoID = reuniaoID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComReuniao(Reuniao reuniao)
        {
            _reuniao = reuniao;
            _reuniaoID = reuniao.ReuniaoID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComReuniaoParticipanteEfetivoID(int reuniaoParticipanteEfetivoID)
        {
            _reuniaoParticipanteEfetivoID = reuniaoParticipanteEfetivoID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComEfetivo(ReuniaoParticipante efetivo)
        {
            _efetivo = efetivo;
            _reuniaoParticipanteEfetivoID = efetivo.ReuniaoParticipanteID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComProfissionalSistemaConselheiro(int profissionalSistemaConselheiroID)
        {
            _profissionalSistemaConselheiroID = profissionalSistemaConselheiroID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComConselheiro(ProfissionalSistemaConselheiro conselheiro)
        {
            _conselheiro = conselheiro;
            _profissionalSistemaConselheiroID = conselheiro.ProfissionalSistemaConselheiroID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComPessoaAreaID(int pessoaAreaID)
        {
            _pessoaAreaID = pessoaAreaID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComPessoaArea(PessoaArea pessoaArea)
        {
            _pessoaArea = pessoaArea;
            _pessoaAreaID = pessoaArea.PessoaAreaID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComCodigo(Guid codigo)
        {
            _codigo = codigo;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComReuniaoConvocadoID(int reuniaoConvocadoID)
        {
            _reuniaoConvocadoID = reuniaoConvocadoID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComConvocado(ReuniaoConvocado convocado)
        {
            _convocado = convocado;
            _reuniaoConvocadoID = convocado.ReuniaoConvocadoID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComAcao(EAcaoParticipanteReuniao acaoValorID)
        {
            _acaoValorID = acaoValorID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComUsuarioID(int usuarioID)
        {
            _usuarioID = usuarioID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComUsuario(Usuario usuario)
        {
            _usuario = usuario;
            _usuarioID = usuario.UsuarioID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComDataConfirmacaoPresenca(DateTime dataConfirmacaoPresenca)
        {
            _dataConfirmacaoPresenca = dataConfirmacaoPresenca;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComSituacaoQuorum(ESituacaoQuorumParticipante situacaoQuorumValorID)
        {
            _situacaoQuorumValorID = situacaoQuorumValorID;
            return this;
        }

        internal ReuniaoParticipanteBuilder ComSituacao(ESituacaoReuniaoParticipante situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ReuniaoParticipanteBuilder AdicionarItemVistas(ReuniaoItem item)
        {
            _itensVistas.Add(item);
            return this;
        }

        internal ReuniaoParticipanteBuilder SendoEfetivo()
        {
            _ehEfetivo = true;
            return this;
        }

        internal ReuniaoParticipante Criar()
        {
            return new ReuniaoParticipante
            {
                Codigo = _codigo,
                Convocado = _convocado,
                DataConfirmacaoPresenca = _dataConfirmacaoPresenca,
                ItensVistas = _itensVistas,
                Reuniao = _reuniao,
                ReuniaoConvocadoID = _reuniaoConvocadoID,
                ReuniaoID = _reuniaoID,
                ReuniaoParticipanteID = _reuniaoParticipanteID,
                SituacaoValorID = _situacaoValorID,
                Usuario = _usuario,
                UsuarioID = _usuarioID,
                Efetivo = _efetivo,
                PessoaAreaID = _pessoaAreaID,
                ProfissionalSistemaConselheiroID = _profissionalSistemaConselheiroID,
                PessoaArea = _pessoaArea,
                ReuniaoParticipanteEfetivoID = _reuniaoParticipanteEfetivoID,
                Conselheiro = _conselheiro,
                SituacaoQuorumValorID = _situacaoQuorumValorID,
                AcaoValorID = _acaoValorID,
                EhEfetivo = _ehEfetivo
            };
        }
    }
}