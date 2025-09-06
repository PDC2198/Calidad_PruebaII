namespace EvaluaciónII.Models
{
    public class Name
    {
        public string Title { get; set; }
        public string First { get; set; }
        public string Last { get; set; }
    }

    public class Location
    {
        public Street Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Postcode { get; set; }
    }

    public class Street
    {
        public string Number { get; set; }
        public string Name { get; set; }
    }

    public class Coordinates
    {
        public string Latitude { get; set; }
        public string Longitude { get; set; }
    }

    public class Timezone
    {
        public string Offset { get; set; }
        public string Description { get; set; }
    }

    public class Picture
    {
        public string Large { get; set; }
        public string Medium { get; set; }
        public string Thumbnail { get; set; }
    }

    public class User
    {
        public Name Name { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public Location Location { get; set; }
        public string Phone { get; set; }
        public string Nat { get; set; }
        public Picture Picture { get; set; }
    }

    public class UserResponse
    {
        public User[] Results { get; set; }
        public int TotalResults { get; set; }
    }
}
