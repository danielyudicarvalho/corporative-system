namespace Domain.Logic.Entities.Processo.Administrativo
{
    using System;
    using System.Linq;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    using static System.DateTime;
    using ConstantTypes.Processo.Administrativo;

    public class ProcessoAdmMonitor : BaseEntity
    {
        public ProcessoAdmMonitor()
        {
        }

        public ProcessoAdmMonitor(Usuario usuario, int usuarioCadastroID)
        {
            if (usuario != null)
            {
                Usuario = usuario;
                UsuarioID = usuario.UsuarioID;
            }

            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioCadastroID;
        }

        public int ProcessoAdmMonitorID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int UsuarioID { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public bool PodeSerExcluido => SituacaoValorID == ESituacao.ATIVO;

        public void VerificaSeUsuarioPodeExcluirMonitor(UsuarioLogado usuarioLogado, int areaAtualID)
        {
            if (!PodeSerExcluido)
                AdicionarQuebraDeRegra($"O Monitor não está mais ativo!");

            if (usuarioLogado.PessoaAreas.All(pa => pa.AreaID != areaAtualID) && usuarioLogado.UsuarioID != UsuarioID)
                AdicionarQuebraDeRegra($"O usuário logado pode remover apenas o seu monitor, quando a área atual do processo for diferente da sua!");
        }

        public bool ValidarNovoMonitor(ProcessoAdministrativo processo, UsuarioLogado usuarioLogado)
        {
            if (processo == null)
                AdicionarQuebraDeRegra("Informe o processo ao qual deseja adicionar o usuário como monitor!");
            else
            {
                EstadoValido();
                if (!EhValido) return EhValido;

                if (processo.MonitoresAtivos.Any(x => x.UsuarioID == UsuarioID))
                    AdicionarQuebraDeRegra($"O usuário informado já monitora o processo {processo.NumeroProtocoloFormatado}!");

                switch (processo.NivelAcessoValorID)
                {
                    case ENivelAcessoProcessoAdministrativo.Restrito:
                        if (processo.NivelAcessosAtivos.All(n => n.UsuarioID != UsuarioID))
                            AdicionarQuebraDeRegra($"O usuário informado deve estar no nível de acesso para monitorar o processo {processo.NumeroProtocoloFormatado}!");
                        break;
                    case ENivelAcessoProcessoAdministrativo.Público________Interno:
                        if (!usuarioLogado.EhFuncionarioDoCrea || !Usuario.PessoaFisica.EhFuncionarioDoCrea)
                            AdicionarQuebraDeRegra($"Somente funcionários do CREA-MS podem monitorar o processo {processo.NumeroProtocoloFormatado}!");
                        break;
                }
            }

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (UsuarioID == 0)
                AdicionarQuebraDeRegra("Informe o usuário para o monitoramento!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Usuário de cadastro não informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informado!");

            return EhValido;
        }

        public void Excluir(UsuarioLogado usuarioLogado, int areaAtualID)
        {
            VerificaSeUsuarioPodeExcluirMonitor(usuarioLogado, areaAtualID);
            if (!EhValido) return;

            SituacaoValorID = ESituacao.EXCLUÍDO;
            UsuarioAtualizacaoID = usuarioLogado.UsuarioID;
            DataAtualizacao = Now;
        }
    }
}
