using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace oxyplot.Structs
{
    public class SafeTensorMetadata
    {
        [JsonPropertyName("__metadata__")]
        public ModelSpecMetadata Metadata { get; set; }

        public Dictionary<string, TensorInfo> Tensors { get; set; }
    }

    public class ModelSpecMetadata
    {
        [JsonPropertyName("modelspec.hash_sha256")]
        public string HashSha256 { get; set; }

        [JsonPropertyName("modelspec.date")]
        public string Date { get; set; }

        [JsonPropertyName("modelspec.sai_model_spec")]
        public string SaiModelSpec { get; set; }

        [JsonPropertyName("modelspec.author")]
        public string Author { get; set; }

        [JsonPropertyName("modelspec.architecture")]
        public string Architecture { get; set; }

        [JsonPropertyName("modelspec.license")]
        public string License { get; set; }

        [JsonPropertyName("modelspec.implementation")]
        public string Implementation { get; set; }

        [JsonPropertyName("modelspec.thumbnail")]
        public string Thumbnail { get; set; }

        [JsonPropertyName("modelspec.title")]
        public string Title { get; set; }

        [JsonPropertyName("modelspec.description")]
        public string Description { get; set; }
    }

    public class TensorInfo
    {
        public int NumElements { get; set;  }
        [JsonPropertyName("dtype")]
        public string DataType { get; set; }

        [JsonPropertyName("shape")]
        public int[] Shape { get; set; }

        [JsonPropertyName("data_offsets")]
        public long[] DataOffsets { get; set; }
    }
}
