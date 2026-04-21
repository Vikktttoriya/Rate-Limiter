namespace UserService.DataAccessLayer;

public record UserDb
{
    public int Id { get; init; }         
    public string Login { get; init; }  
    public string Password { get; init; } 
    public string Name { get; init; }    
    public string Surname { get; init; } 
    public int Age { get; init; }  
    
    public UserDb(string login, string password, string name, string surname, int age)
    {
        Login = login;
        Password = password;
        Name = name;
        Surname = surname;
        Age = age;
    }
    
    public UserDb(int id, string login, string password, string name, string surname, int age)
    {
        Id = id;
        Login = login;
        Password = password;
        Name = name;
        Surname = surname;
        Age = age;
    }
}