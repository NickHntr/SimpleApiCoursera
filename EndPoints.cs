namespace Api.Endpoints;
using ApiFinal;
using Microsoft.AspNetCore.Http.HttpResults;


public static class EndPoints
{
    static List<User> users = new List<User>
{
    new User
    {
        Id = 1,
        FullName ="John Wick",
        Title = "Dog lover",
        Email = "example@john.com"
    },
    new User
    {
        Id = 2,
        FullName ="Test Tester",
        Title = "Subject",
        Email = "example@test.com"
    },
    new User
    {
        Id = 3,
        FullName ="Programer Progerof",
        Title = "Programer",
        Email = "example@programer.com"
    }

};


    public static void MapEndPoints(this WebApplication app)
    {
        //Helper method for verifying Json files
        bool JsonValidation(UserDto user)
        {
            var properties = typeof(UserDto).GetProperties();

            foreach(var prop in properties)
            {
                if (string.IsNullOrEmpty(prop.GetValue(user)?.ToString())

                || (prop.GetValue(user).ToString().All(char.IsLetterOrDigit)

                && prop.GetValue(user).ToString().Contains("<script>")))
                {
                    return false;
                }
                    
            }
            return true;
        }

        //Get All Users
        app.MapGet("/users", Results<Ok<List<User>>, NoContent> () =>
        {
            if (users.Count == 0 && users != null)
                return TypedResults.NoContent();
            else
                return TypedResults.Ok(users);
        }).RequireAuthorization();

        //Get Specific User By Id
        app.MapGet("/user/{id:int}", Results<NotFound, Ok<User>> (int id) =>
        {
            var userToReturn = users.FirstOrDefault(u => u.Id == id);

            return userToReturn is null ?
        TypedResults.NotFound() :
        TypedResults.Ok(userToReturn);

        }).WithName("GET_USER").RequireAuthorization();


        // Add New User
        app.MapPost("/add", Results<CreatedAtRoute<User>, BadRequest> (UserDto user) =>
        {
            
            if (JsonValidation(user))
            {
                var newUser = new User
                {
                    Id = users.Count + 1,
                    FullName = user.FullName,
                    Email = user.Email,
                    Title = user.Title
                };
               
              
                users.Add(newUser);

                return TypedResults.CreatedAtRoute(newUser, "GET_USER", new { newUser.Id });
            }

            else
                return TypedResults.BadRequest();
        }).RequireAuthorization();


        //Update Existing User
        app.MapPut("update/{id:int}", Results<Ok, NotFound, BadRequest> (int id, UserDto user) =>
        {
            if (users.Exists(u => u.Id == id))
            {
                if (JsonValidation(user))
                {
                    var updatedUser = new User
                    {
                        Id = user.Id,
                        FullName = user.FullName,
                        Email = user.Email,
                        Title = user.Title
                    };

                    users[users.FindIndex(u => u.Id == id)] = updatedUser;
                    return TypedResults.Ok();
                }

                return TypedResults.BadRequest();
            }

            else
                return TypedResults.NotFound();

        }).RequireAuthorization();



        //Delete User
        app.MapDelete("/delete/{id:int:min(0)}", Results<NoContent, NotFound> (int id) =>
        {
            try
            {
                users.RemoveAll(item => item.Id == id);
                return TypedResults.NoContent();
            }
            catch
            {

                return TypedResults.NotFound();
            }
        }).RequireAuthorization();


        //Intentional error to triger custom error handling middleware
        app.MapGet("/getError", () => users[100]);

    }
}
