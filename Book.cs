namespace ConsoleApp11
{
    public class Book
    {
        // თვისებები
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }

        // კონსტრუქტორი
        public Book(int id, string title, string author, int year, string genre, decimal price)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
            Price = price;
            IsAvailable = true; // ნაგულისხმევად ხელმისაწვდომია
        }

        // ტექსტური წარმოდგენა
        public override string ToString()
        {
            string status = IsAvailable ? "ხელმისაწვდომი" : "დაკავებული";
            return $"ID: {Id} | '{Title}' - {Author} ({Year}) | ჟანრი: {Genre} | ფასი: ${Price:F2} | სტატუსი: {status}";
        }
    }
}