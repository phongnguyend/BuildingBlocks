using CsvHelper;
using DddDotNet.CrossCuttingConcerns.Csv;
using DddDotNet.Domain.Entities;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DddDotNet.Infrastructure.Csv;

public class ConfigurationEntryCsvReader : ICsvReader<List<ConfigurationEntry>>
{
    public Task<List<ConfigurationEntry>> ReadAsync(Stream stream)
    {
        using var csv = CsvReader.Create(stream, new CsvReaderOptions { Separator = ',' });
        return Task.FromResult(csv.GetRecords<ConfigurationEntry>().ToList());
    }
}
