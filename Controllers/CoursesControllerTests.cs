using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tms.Api.Controllers;
using Tms.Api.Data;
using Tms.Api.Models;
using System.Threading.Tasks;

public class CoursesControllerTests
{
    [Fact]
    public async Task GetById_ReturnsCourse_WhenCourseExists()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase(databaseName: "GetById_ReturnsCourse_WhenCourseExists")
            .Options;

        var testCourse = new Course
        {
            CourseId = 1,
            CourseName = "Test Course",
            Description = "Test Desc",
            DurationDays = 5
        };

        // Seed the in-memory database
        using (var context = new TmsDbContext(options))
        {
            context.Courses.Add(testCourse);
            context.SaveChanges();
        }

        // Act
        using (var context = new TmsDbContext(options))
        {
            var controller = new CoursesController(context);
            var result = await controller.GetById(1);

            // Assert
            var okResult = Assert.IsType<ActionResult<Course>>(result);
            var course = Assert.IsType<Course>(okResult.Value);
            Assert.Equal(testCourse.CourseId, course.CourseId);
            Assert.Equal(testCourse.CourseName, course.CourseName);
        }
    }
}
