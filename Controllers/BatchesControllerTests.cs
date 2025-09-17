using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Tms.Api.Controllers;
using Tms.Api.Data;
using Tms.Api.Models;
using Xunit;

public class BatchesControllerTests
{

    [Fact]
    public async Task Create_AddsNewBatch()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("Create_AddsNewBatch")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            var controller = new BatchesController(context);
            var batch = new Batch { BatchName = "New Batch" };

            var result = await controller.Create(batch);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);

            var returnBatch = Assert.IsType<Batch>(created.Value);
            Assert.Equal("New Batch", returnBatch.BatchName);
        }
    }

    [Fact]
    public async Task Delete_SoftDeletesBatch()
    {
        var options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase("Delete_SoftDeletesBatch")
            .Options;

        using (var context = new TmsDbContext(options))
        {
            context.Batch.Add(new Batch { BatchId = 1, BatchName = "DeleteMe", IsActive = true });
            context.SaveChanges();
        }

        using (var context = new TmsDbContext(options))
        {
            var controller = new BatchesController(context);

      
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
            new Claim(ClaimTypes.Name, "testuser"),
            new Claim(ClaimTypes.Role, "Administrator")
            }, "mock"));

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);

            var batch = await context.Batch.FindAsync(1);
            Assert.False(batch.IsActive);
            Assert.Equal("testuser", batch.ModifiedBy);
        }
    }

}
