using System.Data.SqlClient;

namespace Lh_Pets
{
    public class Banco
    {
        private List<Cliente> lista = new List<Cliente>();

        public Banco()
        {
            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder()
                {
                    UserID = "sa",
                    Password = "12345",
                    DataSource = @"localhost\SQLEXPRESS",
                    InitialCatalog = "vendas",
                    IntegratedSecurity = false,
                    TrustServerCertificate = true
                };

                using (SqlConnection conexao = new SqlConnection(builder.ConnectionString))
                {
                    string sql = "SELECT * FROM tblclientes";

                    using (SqlCommand comando = new SqlCommand(sql, conexao))
                    {
                        conexao.Open();

                        using (SqlDataReader tabela = comando.ExecuteReader())
                        {
                            while (tabela.Read())
                            {
                                lista.Add(new Cliente()
                                {
                                    cpf_cnpj = tabela["cpf_cnpj"].ToString(),
                                    nome = tabela["nome"].ToString(),
                                    endereco = tabela["endereco"].ToString(),
                                    rg_ie = tabela["rg_ie"].ToString(),
                                    tipo = tabela["tipo"].ToString(),
                                    valor = (float)Convert.ToDecimal(tabela["valor"]),
                                    valor_imposto = (float)Convert.ToDecimal(tabela["valor_imposto"]),
                                    total = (float)Convert.ToDecimal(tabela["total"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public List<Cliente> GetLista()
        {
            return lista;
        }

        public string GetListaString()
        {
            string enviar =
@"<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'/>
<title>Lista de Clientes</title>

<style>
table {
    border-collapse: collapse;
    width: 80%;
    margin-top: 20px;
}
th, td {
    border: 1px solid black;
    padding: 6px;
}
th {
    background-color: #dddddd;
}
h2 {
    font-family: Arial;
}
</style>
</head>
<body>

<h2>Lista de Cliente</h2>

<table>
<tr>
    <th>CPF / CNPJ</th>
    <th>Nome</th>
    <th>Endereço</th>
    <th>RG / IE</th>
    <th>Tipo</th>
    <th>Valor</th>
    <th>Valor Imposto</th>
    <th>Total</th>
</tr>
";

            foreach (Cliente cli in GetLista())
            {
                enviar += $@"
<tr>
    <td>{cli.cpf_cnpj}</td>
    <td>{cli.nome}</td>
    <td>{cli.endereco}</td>
    <td>{cli.rg_ie}</td>
    <td>{cli.tipo}</td>
    <td>{cli.valor.ToString("C")}</td>
    <td>{cli.valor_imposto.ToString("C")}</td>
    <td>{cli.total.ToString("C")}</td>
</tr>";
            }

            enviar += @"</table></body></html>";

            return enviar;
        }
    }
}
