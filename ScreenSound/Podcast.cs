class Podcast
{
    public string Nome { get; }
    public string Host { get; }
    public List<Episodio> TotalEpisodios = new List<Episodio>();

    public Podcast(string nome, string host)
    {
        Nome = nome;
        Host = host;
    }

    public void AdicionarEpisodio(Episodio episodio) 
    {
        TotalEpisodios.Add(episodio);
    }

    public void ExibirDetalhes() 
    {
        //primeira linha tem que mostrar o nome e host

        // dps cada ep ordenado 

        //dps o total de episodios

        Console.WriteLine($"Podcast: {Nome}\n");
        Console.WriteLine($"Hosts: {Host}");

        var episodiosOrdenados = TotalEpisodios.OrderBy(ep => ep.Ordem);

        foreach (Episodio episodio in episodiosOrdenados)
        {
            Console.WriteLine($"Episódio {episodio.Ordem}. {episodio.Titulo}");
        }

        var totalEp = TotalEpisodios.Count();

        Console.WriteLine($"Total de episódios {totalEp}");

    }
}