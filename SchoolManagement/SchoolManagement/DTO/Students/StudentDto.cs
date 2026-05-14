namespace SchoolManagement.DTO.Students
{
    public class StudentDto : BaseListDto
    {
        required public string FirstName { get; set; }
        required public string LastName { get; set; }
        required public bool Gender { get; set; }
        required public DateOnly BirthDate { get; set; }
    }
}
