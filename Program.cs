using oxyplot.Structs;
using OxyPlot;
using OxyPlot.Series;


var path = "D:\\repos\\ComfyUI\\models\\unet\\flux1-dev-fp8.safetensors";

using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
{
    byte[] buffer = new byte[16];

    // Read first 16 bytes
    int bytesRead = fileStream.Read(buffer, 0, 16);

    if (bytesRead == 0)
    {
        Console.WriteLine("File is empty");
        return;
    }

    for (int i = 0; i < bytesRead; i++)
    {
        byte currentByte = buffer[i];
        string binaryString = Convert.ToString(currentByte, 2).PadLeft(8, '0');
        Console.WriteLine($"Byte {i}: {currentByte:X2} - {binaryString}");

        Console.WriteLine($"Bits: ");
        for (int bitPosition = 7; bitPosition >= 0; bitPosition--)
        {
            bool isSet = (currentByte & (1 << bitPosition)) != 0;
            Console.WriteLine($"Bit {bitPosition}: {(isSet ? "1" : "0")}");
        }
        Console.WriteLine(); // Empty line for readability
    }
}

var df = SafetensorReader.ReadMetadata(path);
Console.ReadLine();

Console.WriteLine(df.Item2.FirstOrDefault(x => x.Key.Contains("model.diffusion_model.double_blocks.0.img_attn.proj.weight", StringComparison.InvariantCultureIgnoreCase)).Value.DataType);



foreach (var item in df.Item2.Select(x => x.Value.DataType).Distinct())
{
    Console.WriteLine(item + "\n");
}

var d = df.Item2.FirstOrDefault(x => x.Key.Contains("model.diffusion_model.double_blocks.0.img_attn.proj.weight", StringComparison.InvariantCultureIgnoreCase));

var ar = new byte[d.Value.DataOffsets[1] - d.Value.DataOffsets[0]];
using (FileStream fileStream = new(path, FileMode.Open, FileAccess.Read))
{
    fileStream.Position = d.Value.DataOffsets[0];
    fileStream.ReadExactly(ar);
}
float[] a = [.. ar.Select(F8_E4M3.ConvertF8E4M3ToFloat)];

Console.ReadLine();



