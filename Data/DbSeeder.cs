using BookShopping.Constants;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace BookShopping.Data
{
    public class DbSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider service)
        {
            var userMgr = service.GetService<UserManager<IdentityUser>>();
            var roleMgr = service.GetService<RoleManager<IdentityRole>>();

            //adding some roles to db
            if (!await roleMgr.RoleExistsAsync(Roles.Admin.ToString()))
            {
                await roleMgr.CreateAsync(new IdentityRole(Roles.Admin.ToString()));
            }

            if (!await roleMgr.RoleExistsAsync(Roles.User.ToString()))
            {
                await roleMgr.CreateAsync(new IdentityRole(Roles.User.ToString()));
            }


            // create admin user
            var admin = new IdentityUser
            {
                UserName = "admin@gmail.com",
                Email = "admin@gmail.com",
                EmailConfirmed = true
            };
            var userInDb = await userMgr.FindByEmailAsync(admin.Email);
            if (userInDb is null)
            {
                var result = await userMgr.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                {
                    await userMgr.AddToRoleAsync(admin, Roles.Admin.ToString());
                }
            }
        }
    }
}
