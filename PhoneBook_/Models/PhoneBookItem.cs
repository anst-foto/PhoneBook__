using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PhoneBook_.Models;

public class PhoneBookItem
{
    public ObjectId Id { get; set; }
    
    [BsonElement("last_name")]
    public string LastName { get; set; }
    
    [BsonElement("first_name")]
    public string FirstName { get; set; }
    
    [BsonElement("phones")]
    public List<string> Phones { get; set; }

    [BsonIgnore]
    public string FullName => $"{LastName} {FirstName}";
}