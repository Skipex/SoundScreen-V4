using System.Text.Json.Serialization;

namespace SoundScreen_v4.Modelos;

internal class Musica
{
    private string[] tonalidades = {"C", "C#", "D", "Eb", "E", "F", "F#", "G", "Ab", "A", "Bb", "B"};
    [JsonPropertyName("song")]
    public string? Nome { get; set; }
    [JsonPropertyName("artist")]
    public string? Artista { get; set; }
    [JsonPropertyName("duration_ms")]
    public int Duracao { get; set; }
    [JsonPropertyName("genre")]
    public string? Genero { get; set; }
    [JsonPropertyName("key")]
    public int KeyTonalidade { get; set; }
    public string Tonalidade { get
        {
            return tonalidades[KeyTonalidade];
        }
    }

    public void ExibirDetalhes()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Duração (seg): {Duracao/1000}");
        Console.WriteLine($"Gênero: {Genero}");
        System.Console.WriteLine($"Tonalidade: {Tonalidade}");
    }
    
}
