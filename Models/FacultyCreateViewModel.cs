using ZealEducationManager.Models;

public class FacultyCreateViewModel
{
    public Faculty Faculty { get; set; }
    public List<User> PendingFacultyUsers { get; set; }

    public
        FacultyCreateViewModel()
    {
        Faculty = new Faculty();
        PendingFacultyUsers = new List<User>();
    }
}
