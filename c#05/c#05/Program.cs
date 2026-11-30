using c_05;



Member member = new Member();



while (true)
{
    Console.Write("Enter ID: ");

    if (int.TryParse(Console.ReadLine(), out int id) && id > 0)
    {
        member.Id = id;
        break;
    }

    Console.WriteLine("");
}




while (true)
{
    Console.Write("Enter  Name: ");

    string name = Console.ReadLine();

    if (!string.IsNullOrEmpty(name))
    {
        member.Name = name;
        break;
    }

    Console.WriteLine("Name cannot be empty.");
}



while (true)
{
    Console.Write("Enter Member Age: ");

    if (int.TryParse(Console.ReadLine(), out int age) )
    {
        member.Age = age;
        break;
    }


}



while (true)
{
    Console.WriteLine("Choose Gender:");
    Console.WriteLine("1. Male");
    Console.WriteLine("2. Female");

    Console.Write("Enter your choice: ");

    if (int.TryParse(Console.ReadLine(), out int genderChoice) &&
        genderChoice >= 1 && genderChoice <= 2)
    {
        member.Gender = (Gender)genderChoice;
        break;
    }

    Console.WriteLine("Invalid choice. Please choose 1 or 2.");
}


while (true)
{
    Console.WriteLine("Choose Membership Type:");
    Console.WriteLine("1. Standard");
    Console.WriteLine("2. Premium");

    Console.Write("Enter your choice: ");

    if (int.TryParse(Console.ReadLine(), out int membershipChoice) &&
        membershipChoice >= 1 && membershipChoice <= 2)
    {
        

        if (member.MembershipType == MembershipType.Standard)
        {
            member.MembershipPrice = 500;
        }
        else
        {
            member.MembershipPrice = 700;
        }

        break;
    }

    Console.WriteLine("Invalid choice. Please choose 1 or 2.");
}
Console.WriteLine();
Console.WriteLine("===== Member Data ============");
Console.WriteLine($"ID: {member.Id}");
Console.WriteLine($"Name: {member.Name}");
Console.WriteLine($"Age: {member.Age}");
Console.WriteLine($"Gender: {member.Gender}");
Console.WriteLine($"Membership Type: {member.MembershipType}");
Console.WriteLine($"Membership Price: {member.MembershipPrice}");