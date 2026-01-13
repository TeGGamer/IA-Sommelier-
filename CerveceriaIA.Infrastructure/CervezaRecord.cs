
using System;
using Microsoft.SemanticKernel.Data; 

namespace CerveceriaIA.Infrastructure;

public class CervezaRecord
{
    [VectorStoreRecordKey] 
    public string Id { get; set; } = string.Empty;
    
    [VectorStoreRecordData]
    public string Nombre { get; set; } = string.Empty;

    [VectorStoreRecordData] 
    public string TextoParaEmbedding { get; set; } = string.Empty;
    
    //la huella digital numerica de la cerveza
    [VectorStoreRecordVector(1024)]// 1024 es la dimensión de mxbai-embed-large
    public ReadOnlyMemory<float> Vector { get; set; }
}