namespace ConsoleApp2;

    public class Movies2
    {
            //Console.WriteLine("Tell me the movies you want to watch:");
            public List<string> movies;
            public string movie;

            public Movies2(string movies)
            {
                Console.WriteLine("Enter the movie name:");
                //movie = Console.ReadLine();
                
                while (true)
                {
                    movie = Console.ReadLine();
                    if (movie != null) break;
                    movies.Add(movie);
                }
                
                return List<string> movies;
            }
            
    }   