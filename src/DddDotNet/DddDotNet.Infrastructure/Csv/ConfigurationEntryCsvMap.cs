using CsvHelper;
using DddDotNet.Domain.Entities;
using System;

namespace DddDotNet.Infrastructure.Csv;

[CsvRecordMap(typeof(ConfigurationEntry))]
internal partial class ConfigurationEntryCsvMap
{
    [CsvColumn(Optional = true)]
    public string Key { get; set; }

    [CsvColumn(Optional = true)]
    public string Value { get; set; }

    [CsvColumn(Optional = true)]
    public Guid Id { get; set; }

    [CsvColumn(Optional = true)]
    [CsvConverter(typeof(Base64CsvConverter))]
    public byte[] RowVersion { get; set; }

    [CsvColumn(Optional = true)]
    public DateTimeOffset CreatedDateTime { get; set; }

    [CsvColumn(Optional = true)]
    public DateTimeOffset? UpdatedDateTime { get; set; }
}
