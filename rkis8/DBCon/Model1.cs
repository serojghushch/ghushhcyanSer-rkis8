namespace rkis8.DBCon
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<Activity> Activity { get; set; }
        public virtual DbSet<Event> Event { get; set; }
        public virtual DbSet<EventPlan> EventPlan { get; set; }
        public virtual DbSet<User> User { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Activity>()
                .Property(e => e.StartedAt)
                .HasPrecision(6);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.User)
                .WithOptional(e => e.Event)
                .WillCascadeOnDelete();

            modelBuilder.Entity<EventPlan>()
                .HasMany(e => e.Activity)
                .WithRequired(e => e.EventPlan)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<User>()
                .HasMany(e => e.Activity)
                .WithOptional(e => e.User)
                .HasForeignKey(e => e.ModeratorID);

            modelBuilder.Entity<User>()
                .HasMany(e => e.EventPlan)
                .WithOptional(e => e.User)
                .HasForeignKey(e => e.WinnerID);
        }
    }
}
