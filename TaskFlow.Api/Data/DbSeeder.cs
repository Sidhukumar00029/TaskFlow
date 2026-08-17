using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Domain.Entities;
using DomainTaskStatus = TaskFlow.Domain.Entities.TaskStatus;

namespace TaskFlow.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        if (await db.Projects.AnyAsync())
        {
            return;
        }

        var demoUser = await userManager.FindByEmailAsync("demo@taskflow.dev");
        if (demoUser is null)
        {
            demoUser = new ApplicationUser
            {
                UserName = "demo@taskflow.dev",
                Email = "demo@taskflow.dev",
                DisplayName = "Demo User",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(demoUser, "Demo123!");
        }

        var website = new ProjectEntity
        {
            Name = "Company Website Revamp",
            Description = "Redesign the marketing site and migrate to the new CMS.",
            Color = "#6366f1",
            OwnerId = demoUser.Id
        };
        var mobile = new ProjectEntity
        {
            Name = "Mobile App v2",
            Description = "Second major release of the customer-facing mobile app.",
            Color = "#22c55e",
            OwnerId = demoUser.Id
        };

        db.Projects.AddRange(website, mobile);
        await db.SaveChangesAsync();

        db.Tasks.AddRange(
            new TaskItem { Title = "Wireframe landing page", Description = "Draft low-fidelity wireframes for the new homepage.", Status = DomainTaskStatus.Done, Priority = TaskPriority.Medium, ProjectId = website.Id, AssigneeId = demoUser.Id, DueDate = DateTime.UtcNow.AddDays(-3) },
            new TaskItem { Title = "Set up headless CMS", Description = "Provision and configure the new CMS instance.", Status = DomainTaskStatus.InProgress, Priority = TaskPriority.High, ProjectId = website.Id, AssigneeId = demoUser.Id, DueDate = DateTime.UtcNow.AddDays(2) },
            new TaskItem { Title = "Migrate blog content", Description = "Move existing blog posts into the new CMS schema.", Status = DomainTaskStatus.ToDo, Priority = TaskPriority.Medium, ProjectId = website.Id, DueDate = DateTime.UtcNow.AddDays(10) },
            new TaskItem { Title = "SEO audit", Description = "Run a full SEO audit before launch.", Status = DomainTaskStatus.ToDo, Priority = TaskPriority.Low, ProjectId = website.Id, DueDate = DateTime.UtcNow.AddDays(-1) },
            new TaskItem { Title = "Design push notification flow", Description = "Define UX for opt-in push notifications.", Status = DomainTaskStatus.Done, Priority = TaskPriority.Medium, ProjectId = mobile.Id, AssigneeId = demoUser.Id },
            new TaskItem { Title = "Implement offline mode", Description = "Cache critical data for offline use.", Status = DomainTaskStatus.InProgress, Priority = TaskPriority.High, ProjectId = mobile.Id, AssigneeId = demoUser.Id, DueDate = DateTime.UtcNow.AddDays(5) },
            new TaskItem { Title = "Beta release to TestFlight", Description = "Ship the beta build to internal testers.", Status = DomainTaskStatus.ToDo, Priority = TaskPriority.High, ProjectId = mobile.Id, DueDate = DateTime.UtcNow.AddDays(14) }
        );

        await db.SaveChangesAsync();
    }
}
