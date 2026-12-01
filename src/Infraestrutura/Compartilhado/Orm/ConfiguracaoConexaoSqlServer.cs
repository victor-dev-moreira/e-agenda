using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace eAgenda.Infraestrutura.Compartilhado.Orm;

public static class ConfiguracaoConexaoSqlServer
{
    public static string ObterConnectionString(IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("A ConnectionStrings:SqlServer não foi configurada.");

        string? password = configuration["MSSQL_SA_PASSWORD"]
            ?? Environment.GetEnvironmentVariable("MSSQL_SA_PASSWORD")
            ?? LerSenhaDoArquivoEnv();

        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Configure MSSQL_SA_PASSWORD no ambiente ou no arquivo .env.");

        return new SqlConnectionStringBuilder(connectionString)
        {
            Password = password
        }.ConnectionString;
    }

    private static string? LerSenhaDoArquivoEnv()
    {
        IEnumerable<string> diretorios = new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory }
            .SelectMany(IncluirDiretoriosPais)
            .Distinct();

        foreach (string diretorio in diretorios)
        {
            string caminho = Path.Combine(diretorio, ".env");
            if (!File.Exists(caminho))
                continue;

            foreach (string linha in File.ReadLines(caminho))
            {
                string valor = linha.Trim();
                if (valor.StartsWith("MSSQL_SA_PASSWORD=", StringComparison.Ordinal))
                    return valor["MSSQL_SA_PASSWORD=".Length..].Trim().Trim('"', '\'');
            }
        }

        return null;
    }

    private static IEnumerable<string> IncluirDiretoriosPais(string diretorio)
    {
        for (DirectoryInfo? atual = new(diretorio); atual is not null; atual = atual.Parent)
            yield return atual.FullName;
    }
}
