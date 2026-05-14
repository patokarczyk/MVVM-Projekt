namespace SchoolManagement.DTO.Students
{
    public class StudentCreateDto
    {
        required public string FirstName { get; set; }
        required public string LastName { get; set; }
        required public bool Gender { get; set; }
        required public DateOnly BirthDate { get; set; }
    }
}
