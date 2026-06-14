namespace PracticaCuatro.Services;

public class BooksService {
  // Simula una base de datos
  private readonly List<Book> _books = [
      new Book{
        Id = 1,
        Title = "La fiesta del chivo",
        Gender = "Novela",
        Author = "Gabriel García Márquez"
      },
      new Book{
        Id = 2,
        Title = "El mundo de sofía",
        Gender="Una novela filosófica",
        Author= "Jostein Gaarder"
      }
  ];

  public List<Book> FindAll() {
    return _books;
  }

  public bool Delete(int id) {
    Book? book = _books.FirstOrDefault((book) => book.Id == id);

    if (book is null) {
      return false;
    }

    _books.Remove(book);

    return true;
  }

  public bool Create(Book book) {
    _books.Add(book);
    return true;
  }
}
