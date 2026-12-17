using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nyomtatvanyok.Data.Models;

namespace Nyomtatvanyok.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<FormTemplate> FormTemplates { get; set; }
        public DbSet<FormField> FormFields { get; set; }
        public DbSet<FieldOption> FieldOptions { get; set; }
        public DbSet<FormSubmission> FormSubmissions { get; set; }
        public DbSet<FieldValue> FieldValues { get; set; }
        public DbSet<Signature> Signatures { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<FormField>()
                .HasOne(f => f.FormTemplate)
                .WithMany(t => t.Fields)
                .HasForeignKey(f => f.FormTemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FieldOption>()
                .HasOne(f => f.FormField)
                .WithMany(t => t.Options)
                .HasForeignKey(f => f.FormFieldId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FormSubmission>()
                .HasOne(f => f.FormTemplate)
                .WithMany(t => t.Submissions)
                .HasForeignKey(f => f.FormTemplateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FieldValue>()
                .HasOne(f => f.FormSubmission)
                .WithMany(t => t.Values)
                .HasForeignKey(f => f.FormSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FieldValue>()
                .HasOne(f => f.FormField)
                .WithMany(t => t.Values)
                .HasForeignKey(f => f.FormFieldId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Signature>()
                .HasOne(f => f.FormSubmission)
                .WithMany(t => t.Signatures)
                .HasForeignKey(f => f.FormSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Signature>()
                .HasOne(f => f.FormField)
                .WithMany(t => t.Signatures)
                .HasForeignKey(f => f.FormFieldId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FormSubmission>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Signature>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FieldValue>()
                .HasIndex(f => new { f.FormSubmissionId, f.FormFieldId })
                .IsUnique();

            modelBuilder.Entity<Signature>()
                .HasIndex(f => new { f.FormSubmissionId, f.FormFieldId })
                .IsUnique();

            modelBuilder.Entity<FormTemplate>()
                .HasOne<FormTemplate>()
                .WithMany()
                .HasForeignKey(t => t.PreviousVersionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
