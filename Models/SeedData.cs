using Microsoft.EntityFrameworkCore;

namespace Kursa4API.Models
{
    public static class SeedData
    {
        public static void SeedDatabase(KursovayaaContext context)
        {
            context.Database.Migrate();
            if (context.Persons.Count() == 0)
            {
                Person user = new Person { Email = "admin@mail.ru", Password = "12344"};
                user.Password = AuthOptions.GetHash(user.Password);
                context.Persons.Add(user);
                context.SaveChanges();
            }
        }
    }
}
