using SQLite;

namespace MyMauiApp.Models;

[Table("People")]
public class Person
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    [MaxLength(50), Unique]
    public string Name { get; set; }
}