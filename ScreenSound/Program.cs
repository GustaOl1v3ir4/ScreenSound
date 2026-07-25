Banda queen = new Banda();
queen.nome = "Queen";


Album albumDoQueen = new Album();
albumDoQueen.Nome = "A Night at the Opera";

Musica musica1 = new Musica(queen);
musica1.Nome = "Bohemian Rhapsody";
musica1.Duracao = 354;

Musica musica2 = new Musica(queen);
musica2.Nome = "Love of My Life";
musica2.Duracao = 217;

albumDoQueen.AdicionarMusica(musica1);
albumDoQueen.AdicionarMusica(musica2);

albumDoQueen.ExibirMusicasDoAlbum();
queen.AdicionarAlbum(albumDoQueen);
queen.ExibirDiscografia();