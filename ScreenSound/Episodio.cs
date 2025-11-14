class Episodio
{
    public int Ordem { get; }
    public string Titulo { get;  }
    public int Duracao { get; }
    public string Resumo { get; set; }
    public Episodio(int ordem, string titulo, int duracao)
    {
        Ordem = ordem;
        Titulo = titulo;
        Duracao = duracao;
    }

    public void AdicionarConvidados() 
    {
    }
}