namespace CustomerMaintenance;


/// <summary> Contains the data for each customer </summary>
public class Customer
{
    /// <summary> New Customer object </summary>  
    public Customer() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Customer"/> class with the specified first name, last name, and
    /// email address.
    /// </summary>
    /// <param name="firstName">The customer's first name. Cannot be null or empty.</param>
    /// <param name="lastName">The customer's last name. Cannot be null or empty.</param>
    /// <param name="email">The customer's email address. Cannot be null or empty.</param>
    public Customer(string firstName, string lastName, string email) =>
        (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);

    /// <summary> User First Name. Read/Write </summary>
    public string FirstName { get; set; } = "";
    
    /// <summary> User Last Name. Read/Write </summary>
    public string LastName { get; set; } = "";
    
    /// <summary> User Email Read/Write </summary>
    public string Email { get; set; } = "";
    
    /// <summary> Displays concatonated text </summary>
    public string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
}