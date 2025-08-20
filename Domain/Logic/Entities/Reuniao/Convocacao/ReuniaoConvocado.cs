namespace Domain.Logic.Entities.Reuniao.Convocacao
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Cadastro.PF;
    using Cadastro.PF.Profissional;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Autenticacao;
    using ConstantTypes.Reuniao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Votacao;
    using static System.DateTime;

    public class ReuniaoConvocado : BaseEntity
    {
        public ReuniaoConvocado() { }

        public ReuniaoConvocado(string nome, string email, string descricao, int usuarioID)
        {
            Nome = nome;
            Email = email;
            Descricao = descricao;
            Id = Guid.NewGuid();
            SituacaoValorID = ESituacaoReuniaoConvocado.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            Historicos.Add(new ReuniaoConvocadoHistorico(null, email, usuarioID));
        }

        public ReuniaoConvocado(int pessoaID, PessoaFisica pessoaFisica, string descricao, int usuarioID)
        {
            PessoaFisicaID = pessoaID;
            PessoaFisica = pessoaFisica;

            if (pessoaFisica != null)
            {
                Nome = pessoaFisica.Nome;
                Email = pessoaFisica.Email;
                Usuario = pessoaFisica.Usuarios.LastOrDefault();
                UsuarioID = pessoaFisica.Usuarios.LastOrDefault()?.UsuarioID;

                Historicos.Add(new ReuniaoConvocadoHistorico(Usuario, Email, usuarioID));
            }

            Descricao = descricao;
            Id = Guid.NewGuid();
            SituacaoValorID = ESituacaoReuniaoConvocado.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public ReuniaoConvocado(int pessoaFisicaID, ProfissionalSistemaConselheiro conselheiro, int usuarioID)
        {
            Conselheiro = conselheiro;
            PessoaFisicaID = pessoaFisicaID;

            if (conselheiro != null)
            {
                PessoaFisica = conselheiro.Profissional;
                Nome = conselheiro.Profissional.Nome;
                Email = conselheiro.Profissional.Email;
                Usuario = conselheiro.Profissional.Usuarios.LastOrDefault();
                UsuarioID = conselheiro.Profissional.Usuarios.LastOrDefault()?.UsuarioID;
                Cargo = conselheiro.Profissional.ColaboradoresAtivos.FirstOrDefault()?.EnquadramentoFuncional?.Cargo;
                CargoID = Cargo?.CargoID;

                Historicos.Add(new ReuniaoConvocadoHistorico(Usuario, Email, usuarioID));
            }

            Id = Guid.NewGuid();
            SituacaoValorID = ESituacaoReuniaoConvocado.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public ReuniaoConvocado(ReuniaoConvocado convocadoEfetivo, int usuarioID)
        {
            var suplente = ((ProfissionalSistema)convocadoEfetivo.PessoaFisica).ObterUltimoConselheiro().SuplentesAtivos.Last();

            ConvocadoEfetivo = convocadoEfetivo;
            ReuniaoConvocadoEfetivoID = convocadoEfetivo.ReuniaoConvocadoID;
            Conselheiro = suplente;
            PessoaFisicaID = suplente.ProfissionalSistemaID;
            PessoaFisica = suplente.Profissional;
            Nome = PessoaFisica.Nome;
            Email = PessoaFisica.Email;
            Usuario = PessoaFisica.Usuarios.LastOrDefault();
            UsuarioID = PessoaFisica.Usuarios.LastOrDefault().UsuarioID;
            Cargo = PessoaFisica.ColaboradoresAtivos.FirstOrDefault().EnquadramentoFuncional.Cargo;
            CargoID = PessoaFisica.ColaboradoresAtivos.FirstOrDefault().EnquadramentoFuncional.CargoID;

            Id = Guid.NewGuid();
            SituacaoValorID = ESituacaoReuniaoConvocado.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            Historicos.Add(new ReuniaoConvocadoHistorico(Usuario, Email, usuarioID));
        }

        public ReuniaoConvocado(PessoaArea integrante, int usuarioID)
        {
            PessoaFisicaID = integrante?.PessoaID;
            PessoaFisica = integrante?.Pessoa;
            Integrante = integrante;

            if (integrante != null)
            {
                Cargo = integrante.Cargo;
                CargoID = Cargo.CargoID;
                Nome = PessoaFisica.Nome;
                Email = PessoaFisica.Email;
                Usuario = PessoaFisica.Usuarios.LastOrDefault();
                UsuarioID = PessoaFisica.Usuarios.LastOrDefault().UsuarioID;

                Historicos.Add(new ReuniaoConvocadoHistorico(Usuario, Email, usuarioID));
            }

            Id = Guid.NewGuid();
            SituacaoValorID = ESituacaoReuniaoConvocado.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public Guid Id { get; set; }
        public int ReuniaoConvocadoID { get; set; }
        public int ReuniaoConvocacaoID { get; set; }
        public int? ReuniaoConvocadoEfetivoID { get; set; }
        public int? CargoID { get; set; }
        public int? PessoaFisicaID { get; set; }
        public int? UsuarioID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Descricao { get; set; }
        public DateTime? DataEnvio { get; set; }
        public DateTime? DataLeitura { get; set; }
        public string Justificativa { get; set; }
        public int? SumarioAnexoID { get; set; }
        public ETipoConfirmacaoPresenca? TipoConfirmacaoValorID { get; set; }
        public int? UsuarioEnvioID { get; set; }
        public ESituacaoReuniaoConvocado SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ReuniaoConvocacao Convocacao { get; set; }
        public virtual ReuniaoConvocado ConvocadoEfetivo { get; set; }
        public virtual Cargo Cargo { get; set; }
        public virtual PessoaFisica PessoaFisica { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioEnvio { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }
        public ProfissionalSistemaConselheiro Conselheiro { get; set; }
        public PessoaArea Integrante { get; set; }

        public virtual ICollection<ReuniaoConvocadoHistorico> Historicos { get; set; } = new List<ReuniaoConvocadoHistorico>();
        public virtual ICollection<ReuniaoParticipante> Participantes { get; set; } = new List<ReuniaoParticipante>();

        public DateTime? ObterUltimaDataConfirmacao()
        {
            return Historicos.LastOrDefault(x => x.TipoConfirmacaoValorID.HasValue)?.DataCadastro;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoReuniaoConvocado situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O convocado não está com a situação {situacao.Descricao()} para convocação!");
        }

        internal void RegistrarLeitura(int usuarioID)
        {
            if (DataLeitura.HasValue) return;

            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocado.ATIVO);
            VerificaSeUsuarioPodeRegistrarLeitura(usuarioID);
            if (!EhValido) return;

            DataLeitura = Now;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
            AdicionarHistorico(new ReuniaoConvocadoHistorico(DataLeitura.Value, usuarioID));
        }

        internal void RegistrarPresenca(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocado.ATIVO);
            if (!EhValido) return;

            TipoConfirmacaoValorID = ETipoConfirmacaoPresenca.Presença_Confirmada;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
            Justificativa = null;
            AdicionarHistorico(new ReuniaoConvocadoHistorico(TipoConfirmacaoValorID.Value, usuarioID));
        }

        internal void RegistrarAusencia(string justificativa, SumarioAnexo sumarioAnexo, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniaoConvocado.ATIVO);
            if (!EhValido) return;

            Justificativa = justificativa;
            SumarioAnexo = sumarioAnexo;
            SumarioAnexoID = sumarioAnexo?.SumarioAnexoID;
            TipoConfirmacaoValorID = ETipoConfirmacaoPresenca.Justificativa_de_Ausência_Informada;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;

            AdicionarHistorico(new ReuniaoConvocadoHistorico(justificativa, sumarioAnexo, usuarioID));
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Nome))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do convocado!");

            if (string.IsNullOrWhiteSpace(Email))
                AdicionarQuebraDeRegra($"Obrigatório informar o e-mail do convocado {Nome}!");
            else if (!Email.ValidaEmail())
                AdicionarQuebraDeRegra($"O e-mail {Email} do convocado {Nome}!");

            if (PessoaFisicaID.HasValue && PessoaFisica == null)
                AdicionarQuebraDeRegra("Obrigatório informar o convocado!");
            else if (PessoaFisica != null)
            {
                if (PessoaFisica.Usuarios.Any() && !UsuarioID.HasValue)
                    AdicionarQuebraDeRegra("Obrigatório informar o usuário da pessoa física!");

                if (Integrante != null)
                {
                    if (Cargo == null)
                        AdicionarQuebraDeRegra($"Obrigatório informar o cargo do convocado {Nome} quando o mesmo for integrante!");

                    if (Integrante.DataFinal.HasValue)
                        AdicionarQuebraDeRegra($"O integrante {Nome} não´está ativo!");
                }

                if (Conselheiro != null)
                {
                    if (Cargo == null)
                        AdicionarQuebraDeRegra($"Obrigatório informar o cargo do convocado {Nome} quando o mesmo for conselheiro!");

                    Conselheiro.VerificaSeEstaComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO);
                    if (!Conselheiro.EhValido) AdicionarQuebrasDeRegra(Conselheiro.ObterMensagens());
                }
            }

            if (TipoConfirmacaoValorID == ETipoConfirmacaoPresenca.Justificativa_de_Ausência_Informada && string.IsNullOrEmpty(Justificativa))
                AdicionarMensagemDeSucesso("Obrigatório informar a Justificativa!");

            if (Id == Guid.Empty)
                AdicionarQuebraDeRegra("Obrigatório informar o ID!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        public bool PodeSerCancelado()
        {
            return Convocacao?.Pauta != null
                && SituacaoValorID == ESituacaoReuniaoConvocado.ATIVO
                && (Convocacao.Pauta.ReuniaoValida == null || Convocacao.Pauta.ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA)
                && !DataEnvio.HasValue
                && Convocacao.SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA
                && !TipoConfirmacaoValorID.HasValue;
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoReuniaoConvocado.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;

            AdicionarHistorico(new ReuniaoConvocadoHistorico(usuarioID));
        }

        internal void EnviarConvocacao(int usuarioID)
        {
            DataEnvio = Now;
            UsuarioEnvioID = usuarioID;
            AdicionarHistorico(new ReuniaoConvocadoHistorico(EAcaoReuniaoConvocado.Envio,Now,null, null, null, usuarioID));
        }

        public bool PodeReenviarConvocacao()
        {
            return Convocacao?.Pauta != null
                && Convocacao.SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA
                && (Convocacao.Pauta.ReuniaoValida == null || Convocacao.Pauta.ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA)
                && Convocacao.Pauta.SituacaoValorID == ESituacaoReuniaoPauta.ATIVA
                && Convocacao.DataEnvio.HasValue
                && !TipoConfirmacaoValorID.HasValue;
        }

        internal void ReenviarConvocacao(string email, string texto, int usuarioID)
        {
            var emailAtual = Email;
            var usuarioAtualID = UsuarioID;

            if (PessoaFisicaID.HasValue && PessoaFisica.Usuarios.Any())
            {
                Email = PessoaFisica.Usuarios.First().Email;

                if (!UsuarioID.HasValue)
                {
                    Usuario = PessoaFisica.Usuarios.First();
                    UsuarioID = PessoaFisica.Usuarios.First().UsuarioID;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    AdicionarQuebraDeRegra("Obrigatório informar o e-mail!");
                    return;
                }

                if (!email.ValidaEmail())
                {
                    AdicionarQuebraDeRegra($"O e-mail {email} está inválido!");
                    return;
                }

                Email = email;
            }

            DataEnvio = Now;
            UsuarioEnvioID = usuarioID;
            AdicionarHistorico(new ReuniaoConvocadoHistorico(EAcaoReuniaoConvocado.Reenvio,Now, emailAtual != Email ? Email : null,texto, usuarioAtualID != UsuarioID ? Usuario : null, usuarioID));
        }

        public bool PodeSolicitarConvocacaoDoSuplente()
        {
            return Convocacao?.Pauta != null
                && Convocacao.SituacaoValorID == ESituacaoReuniaoConvocacao.ATIVA
                && (Convocacao.Pauta.ReuniaoValida == null || Convocacao.Pauta.ReuniaoValida.SituacaoValorID == ESituacaoReuniao.CANCELADA)
                && new[] { EFinalidadeReuniao.Câmara_especializada, EFinalidadeReuniao.Plenária }.Contains(Convocacao.Pauta.Agenda.FinalidadeValorID)
                && Convocacao?.Pauta.SituacaoValorID == ESituacaoReuniaoPauta.ATIVA
                && PessoaFisica is ProfissionalSistema profissional
                && profissional.ObterUltimoConselheiro() != null
                && profissional.ObterUltimoConselheiro().SuplentesAtivos.Any()
                && !Convocacao.ConvocadosAtivos.Any(c => c.ReuniaoConvocadoEfetivoID == ReuniaoConvocadoID);
        }

        internal void VerificaSePodeSolicitarConvocacaoSuplente()
        {
            if (PodeSolicitarConvocacaoDoSuplente()) return;

            Convocacao.VerificaSeEstaComSituacao(ESituacaoReuniaoConvocacao.ATIVA);
            if (!Convocacao.EhValido)
            {
                AdicionarQuebrasDeRegra(Convocacao.ObterMensagens());
                return;
            }

            Convocacao.Pauta.VerificaSeEstaComSituacao(ESituacaoReuniaoPauta.ATIVA);
            Convocacao.Pauta.VerificaSePossuiReuniaoValidaDiferenteDeCancelada();
            if (!Convocacao.Pauta.EhValido)
            {
                AdicionarQuebrasDeRegra(Convocacao.Pauta.ObterMensagens());
                return;
            }

            if (!new[] { EFinalidadeReuniao.Câmara_especializada, EFinalidadeReuniao.Plenária }.Contains(Convocacao.Pauta.Agenda.FinalidadeValorID))
            {
                AdicionarQuebraDeRegra($"Não é possível convocar suplente quando a convocação é de pauta com a finalidade {Convocacao.Pauta.Agenda.FinalidadeValorID.Descricao()}!");
                return;
            }

            if (Convocacao.ConvocadosAtivos.Any(c => c.ReuniaoConvocadoEfetivoID == ReuniaoConvocadoID))
            {
                AdicionarQuebraDeRegra($"O convocado {Nome} já possui suplente infromado!");
                return;
            }

            var conselheiro = ((ProfissionalSistema)PessoaFisica).ObterUltimoConselheiro();
            if (conselheiro == null)
            {
                AdicionarQuebraDeRegra($"O convocado {Nome} deve ser conselheiro!");
                return;
            }

            if (conselheiro.SuplentesAtivos.Any()) return;

            AdicionarQuebraDeRegra($"O conselheiro {Nome} não possui suplente ativo!");
        }

        private void VerificaSePodeSerCancelado()
        {
            if (PodeSerCancelado()) return;

            if (SituacaoValorID != ESituacaoReuniaoConvocado.ATIVO)
                AdicionarQuebraDeRegra($"O convocado {Nome} não está ativo!");

            if (DataEnvio.HasValue)
                AdicionarQuebraDeRegra($"O convocado {Nome} já possui data de envio!");

            if (TipoConfirmacaoValorID.HasValue)
                AdicionarQuebraDeRegra($"O status da convocação do convocado {Nome} é {TipoConfirmacaoValorID.Descricao()}!");
        }
        private void AdicionarHistorico(ReuniaoConvocadoHistorico historico)
        {
            if (historico.EstadoValido())
            {
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }
        private void VerificaSeUsuarioPodeRegistrarLeitura(int usuarioID)
        {
            if (!UsuarioID.HasValue && usuarioID != EUsuario.SISTEMA.ToInt32())
                AdicionarQuebraDeRegra($"Somente o usuário {EUsuario.SISTEMA.Descricao()} pode registrar a leitura!");

            if (UsuarioID.HasValue && usuarioID != UsuarioID)
                AdicionarQuebraDeRegra($"Somente o usuário {PessoaFisica?.Nome} pode registrar a leitura!");
        }
    }
}