using SoundScreen_v4.Modelos;

namespace SoundScreen_v4.Filtros;

internal class LinqFilter
{
    public static void FiltrarPorGenero(List<Musica> musicas)
    {
        var todosOsGeneros = musicas
            .Select(m => m.Genero)
            .Distinct()
            .ToList();

        Console.WriteLine($"Gêneros musicais encontrados:");
        foreach (var genero in todosOsGeneros)
        {
            System.Console.WriteLine($"- {genero}");
        }
    }

    public static void FiltrarArtistasPorGenero(List<Musica> musicas, string generoDesejado)
    {
        var artistasDoGenero = musicas
            .Where(m => m.Genero != null && m.Genero.Contains(generoDesejado, StringComparison.OrdinalIgnoreCase))
            .Select(m => m.Artista)
            .Distinct()
            .OrderBy(a => a)
            .ToList();

        Console.WriteLine($"Artistas do gênero '{generoDesejado}':");
        foreach (var artista in artistasDoGenero)
        {
            Console.WriteLine($"- {artista}");
        }
    }

    public static void FiltrarMusicasPorArtista(List<Musica> musicas, string artirta)
    {
        var musicasDoArtista = musicas
            .Where(m => m.Artista != null && m.Artista.Equals(artirta, StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .OrderBy(m => m.Nome)
            .ToList();

        Console.WriteLine($"Músicas do artista '{artirta}':");
        foreach (var musica in musicasDoArtista)
        {
            Console.WriteLine($"- {musica.Nome}");
        }
    }

    public static void FiltrarMusicasPorTonalidadeKey(List<Musica> musicas, int tonalidade)
    {
        var musicasNaTonalidade = musicas
            .Where(m => m.KeyTonalidade == tonalidade)
            .OrderBy(m => m.Nome)
            .ToList();

        Console.WriteLine($"Músicas na tonalidade '{tonalidade}' ({musicasNaTonalidade.Count}):");
        foreach (var musica in musicasNaTonalidade)
        {
            Console.WriteLine($"- {musica.Nome} por {musica.Artista}");
        }
    }

    public static void FiltrarMusicasPorTonalidade(List<Musica> musicas, string tonalidade)
    {
        var musicasNaTonalidade = musicas
            .Where(m => m.Tonalidade.Equals(tonalidade, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Nome)
            .ToList();

        Console.WriteLine($"Músicas na tonalidade '{tonalidade}' ({musicasNaTonalidade.Count}):");
        foreach (var musica in musicasNaTonalidade)
        {
            Console.WriteLine($"- {musica.Nome} por {musica.Artista}");
        }
    }
}