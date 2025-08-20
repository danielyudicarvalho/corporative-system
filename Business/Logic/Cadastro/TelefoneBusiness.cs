namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;

    public class TelefoneBusiness : BaseBusiness<Telefone>
    {
        private readonly ITelefoneRepository repository;
        public TelefoneBusiness()
        {
            repository = new TelefoneRepository();
        }

        public void InserirTelefone(ref List<Telefone> lista)
        {
            if (!EstadoValido()) return;

            if (lista.Any(x => x.TipoTelefoneValorID == Entidade.TipoTelefoneValorID &&
                               x.DDD.Equals(Entidade.DDD) &&
                               x.Numero.Equals(Entidade.Numero)))
            {
                AdicionarMensagem("Telefone já inserido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            lista.Add(Entidade);            
        }

        public void RemoverTelefone(ref List<Telefone> lista, ETipoTelefone tipoTelefone, string ddd, string numero)
        {
            try
            {
                var obj = lista.Where(x => x.TipoTelefoneValorID == tipoTelefone && x.DDD == ddd && x.Numero == numero).FirstOrDefault();

                if (obj == null)
                {
                    AdicionarMensagem("Telefone não encontrado!", ETipoMensagem.SUCESSO);
                    return;
                }

                EhValido = lista.Remove(obj);

                if (!EhValido)
                    AdicionarMensagem("Não foi possível remover o telefone!", ETipoMensagem.ERRO);
            }
            catch (Exception)
            {
                AdicionarMensagem("Não foi possível remover o telefone!", ETipoMensagem.ERRO);
            }
        }

        public bool Validar()
        {
            return EstadoValido();
        }

        protected override bool EstadoValido()
        {
            if (Entidade == null)
            {
                AdicionarMensagem("Informe o Telefone!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!Entidade.EstadoValido())
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                EhValido = false;
            }

            return EhValido;
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        public Telefone Obter(int id)
        {
            return repository.Obter(x => x.TelefoneID == id);
        }

        public bool Excluir(int id, UsuarioLogado usuarioLogado)
        {
            var telefone = Obter(id);
            if (telefone == null)
            {
                AdicionarMensagem("Telefone não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            telefone.Excluir(usuarioLogado.UsuarioID);

            return repository.Atualizar(telefone);
        }

        public bool Pertence(int telefoneID, int pessoaID)
        {
            var telefone = Obter(telefoneID);

            if (telefone == null)
            {
                AdicionarMensagem("Telefone não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (telefone.PessoaID != pessoaID)
            {
                AdicionarMensagem("Telefone não pertence a pessoa informada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }
      
    }
}
