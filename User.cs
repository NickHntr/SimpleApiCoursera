using System;

namespace ApiFinal;

public class User
{
    public int Id { get; set; }


    public required string FullName { get; set; }


    public required string Title { get; set; }


    public required string Email { get; set; }
}
