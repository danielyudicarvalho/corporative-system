namespace Repository.Logic.MySql
{
    using Commons.Log;
    using global::MySql.Data.MySqlClient;
    using System;
    using System.Collections.Generic;
    using System.Data;

    public class ClienteMySql<T> where T : class, new()
    {
        private string Banco { get; set; }
        private string Servidor { get; set; }
        private string Usuario { get; set; }
        private string Senha { get; set; }
        private MySqlConnection conn { get; set; }
        public List<T> Lista { get; set; }

        public ClienteMySql(string _Banco, string _Servidor, string _Usuario, string _Senha)
        {
            Banco = _Banco;
            Servidor = _Servidor;
            Usuario = _Usuario;
            Senha = _Senha;
            Lista = new List<T>();
        }

        public void CarregarDados(string sql)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Servidor) || string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Senha) || string.IsNullOrWhiteSpace(Banco))
                    throw new Exception("Obrigatório informar as credenciais!");

                conn = new MySqlConnection(string.Format("server={0};uid={1};pwd={2};database={3};", Servidor, Usuario, Senha, Banco));
                var dataAdapter = new MySqlDataAdapter(sql, conn);
                dataAdapter.SelectCommand.CommandTimeout = 600;
                var dataSet = new DataSet();
                dataAdapter.Fill(dataSet);
                Lista = dataSet.Tables[0].DataTableToList<T>();
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
            
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                new NLogLogger().Error(ex);
            }
        }
    }
}
