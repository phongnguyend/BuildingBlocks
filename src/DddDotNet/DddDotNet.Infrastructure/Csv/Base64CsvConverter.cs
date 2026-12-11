using CsvHelper;
using System;

namespace DddDotNet.Infrastructure.Csv;

public sealed class Base64CsvConverter : ICsvConverter<byte[]>
{
    public byte[] Read(CsvReader reader, int index)
    {
        var value = reader.GetString(index);
        return string.IsNullOrEmpty(value) ? null : Convert.FromBase64String(value);
    }

    public void Write(CsvWriter writer, byte[] value)
    {
        writer.WriteField(value == null ? string.Empty : Convert.ToBase64String(value));
    }
}
