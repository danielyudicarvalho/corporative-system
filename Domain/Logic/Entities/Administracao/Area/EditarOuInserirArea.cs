namespace Domain.Logic.Entities.Administracao
{
    using ConstantTypes;
    using System.Linq;
    using static System.DateTime;

    public partial class Area
    {
        public bool PodeEditar()
        {
            return SituacaoValorID == ESituacaoArea.ATIVA;
        }

        internal void EstadoValidoInserir()
        {
            EstadoValido();

            foreach (var ramal in Ramais)
            {
                ramal.EstadoValido();
                if (ramal.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(ramal.ObterMensagens());
            }
        }

        internal void VerificaSePodeEditar()
        {
            VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
        }

        internal void CopiarDadosTelaEdicao(int usuarioID, Area areaTela)
        {
            VerificaSePodeEditar();
            if (!EhValido) return;

            Sigla = areaTela.Sigla;
            Descricao = areaTela.Descricao;
            Email = areaTela.Email;
            AreaPai = areaTela.AreaPai;
            AreaPaiID = areaTela.AreaPaiID;
            Municipio = areaTela.Municipio;
            MunicipioID = areaTela.MunicipioID;
            PermiteTarefaExterna = areaTela.PermiteTarefaExterna;

            AdicionarRamalEditar(areaTela, usuarioID);
            if (!EhValido) return;

            CancelarRamalEditar(areaTela, usuarioID);
            if (!EhValido) return;

            EstadoValido();
            if (!EhValido) return;

            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoArea.ATIVA;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            foreach (var ramal in Ramais)
            {
                ramal.ConfigurarCamposInsercao(usuarioID);
            }
        }

        private void AdicionarRamal(AreaRamal ramal, int usuarioID)
        {
            ramal.ConfigurarCamposInsercao(usuarioID);
            ramal.EstadoValido();
            if (ramal.EhValido)
            {
                Ramais.Add(ramal);
                return;
            }

            EhValido = false;
            AdicionarMensagens(ramal.ObterMensagens());
        }
        private void AdicionarRamalEditar(Area areaTela, int usuarioID)
        {
            foreach (var novoRamal in areaTela.Ramais.Where(r => RamaisAtivos.All(ra => ra.Ramal != r.Ramal)))
            {
                AdicionarRamal(novoRamal, usuarioID);
            }
        }
        private void CancelarRamalEditar(Area areaTela, int usuarioID)
        {
            foreach (var ramal in RamaisAtivos.Where(r => areaTela.Ramais.All(ra => ra.Ramal != r.Ramal)))
            {
                ramal.Cancelar(usuarioID);
                if (ramal.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(ramal.ObterMensagens());
            }
        }
    }
}