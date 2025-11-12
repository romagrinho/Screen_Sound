class Album {
    public string Nome { get; }
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);
    private List<Musica> musicas = new List<Musica>();

    public Album(string nome)
    {
        Nome = nome;
    }

    public void AdicionarMusica(Musica musica) {
        musicas.Add(musica);
    }

    public void ExibirMusicasdoAlbum()
    {

        Console.WriteLine($"Lista de músicas do álbum {Nome}:\n");
        foreach (var musica in musicas) {
            Console.WriteLine($"Musica: {musica.Nome}");        
        }
        Console.WriteLine($"para ouvir este álbum inteiro você precisa de: {DuracaoTotal} ");
    }

}