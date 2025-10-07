using Microsoft.EntityFrameworkCore;
using XPertWebApp.Models;

namespace XPertWebApp.DataAccess;

public class MySqlServerDbContext : DbContext
{
    public MySqlServerDbContext(DbContextOptions<MySqlServerDbContext> options) : base(options)
    { }

    public DbSet<Department> Departments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<TeacherGroup> TeacherGroups { get; set; }
    public DbSet<StudentGroup> StudentGroups { get; set; }

    public DbSet<TeacherUser> TeacherUsers { get; set; }
	public DbSet<StudentUser> StudentUsers { get; set; }

    public DbSet<TeacherUserView> TeacherUserViews { get; set; }
    public DbSet<StudentUserView> StudentUserViews { get; set; }

    public DbSet<StudentEnrollCourse> StudentEnrollCourses { get; set; }

    public DbSet<Course> Courses { get; set; }
    public DbSet<CourseType> CourseTypes { get; set; }

    public DbSet<AudioFile> AudioFiles { get; set; }
    public DbSet<VideoFile> VideoFiles { get; set; }

    public DbSet<ImageFile> ImageFiles { get; set; }

    public DbSet<EnrollCourse> EnrollCourses { get; set; }
    public DbSet<StudentCourse> StudentCourses { get; set; }

    public DbSet<CourseDetail> CourseDetails { get; set; }

    public DbSet<ActivityLog> ActivityLogs { get; set; }

    public DbSet<SetExam> SetExams { get; set; }
    public DbSet<ExamQuestion> ExamQuestions { get; set; }
    public DbSet<ExamStatus> ExamStatusus { get; set; }

    public DbSet<DeleteLog> DeleteLogs { get; set; }
    public DbSet<Notification> Notifications { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>().ToTable("Department");
        modelBuilder.Entity<User>().ToTable("User"); 
        modelBuilder.Entity<Subject>().ToTable("Subject");
        modelBuilder.Entity<TeacherGroup>().ToTable("TeacherGroup");
		modelBuilder.Entity<StudentGroup>().ToTable("StudentGroup");

        modelBuilder.Entity<Course>().ToTable("Course");
        modelBuilder.Entity<CourseType>().ToTable("CourseType");

        modelBuilder.Entity<AudioFile>().ToTable("AudioFile");
        modelBuilder.Entity<VideoFile>().ToTable("VideoFile");
        modelBuilder.Entity<ImageFile>().ToTable("ImageFile");

        modelBuilder.Entity<EnrollCourse>().ToTable("EnrollCourse");
        modelBuilder.Entity<StudentCourse>().ToTable("StudentCourse");

        modelBuilder.Entity<ActivityLog>().ToTable("ActivityLog");

        modelBuilder.Entity<SetExam>().ToTable("SetExam");
        modelBuilder.Entity<ExamQuestion>().ToTable("ExamQuestion");
        modelBuilder.Entity<ExamStatus>().ToTable("ExamStatus");

        modelBuilder.Entity<DeleteLog>().ToTable("DeleteLog");
        modelBuilder.Entity<Notification>().ToTable("Notification");

        //modelBuilder.Entity<TeacherUser>().Ignore(u => u.SelectedDepartmentId);
        //modelBuilder.Entity<TeacherUser>().Ignore(u => u.SelectedSubjectId);

        modelBuilder.Entity<TeacherUser>().HasNoKey();
		modelBuilder.Entity<StudentUser>().HasNoKey();
        modelBuilder.Entity<StudentEnrollCourse>().HasNoKey();
        modelBuilder.Entity<CourseDetail>().HasNoKey();

        modelBuilder.Entity<QuestionModel>().HasNoKey();
    }
}
