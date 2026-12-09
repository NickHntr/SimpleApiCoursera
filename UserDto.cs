using System;


namespace ApiFinal;

public class UserDto
{
   public int Id { get; set; }


    public required string FullName { get; set; }


    public required string Title { get; set; }


    public required string Email { get; set; }

}