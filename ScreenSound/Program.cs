Banda queen = new Banda("Queen");

Album albumDoQueen = new Album("A night at the opera");

Musica musica1 = new Musica(queen, "Love of my life")
{
    Duracao = 218,
    Disponivel = true
};

Musica musica2 = new Musica(queen, "Bohemian Rhapsody")
{
    Duracao = 354,
    Disponivel = false
};

Genero genero1 = new Genero("Pagode");


musica2.AdicionarGenero(genero1);
musica1.AdicionarGenero(genero1);

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);
queen.AdicionarAlbum (albumDoQueen);

//musica1.ExiberFichaTecnica();
//musica2.ExiberFichaTecnica();
//queen.ExibirDiscografia();

Episodio episodio1 = new Episodio(1,"Episodio Ramon",100);
Episodio episodio2 = new Episodio(2, "Episodio Gabriel", 300);
Episodio episodio3 = new Episodio(3, "Episodio Romario", 400);

Podcast podcast1 = new Podcast("Superação", "Romario");
podcast1.AdicionarEpisodio(episodio1);
podcast1.AdicionarEpisodio(episodio3);
podcast1.AdicionarEpisodio(episodio2);

podcast1.ExibirDetalhes();

