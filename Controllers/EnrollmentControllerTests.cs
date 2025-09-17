using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Tms.Api.Controllers;
using Tms.Api.Data;
using Tms.Api.Models;
using Tms.Api.Dtos;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;

public class EnrollmentsControllerTests
{
    private TmsDbContext GetDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new TmsDbContext(options);
    }

    [Fact]
    public async Task GetById_ReturnsEnrollment_WhenExists()
    {
        // Arrange
        var dbName = nameof(GetById_ReturnsEnrollment_WhenExists);
        using var context = GetDbContext(dbName);

        var user = new User
        {
            UserId = 1,
            Username = "emp1",
            Email = "emp1@test.com",          
            PasswordHash = "hashedpassword"   
        };

        var course = new Course
        {
            CourseId = 1,
            CourseName = "Course A"
        };

        var cal = new CourseCalendar
        {
            CalendarId = 1,
            CourseId = 1,
            Course = course,
            StartDate = DateTime.UtcNow,            
            EndDate = DateTime.UtcNow.AddDays(30)  
        };

        var batch = new Batch
        {
            BatchId = 1,
            BatchName = "Batch A",
            CalendarId = 1,
            Calendar = cal
        };

        var enrollment = new Enrollment
        {
            EnrollmentId = 1,
            UserId = 1,
            User = user,
            BatchId = 1,
            Batch = batch,
            Status = "Requested"
        };

        context.Users.Add(user);
        context.Courses.Add(course);
        context.CourseCalendar.Add(cal);
        context.Batch.Add(batch);
        context.Enrollment.Add(enrollment);
        await context.SaveChangesAsync();

        var controller = new EnrollmentsController(context);

        // Act
        var result = await controller.GetById(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<EnrollmentDto>>(result);
        var dto = Assert.IsType<EnrollmentDto>(actionResult.Value);
        Assert.Equal("emp1", dto.EmployeeName);
        Assert.Equal("Course A", dto.CourseName);
    }


    [Fact]
    public async Task GetById_ReturnsNotFound_WhenNotExists()
    {
        using var context = GetDbContext(nameof(GetById_ReturnsNotFound_WhenNotExists));
        var controller = new EnrollmentsController(context);

        var result = await controller.GetById(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Requested_ReturnsOnlyRequestedEnrollments()
    {
        var dbName = nameof(Requested_ReturnsOnlyRequestedEnrollments);
        using var context = GetDbContext(dbName);

        var user = new User
        {
            UserId = 1,
            Username = "emp1",
            Email = "emp1@test.com",
            PasswordHash = "hashedpwd"
        };

        var course = new Course
        {
            CourseId = 1,
            CourseName = "Course A"
        };

        var cal = new CourseCalendar
        {
            CalendarId = 1,
            CourseId = 1,
            Course = course,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(30)
        };

        var batch = new Batch
        {
            BatchId = 1,
            BatchName = "Batch A",
            CalendarId = 1,
            Calendar = cal
          
        };

        context.Users.Add(user);
        context.Courses.Add(course);
        context.CourseCalendar.Add(cal);
        context.Batch.Add(batch);

        context.Enrollment.Add(new Enrollment
        {
            EnrollmentId = 1,
            UserId = 1,
            User = user,
            BatchId = 1,
            Batch = batch,
            Status = "Requested",
            RequestedOn = DateTime.UtcNow
        });

        context.Enrollment.Add(new Enrollment
        {
            EnrollmentId = 2,
            UserId = 1,
            User = user,
            BatchId = 1,
            Batch = batch,
            Status = "Approved",
            RequestedOn = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        var controller = new EnrollmentsController(context);

        
        var result = await controller.Requested();

        
        var actionResult = Assert.IsType<ActionResult<IEnumerable<EnrollmentDto>>>(result);
        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var dtos = Assert.IsAssignableFrom<IEnumerable<EnrollmentDto>>(okResult.Value);

        Assert.Single(dtos); 
    }

    [Fact]
    public async Task EnrollEmployee_AddsEnrollment_WhenNotExists()
    {
        var dbName = nameof(EnrollEmployee_AddsEnrollment_WhenNotExists);
        using var context = GetDbContext(dbName);

      
        var employeeRole = new Role { RoleId = 3, RoleName = "Employee" };
        context.Roles.Add(employeeRole);

       
        var user = new User
        {
            UserId = 1,
            Username = "emp1",
            Email = "emp1@test.com",
            PasswordHash = "hashedpassword",
            RoleId = employeeRole.RoleId
        };

        var course = new Course
        {
            CourseId = 1,
            CourseName = "Course A"
        };

        var cal = new CourseCalendar
        {
            CalendarId = 1,
            CourseId = 1,
            Course = course,
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(30)
        };

        var batch = new Batch
        {
            BatchId = 1,
            BatchName = "Batch A",
            CalendarId = cal.CalendarId,
            Calendar = cal,
            IsActive = true
        };

        // Add entities to context
        context.Users.Add(user);
        context.Courses.Add(course);
        context.CourseCalendar.Add(cal);
        context.Batch.Add(batch);

        await context.SaveChangesAsync();

        var controller = new EnrollmentsController(context);

        // Act
        var result = await controller.EnrollEmployee(1, 1);

        // Assert - controller returns Ok(new { EnrollmentId = ..., Status = ... })
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);

        // Use reflection to access anonymous object's properties safely
        var value = okResult.Value!;
        var valueType = value.GetType();

        var enrollmentIdProp = valueType.GetProperty("EnrollmentId");
        var statusProp = valueType.GetProperty("Status");

        Assert.NotNull(enrollmentIdProp); // ensure property exists
        Assert.NotNull(statusProp);

        var enrollmentId = (int)enrollmentIdProp.GetValue(value)!;
        var status = (string)statusProp.GetValue(value)!;

        Assert.True(enrollmentId > 0, "EnrollmentId should be a positive integer");
        Assert.Equal("Requested", status);
    }




    [Fact]
    public async Task EnrollEmployee_ReturnsBadRequest_WhenDuplicate()
    {
        var dbName = nameof(EnrollEmployee_ReturnsBadRequest_WhenDuplicate);
        using var context = GetDbContext(dbName);

        var user = new User
        {
            UserId = 1,
            Username = "emp1",
            Email = "emp1@test.com",
            PasswordHash = "hashedpassword"
        };

        var course = new Course
        {
            CourseId = 1,
            CourseName = "Course A"
        };

        var cal = new CourseCalendar
        {
            CalendarId = 1,
            CourseId = 1,
            Course = course,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(30)
        };

        var batch = new Batch
        {
            BatchId = 1,
            BatchName = "Batch A",
            CalendarId = 1,
            Calendar = cal
        };

        var enrollment = new Enrollment
        {
            EnrollmentId = 1,
            UserId = 1,
            User = user,
            BatchId = 1,
            Batch = batch,
            Status = "Requested",
            RequestedOn = DateTime.UtcNow
        };

        context.Users.Add(user);
        context.Courses.Add(course);
        context.CourseCalendar.Add(cal);
        context.Batch.Add(batch);
        context.Enrollment.Add(enrollment);
        await context.SaveChangesAsync();

        var controller = new EnrollmentsController(context);

        // Act
        var result = await controller.EnrollEmployee(1, 1);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Employee is already enrolled in this batch.", badRequest.Value);
    }

}
