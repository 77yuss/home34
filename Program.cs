UserService userService = new UserService();



User user1 = new User()
{
  Id = 1,
  Name = "Abdulo",
  Age = 20,
  Address = "Karabolo"
};

userService.AddUser(user1);

User updatedUser1 = new User()
{
  Id = 1,
  Name = "Abdullo",
  Age = 20,
  Address = "Karabolo"
};

userService.Update(updatedUser1);

System.Console.WriteLine($"{user1.Name}");
