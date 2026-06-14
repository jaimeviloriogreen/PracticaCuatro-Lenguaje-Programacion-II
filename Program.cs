global using PracticaCuatro.Models;
using PracticaCuatro.Services;
using Spectre.Console;

class Program {
  public static bool running = true;
  public static BooksService booksService = new BooksService();
  public static void Main(string[] args) {

    while (running) {

      var option = AnsiConsole.Prompt(
       new SelectionPrompt<string>()
           .Title("Indica una acción a realizar: ")
           .AddChoices("1. Mostrar libros", "2. Eliminar libro", "3. Agregar libro", "4. Salir")
        );

      List<Book> books = booksService.FindAll();

      switch (option) {
        case "1. Mostrar libros":
          AnsiConsole.Clear();
          var table = new Table();

          table.AddColumn("Id");
          table.AddColumn("Título");
          table.AddColumn("Género");
          table.AddColumn("Autor");

          foreach (Book book in books) {
            table.AddRow(book.Id.ToString(), book.Title, book.Gender, book.Author);
          }

          AnsiConsole.Write(table);
          break;
        case "2. Eliminar libro":
          AnsiConsole.Clear();
          int id = AnsiConsole.Ask<int>("Indica el id del libro que quieres eliminar: ");

          var confirmed = AnsiConsole.Confirm("¿Estás seguro?");

          if (confirmed) {
            bool isDeleted = booksService.Delete(id);

            if (!isDeleted) {
              AnsiConsole.MarkupLine("[red]Libro no encontrado![/]");
            }
            else {
              AnsiConsole.MarkupLine("[green]Libro eliminado![/]");
            }
          }
          else {
            AnsiConsole.MarkupLine("[yellow]Operación cancelada[/]");

          }

          break;
        case "3. Agregar libro":

          AnsiConsole.Clear();

          string titulo = AnsiConsole.Ask<string>("Indica el título: ");
          string genero = AnsiConsole.Ask<string>("Indica el género: ");
          string autor = AnsiConsole.Ask<string>("Indica el autor: ");

          int maxId = books.Max(b => b.Id);

          Book newBook = new() {
            Id = maxId + 1,
            Title = titulo,
            Gender = genero,
            Author = autor
          };
          booksService.Create(newBook);
          AnsiConsole.MarkupLine("[green]Libro agregado![/]");
          break;
        default:
          Console.WriteLine("Fin de la aplicación");
          running = false;
          break;

      }

    }
  }
}