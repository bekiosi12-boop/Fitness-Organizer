using Fitness_Organizer.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Fitness_Organizer.Data
{
    /// <summary>
    /// Represents the Entity Framework database context for the Fitness Organizer application, providing access to
    /// workout plans and exercises stored in a MySQL database.
    /// </summary>
    /// <remarks>This context manages the application's data model and database connections. It configures the
    /// MySQL provider and defines entity relationships, including cascade delete behavior between workout plans and
    /// exercises. Use this context to query, add, update, or remove fitness-related data within the
    /// application.</remarks>
    public partial class FitnessOrganizerDbContext : DbContext
    {
        /// <summary>
        /// Configures the database context to use a MySQL database if no options have been previously configured.
        /// </summary>
        /// <param name="optionsBuilder">The builder used to configure options for this database context instance. If not already configured, MySQL
        /// connection settings will be applied.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql("Server=localhost;Database=fitness_organizer;user=root;password=0000;",
                    new MySqlServerVersion(new Version(8, 0, 40)));
            }
        }
        /// <summary>
        /// Gets or sets the collection of workout plans managed by the database context.
        /// </summary>
        /// <remarks>Use this property to query, add, update, or remove workout plans from the underlying
        /// database. Changes made to the collection are tracked by the context and persisted when SaveChanges is
        /// called.</remarks>
        
        public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
        /// <summary>
        /// Gets or sets the collection of exercises managed by the database context.
        /// </summary>
        
        public DbSet<Exercise> Exercises { get; set; }
        /// <summary>
        /// Configures the entity model for the database context, including relationships and constraints between
        /// entities.
        /// </summary>
        /// <param name="modelBuilder">The builder used to define entity types, relationships, and database schema configuration for the context.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Exercise>(entity =>
            {
                entity.HasOne(e => e.WorkoutPlan)
                      .WithMany(p => p.Exercises)
                      .HasForeignKey(e => e.PlanId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            OnModelCreatingPartial(modelBuilder);

        }
        /// <summary>
        /// Provides an extension point for customizing the model configuration during context creation.
        /// </summary>
        /// <param name="modelBuilder">The builder used to construct the model for the context. Allows configuration of entity mappings,
        /// relationships, and constraints.</param>
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
        /// <summary>
        /// Initializes a new instance of the FitnessOrganizerDbContext class using default configuration settings.
        /// </summary>
        
        public FitnessOrganizerDbContext()
        {

        }
        /// <summary>
        /// Initializes a new instance of the FitnessOrganizerDbContext class using the specified options.
        /// </summary>
        /// <param name="options">The options to be used by the DbContext, including configuration such as the database provider and
        /// connection string. Cannot be null.</param>
        public FitnessOrganizerDbContext(DbContextOptions<FitnessOrganizerDbContext> options) : base(options)
        {

        }
    }
}
