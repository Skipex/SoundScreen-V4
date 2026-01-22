
using System.Text.Json;

namespace SoundScreen_v4.Modelos;

internal class MusicasFavoritas
{
    public string? Nome { get; set; }
    public List<Musica> Favoritas { get; }

    public MusicasFavoritas(string nome)
    {
        Nome = nome;
        Favoritas = new List<Musica>();
    }

    public void AdicionarMusicaFavorita(Musica musica)
    {
        Favoritas.Add(musica);
    }

    public void ExibirMusicasFavoritas()
    {
        Console.WriteLine($"Músicas favoritas de {Nome}:");
        foreach (var musica in Favoritas)
        {
            Console.WriteLine($"- {musica.Nome} por {musica.Artista}");
        }
        System.Console.WriteLine();
    }

    internal void GerarArquivoJson()
    {
        string json = JsonSerializer.Serialize(new
        {
            nome = Nome,
            musicas = Favoritas
        });
       
        string nomeArquivo = $"musicas_favoritas_{Nome}.json";
        File.WriteAllText(nomeArquivo, json);
        Console.WriteLine($"Arquivo '{nomeArquivo}' gerado com sucesso!");
    }
}