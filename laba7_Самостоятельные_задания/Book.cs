namespace laba7_Самостоятельные_задания
{
    internal class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public bool IsAvailable; public Book()
        {
            Title = "Неизвестно";
            Author = "Неизвестно";
            Year = 0;
            IsAvailable = false;
        }
        public Book(string title, string author, int year, bool isAvailable)
        {
            Title = title;
            Author = author;
            Year = year;
            IsAvailable = isAvailable;
        }
        public void PrintInfo()
        {
            string avail = IsAvailable ? "Доступна" : "Не доступна";
            Console.WriteLine($"Название: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Год издания: {Year}");
            Console.WriteLine($"Статус: {avail}");
        }
    }

}
