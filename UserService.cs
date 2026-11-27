public class UserService : IUserService
{
    List<User> users = [];

    public void AddUser(User user)
    {
       users.Add(user);
    }

    public void Delete(int id)
    {
       users.RemoveAt(id-1);
    }

    public void GetUsers()
    {
        foreach(var item in users)
        {
            System.Console.WriteLine($"{item.Id}. {item.Name}");
            System.Console.WriteLine($"Age: {item.Age}");
            System.Console.WriteLine($"Address: {item.Address}");
        }
    }

    public void Update(int id, string n, int a, string A)
    {
       foreach (var item in users)
       {
            if (id == item.Id)
            {
                item.Name = n;
                item.Age = a;
                item.Address = A;
                break;
            }

       }
    }

    public void Update(User user)
    {
        foreach (var item in users)
        {
            if(user.Id == item.Id)
            {
                item.Name = user.Name;
                item.Age = user.Age;
                item.Address = user.Address;
            }
        }
    }
}
