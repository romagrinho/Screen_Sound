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

Genero genero1 = new Genero();
genero1.Nome = "Pagode";

musica2.AdicionarGenero(genero1);
musica1.AdicionarGenero(genero1);

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);
queen.AdicionarAlbum (albumDoQueen);

musica1.ExiberFichaTecnica();
musica2.ExiberFichaTecnica();
queen.ExibirDiscografia();