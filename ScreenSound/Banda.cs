class Banda
{
    private List<Album> albums = new List<Album>();

    public string nome { get; set; }


    public void AdicionarAlbum(Album album)
    {
        albums.Add(album);
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia de {nome}:");

        foreach (Album album in albums)
        {
            Console.WriteLine($"- {album.Nome} (Duração total: {album.DuracaoTotal} segundos)");
        }
    }
   
}