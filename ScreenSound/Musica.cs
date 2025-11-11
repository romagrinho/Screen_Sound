using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

class Musica
{
    public string Nome { get; set; }
    public Banda Artista { get; }
    public int Duracao { get; set; }
    public bool Disponivel { get; set; }
    public string DescricaoResumida => $"A música {Nome} pertence à banda {Artista}";

    public List<Genero> Generos = new List<Genero>(); 


    public Musica(Banda artista) 
    {
        Artista = artista;
    }
    
    public void AdicionarGenero(Genero genero) 
    {
        Generos.Add(genero);
    }
   

    public void ExiberFichaTecnica() {

        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Duração: {Duracao}");
        Console.WriteLine($"Genero:{Generos[0].Nome}");


        if (Disponivel)
        {
            Console.WriteLine($"Disponivel no plano");
        }
        else {
            Console.WriteLine($"Adquira o plano PLUS");
        }
    }
}