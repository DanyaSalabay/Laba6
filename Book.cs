namespace Lab6
{
    /// <summary>
    /// Класс, представляющий книгу.
    /// </summary>
    public class Book
    {
        private string _title;
        private string _author;
        private int _year;

        /// <summary>
        /// Конструктор класса Book.
        /// </summary>
        /// <param name="title">Название книги.</param>
        /// <param name="author">Автор книги.</param>
        /// <param name="year">Год издания.</param>
        public Book(string title, string author, int year)
        {
            _title = title;
            _author = author;
            _year = year;
        }

        /// <summary>
        /// Название книги.
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        /// <summary>
        /// Автор книги.
        /// </summary>
        public string Author
        {
            get { return _author; }
            set { _author = value; }
        }

        /// <summary>
        /// Год издания.
        /// </summary>
        public int Year
        {
            get { return _year; }
            set { _year = value; }
        }
    }
}