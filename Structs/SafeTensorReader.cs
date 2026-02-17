using oxyplot.Structs;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

public class SafetensorReader
{
    private const int LENGTH_LENGTH = 8;
    public static ulong GetMetadataLength(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        var lengthBytes = new byte[8];
        stream.ReadExactly(lengthBytes);
        return BitConverter.ToUInt64(lengthBytes);
    }
    public static (ModelSpecMetadata, Dictionary<string, TensorInfo>) ReadMetadata(string filePath)
    {
        using var stream = File.OpenRead(filePath);
        ulong metadataLength = GetMetadataLength(filePath);
        var metadataJson = new byte[metadataLength];
        stream.Position = 8;
        stream.ReadExactly(metadataJson);
        var d = JsonSerializer.Deserialize<Dictionary<string, object>>(
            System.Text.Encoding.UTF8.GetString(metadataJson));
        return (JsonSerializer.Deserialize<ModelSpecMetadata>(d.FirstOrDefault().Value.ToString()), d.Skip(1).ToDictionary(x => x.Key, y => JsonSerializer.Deserialize<TensorInfo>(y.Value.ToString())));

    }
    public static float[] ReadTensorWeights(string filePath, string tensorName)
    {



        var metadata = ReadMetadata(filePath);
        var tensorInfo = metadata.Item2.FirstOrDefault(t => t.Key == tensorName);
        using var stream = File.OpenRead(filePath);

        // Calculate start position after metadata
        stream.Position = LENGTH_LENGTH +
                        System.Text.Encoding.UTF8.GetBytes(
                            JsonSerializer.Serialize(metadata)).Length;

        stream.Position += tensorInfo.Value.DataOffsets.FirstOrDefault();
        // Read weights
        float[] weights = new float[tensorInfo.NumElements];
        var buffer = new byte[tensorInfo.NumElements * sizeof(float)];

        if (stream.Read(buffer) != tensorInfo.NumElements * sizeof(float))
            throw new InvalidDataException("Failed to read tensor weights");

        Buffer.BlockCopy(buffer, 0, weights, 0, buffer.Length);

        return weights;
        }
}

