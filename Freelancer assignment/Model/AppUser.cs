using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class AppUser
{
    [BsonId]
    public ObjectId Id { get; set; }

    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; } 
    public string ProfilePicPath { get; set; }
    public DateTime CreatedAt { get; set; }
}
