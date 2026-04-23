namespace HW5
{
    
    public class User
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string? Patronymic { get; set; }
        public int Age { get; set; }

        public User(string lastName, string firstName, string? patronymic, int age)
        {
            LastName = lastName;
            FirstName = firstName;
            Patronymic = patronymic;
            Age = age;
        }

       
        public string GetFullName()
        {
            if (string.IsNullOrWhiteSpace(Patronymic))
                return $"{LastName} {FirstName}";
            return $"{LastName} {FirstName} {Patronymic}";
        }

        public override string ToString()
        {
            return $"{GetFullName()}, возраст: {Age}";
        }
    }
}