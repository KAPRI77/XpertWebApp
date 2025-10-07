namespace XPertWebApp;

public static partial class Constant
{
    public enum Role
    {
        SuperAdmin = 1,
        Admin = 2,
        Teacher = 3,
        Student = 4
    }

    public enum CourseStatus
    {
        Pending = 1,
        InProgress = 2,
        Complete = 3,
        Discard = 4,
        OnHold = 5,
        Notstarted = 6
    }

    public enum CoursePercentage
    {
        Zero = 0,
        Twenty = 20,
        Forty = 40,
        Sixty = 60,
        Eighty = 80,
        Hundred = 100
    }

    public enum CourseType
    {
        Text = 1,
        Blog = 2,
        Youtube = 3,
        Audio = 4,
        Video = 5
    }
}
