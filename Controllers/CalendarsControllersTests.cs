using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tms.Api.Controllers;
using Tms.Api.Data;
using Tms.Api.Models;
using System.Threading.Tasks;

public class CalendarsControllerTests
{
    [Fact]
    public async Task Get_ReturnsCalendar_WhenExists()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("Get_ReturnsCalendar_WhenExists")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            context.CourseCalendar.Add(new CourseCalendar { CalendarId = 1, CourseId = 100 });
            context.SaveChanges();
        }

        using (var context = new TmsDbContext(options))
        {
            var controller = new CalendarsController(context);
            var result = await controller.Get(1);

            var actionResult = Assert.IsType<ActionResult<CourseCalendar>>(result);
            var calendar = Assert.IsType<CourseCalendar>(actionResult.Value);
            Assert.Equal(1, calendar.CalendarId);
        }
    }

    [Fact]
    public async Task Create_AddsNewCalendar()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("Create_AddsNewCalendar")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            var controller = new CalendarsController(context);
            var cal = new CourseCalendar { CalendarId = 2, CourseId = 200 };

            var result = await controller.Create(cal);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);

            var returnCal = Assert.IsType<CourseCalendar>(created.Value);
            Assert.Equal(2, returnCal.CalendarId);
        }
    }

    [Fact]
    public async Task Delete_RemovesCalendar()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("Delete_RemovesCalendar")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            context.CourseCalendar.Add(new CourseCalendar { CalendarId = 3, CourseId = 300 });
            context.SaveChanges();
        }

        using (var context = new TmsDbContext(options))
        {
            var controller = new CalendarsController(context);
            var result = await controller.Delete(3);

            Assert.IsType<NoContentResult>(result);
            Assert.Null(await context.CourseCalendar.FindAsync(3));
        }
    }
}
