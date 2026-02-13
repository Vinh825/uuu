using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class FitConnectDbContext : DbContext
{
    public FitConnectDbContext()
    {
    }

    public FitConnectDbContext(DbContextOptions<FitConnectDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CoachPaymentInfo> CoachPaymentInfos { get; set; }

    public virtual DbSet<CoachProfile> CoachProfiles { get; set; }

    public virtual DbSet<CoachSubscription> CoachSubscriptions { get; set; }

    public virtual DbSet<CoachSubscriptionPlan> CoachSubscriptionPlans { get; set; }

    public virtual DbSet<CoachSubscriptionPrice> CoachSubscriptionPrices { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<Sport> Sports { get; set; }

    public virtual DbSet<TrainingPlan> TrainingPlans { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=FitConnectV1;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CoachPaymentInfo>(entity =>
        {
            entity.HasKey(e => e.CoachId).HasName("PK__CoachPay__F411D941DECC28E8");

            entity.Property(e => e.CoachId).ValueGeneratedNever();

            entity.HasOne(d => d.Coach).WithOne(p => p.CoachPaymentInfo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CoachPaym__Coach__6B24EA82");
        });

        modelBuilder.Entity<CoachProfile>(entity =>
        {
            entity.HasKey(e => e.CoachId).HasName("PK__CoachPro__F411D941F893A963");

            entity.Property(e => e.CoachId).ValueGeneratedNever();
            entity.Property(e => e.IsApproved).HasDefaultValue(false);

            entity.HasOne(d => d.Coach).WithOne(p => p.CoachProfile)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CoachProf__Coach__3E52440B");

            entity.HasMany(d => d.Sports).WithMany(p => p.Coaches)
                .UsingEntity<Dictionary<string, object>>(
                    "CoachSport",
                    r => r.HasOne<Sport>().WithMany()
                        .HasForeignKey("SportId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoachSpor__Sport__440B1D61"),
                    l => l.HasOne<CoachProfile>().WithMany()
                        .HasForeignKey("CoachId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CoachSpor__Coach__4316F928"),
                    j =>
                    {
                        j.HasKey("CoachId", "SportId").HasName("PK__CoachSpo__23B5C3B2F7D5B074");
                        j.ToTable("CoachSports");
                    });
        });

        modelBuilder.Entity<CoachSubscription>(entity =>
        {
            entity.HasKey(e => e.SubscriptionId).HasName("PK__CoachSub__9A2B249D5C9AB3BB");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Coach).WithMany(p => p.CoachSubscriptions).HasConstraintName("FK__CoachSubs__Coach__74AE54BC");

            entity.HasOne(d => d.Plan).WithMany(p => p.CoachSubscriptions).HasConstraintName("FK__CoachSubs__PlanI__75A278F5");
        });

        modelBuilder.Entity<CoachSubscriptionPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__CoachSub__755C22B77BA20822");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<CoachSubscriptionPrice>(entity =>
        {
            entity.HasKey(e => e.PriceId).HasName("PK__CoachSub__49575BAF9391B862");

            entity.HasOne(d => d.Plan).WithMany(p => p.CoachSubscriptionPrices).HasConstraintName("FK__CoachSubs__PlanI__70DDC3D8");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__Comments__C3B4DFCA749C800C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Post).WithMany(p => p.Comments).HasConstraintName("FK__Comments__PostId__4D94879B");

            entity.HasOne(d => d.User).WithMany(p => p.Comments).HasConstraintName("FK__Comments__UserId__4E88ABD4");
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.ConversationId).HasName("PK__Conversa__C050D8774C999094");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.User1).WithMany(p => p.ConversationUser1s).HasConstraintName("FK__Conversat__User1__571DF1D5");

            entity.HasOne(d => d.User2).WithMany(p => p.ConversationUser2s).HasConstraintName("FK__Conversat__User2__5812160E");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C0C9C113E1706");

            entity.Property(e => e.IsSeen).HasDefaultValue(false);
            entity.Property(e => e.SentAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Messages).HasConstraintName("FK__Messages__Conver__5CD6CB2B");

            entity.HasOne(d => d.Sender).WithMany(p => p.Messages).HasConstraintName("FK__Messages__Sender__5DCAEF64");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E123EE1705C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsRead).HasDefaultValue(false);

            entity.HasOne(d => d.User).WithMany(p => p.Notifications).HasConstraintName("FK__Notificat__UserI__534D60F1");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BCFDEA85007");

            entity.Property(e => e.OrderDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.OrderStatus).HasDefaultValue("Pending");
            entity.Property(e => e.PaymentStatus).HasDefaultValue("Unpaid");

            entity.HasOne(d => d.Plan).WithMany(p => p.Orders).HasConstraintName("FK__Orders__PlanId__68487DD7");

            entity.HasOne(d => d.Trainee).WithMany(p => p.Orders).HasConstraintName("FK__Orders__TraineeI__6754599E");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.PostId).HasName("PK__Posts__AA12601867DDD9A5");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Sport).WithMany(p => p.Posts).HasConstraintName("FK__Posts__SportId__49C3F6B7");

            entity.HasOne(d => d.User).WithMany(p => p.Posts).HasConstraintName("FK__Posts__UserId__48CFD27E");
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.ReportId).HasName("PK__Reports__D5BD480544987FAD");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Pending");

            entity.HasOne(d => d.Reporter).WithMany(p => p.Reports).HasConstraintName("FK__Reports__Reporte__7A672E12");
        });

        modelBuilder.Entity<Sport>(entity =>
        {
            entity.HasKey(e => e.SportId).HasName("PK__Sports__7A41AF3CFB84DEE8");
        });

        modelBuilder.Entity<TrainingPlan>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("PK__Training__755C22B7A1665BAB");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Coach).WithMany(p => p.TrainingPlans).HasConstraintName("FK__TrainingP__Coach__619B8048");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C67529A4A");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("Active");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
