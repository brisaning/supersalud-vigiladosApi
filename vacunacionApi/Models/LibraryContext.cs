using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace vacunacionApi.Models
{
    public partial class LibraryContext : DbContext
    {
        public LibraryContext()
        {
        }

        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Conversation> Conversations { get; set; }
        public virtual DbSet<User> Users { get; set; }

        /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=DESKTOP-1P9TB43;Database=Library;Integrated Security=true");
            }
        }*/

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Modern_Spanish_CI_AS");

            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.ToTable("Conversation");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.BotMessage)
                    .HasMaxLength(2000)
                    .IsUnicode(false)
                    .HasColumnName("BOT_MESSAGE");

                entity.Property(e => e.ConversationCount).HasColumnName("CONVERSATION_COUNT");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATED_DATE");

                entity.Property(e => e.KnowledgeBaseId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("KNOWLEDGE_BASE_ID");

                entity.Property(e => e.QuestionId).HasColumnName("QUESTION_ID");

                entity.Property(e => e.UserId).HasColumnName("USER_ID");

                entity.Property(e => e.UserMesagge)
                    .IsUnicode(false)
                    .HasColumnName("USER_MESAGGE");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Conversations)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK__Conversat__USER___412EB0B6");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Channel)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("CHANNEL");

                entity.Property(e => e.CoversationId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("COVERSATION_ID");

                entity.Property(e => e.CreatedDate)
                    .HasColumnType("datetime")
                    .HasColumnName("CREATED_DATE");

                entity.Property(e => e.UserdId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .HasColumnName("USERD_ID");

                entity.Property(e => e.Writen).HasColumnName("WRITEN");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
