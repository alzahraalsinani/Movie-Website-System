namespace project01
{
    public class Movie
    {

        public string Title { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }
        private int _rating;

        public int Rating
        {
            get { return _rating; }
            set { _rating = (value >= 1 && value <= 10) ? value : 5; }
        }

        public Movie(string title, string genre, int year, int rating)
        {
            Title = title;
            Genre = genre;
            Year = year;
            Rating = rating;
        }

        public class User
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public User(string name, int age)
            {
                Name = name;
                Age = age;
                Console.WriteLine($"Welcome {Name}!");
            }
        }

        public class Review
        {
            public string UserName { get; set; }
            public string MovieTitle { get; set; }
            public string Comment { get; set; }
            public int Rate { get; set; }

            public Review(string userName, string movieTitle, string comment, int rate)
            {
                UserName = userName;
                MovieTitle = movieTitle;
                Comment = comment;
                Rate = rate;
            }
        }

        class Program
        {
            
            static List<Movie> movies = new List<Movie>();
            static List<Review> reviews = new List<Review>();

            static void Main(string[] args)
            {
                
                User u1 = new User("alzahra", 23);


                movies.Add(new Movie("The Godfather", "Drama", 1972, 10));
                movies.Add(new Movie("The Lion King", "Animation", 1994, 9));
                movies.Add(new Movie("A Quiet Place", "Horror", 2018, 8));


                Console.WriteLine("\nMovies:");
                foreach (var movie in movies)
                {
                    Console.WriteLine($"{movie.Title} -- {movie.Rating}");
                }

                
                Review r1 = new Review(u1.Name, "Inception", "Great movie!", 10);
                reviews.Add(r1);

                
                Console.WriteLine("\nReviews:");
                foreach (var review in reviews)
                {
                    Console.WriteLine($"{review.UserName} rated {review.MovieTitle}: {review.Rate} -- {review.Comment}");
                }

                
                Console.ReadLine();
            }
        }
    }
}



