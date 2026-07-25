class Musica
{

    public Musica(Banda artista)
    {
        Artista = artista;
    }



    public string Nome { get; set; }
    public Banda Artista { get; }
    public int Duracao { get; set; }
    public bool Disponivel { get; set; }

    public Genero genero { get; set; }
    
    //Alterando o método DescricaoResumida para uma propriedade somente leitura com lambda
    public string DescricaoResumida => $"A música {Nome} pertence à banda {Artista}";
    //{ 
    //get
    //{
    //return $"A música {Nome} pertence à banda {Artista}";
    //}

    //}

    public void ExibirFichaTecnica()
    { 
        Console.WriteLine($"Nome da música: {Nome}");
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Duração: {Duracao} segundos");
        if (Disponivel)
        {
            Console.WriteLine("Disponível no plano");
        }
        else
        {
            Console.WriteLine("Adquira o plano Plus+");
        }
    }
}

