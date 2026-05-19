using AntiPhisher.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AntiPhisher.Infrastructure
{
    public class AppDbContext : DbContext
    {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            // DbSet
            public DbSet<User> Users { get; set; }
            public DbSet<Role> Roles { get; set; }
            public DbSet<Company> Companies { get; set; }

            public DbSet<Campaign> Campaigns { get; set; }
            public DbSet<CampaignScenario> CampaignScenarios { get; set; }
            public DbSet<CampaignTeamAssignment> CampaignTeamAssignments { get; set; }
            public DbSet<CampaignUserAssignment> CampaignUserAssignments { get; set; }

            public DbSet<Category> Categories { get; set; }
            public DbSet<DifficultyLevel> DifficultyLevels { get; set; }
            public DbSet<Scenario> Scenarios { get; set; }
            public DbSet<PhishingType> PhishingTypes { get; set; }

            public DbSet<Team> Teams { get; set; }
            public DbSet<TeamMember> TeamMembers { get; set; }

            public DbSet<UserAttempt> UserAttempts { get; set; }
            public DbSet<AIFeedback> AIFeedbacks { get; set; }

            public DbSet<Notification> Notifications { get; set; }
            public DbSet<LoginHistory> LoginHistories { get; set; }
            public DbSet<RefreshToken> RefreshTokens { get; set; }

            // NEW
            public DbSet<Subscription> Subscriptions { get; set; }
            public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
            public DbSet<Payment> Payments { get; set; }
            public DbSet<EmailVerification> EmailVerifications { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.ApplyConfigurationsFromAssembly(
                    typeof(AppDbContext).Assembly
                );
            }
        
    }
}
