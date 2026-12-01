using System.Reflection;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HeladeriaAdmin.Infrastructure.Persistencia;

public static class SqlScriptInstaller
{
    public static async Task InstalarAsync(HeladeriaDbContext context, CancellationToken cancellationToken = default)
    {
        var assembly = typeof(SqlScriptInstaller).Assembly;
        var resourceNames = assembly.GetManifestResourceNames()
            .Where(n => n.Contains(".Persistencia.Sql.", StringComparison.Ordinal)
                        && n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (resourceNames.Count == 0)
        {
            throw new InvalidOperationException("No se encontraron scripts SQL embebidos en Infrastructure.");
        }

        foreach (var resourceName in resourceNames)
        {
            await using var stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"No se pudo leer el recurso {resourceName}.");

            using var reader = new StreamReader(stream, Encoding.UTF8);
            var script = await reader.ReadToEndAsync(cancellationToken);
            foreach (var batch in SplitBatches(script))
            {
                if (string.IsNullOrWhiteSpace(batch))
                {
                    continue;
                }

                await context.Database.ExecuteSqlRawAsync(batch, cancellationToken);
            }
        }
    }

    private static IEnumerable<string> SplitBatches(string script)
    {
        var batches = new List<string>();
        var current = new StringBuilder();

        using var reader = new StringReader(script);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
            {
                batches.Add(current.ToString());
                current.Clear();
                continue;
            }

            current.AppendLine(line);
        }

        if (current.Length > 0)
        {
            batches.Add(current.ToString());
        }

        return batches;
    }
}
