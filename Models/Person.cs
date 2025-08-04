using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("Person")] //This helps you map your entity to what you have on the db. You create your table yourself on your db
    //If the table here is the same name as the table on the db, this is not necessary.
    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
}
