using System.Text.Json;
using SoundScreen_v4.Filtros;
using SoundScreen_v4.Modelos;

using (HttpClient client = new HttpClient())
{
    try
    {
        string url = "https://guilhermeonrails.github.io/api-csharp-songs/songs.json";
        string response = await client.GetStringAsync(url);
        var musicas = JsonSerializer.Deserialize<List<Musica>>(response)!;

        LinqFilter.FiltrarMusicasPorTonalidadeKey(musicas, 1);
        LinqFilter.FiltrarMusicasPorTonalidade(musicas, "C#");

        //musicas[1].ExibirDetalhes();
        //LinqFilter.FiltrarPorGenero(musicas);
        //LinqOrder.ExibirListaDeArtistasOrdenados(musicas);
        //LinqFilter.FiltrarArtistasPorGenero(musicas, "blues");
        //LinqFilter.FiltrarMusicasPorArtista(musicas, "Adele");

        // var minhasMusicas = new MusicasFavoritas("Gustavo");
        // minhasMusicas.AdicionarMusicaFavorita(musicas[0]);
        // minhasMusicas.AdicionarMusicaFavorita(musicas[2]);
        // minhasMusicas.AdicionarMusicaFavorita(musicas[777]);
        // minhasMusicas.AdicionarMusicaFavorita(musicas[7]);
        // minhasMusicas.AdicionarMusicaFavorita(musicas[17]);
        // minhasMusicas.ExibirMusicasFavoritas();

        // var musicasFavoritasAmanda = new MusicasFavoritas("Amanda");
        // musicasFavoritasAmanda.AdicionarMusicaFavorita(musicas[1]);
        // musicasFavoritasAmanda.AdicionarMusicaFavorita(musicas[3]);
        // musicasFavoritasAmanda.AdicionarMusicaFavorita(musicas[27]);
        // musicasFavoritasAmanda.AdicionarMusicaFavorita(musicas[1007]);
        // musicasFavoritasAmanda.AdicionarMusicaFavorita(musicas[1027]);
        // musicasFavoritasAmanda.ExibirMusicasFavoritas();
        // musicasFavoritasAmanda.GerarArquivoJson();



    }
    catch (Exception ex)
    {
        Console.WriteLine($"Tivemos um problema. A API retornou: {ex.Message}");  
    }
    
}