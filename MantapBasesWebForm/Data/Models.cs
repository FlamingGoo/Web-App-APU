using System;

namespace MantapBasesWebForm
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string School { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public AppUser()
        {
            Username = "";
            Email = "";
            FullName = "";
            PasswordHash = "";
            Role = "pupil";
        }

        public static AppUser FromRecord(System.Data.IDataRecord r)
        {
            return new AppUser
            {
                Id = r.Int("Id"),
                Username = r.StrOrEmpty("Username"),
                Email = r.StrOrEmpty("Email"),
                FullName = r.StrOrEmpty("FullName"),
                School = r.Str("School"),
                PasswordHash = r.StrOrEmpty("PasswordHash"),
                Role = r.StrOrEmpty("Role"),
                CreatedAt = r.Date("CreatedAt")
            };
        }

        public static AppUser FindById(int id)
        {
            return Db.QueryOne("SELECT * FROM Users WHERE Id = @p0", FromRecord, id);
        }

        public static AppUser FindByLogin(string usernameOrEmail)
        {
            return Db.QueryOne("SELECT TOP 1 * FROM Users WHERE Username = @p0 OR Email = @p0", FromRecord, usernameOrEmail);
        }
    }

    public class Topic
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BadgeLabel { get; set; }
        public string BadgeClass { get; set; }
        public int? BaseNumber { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }

        public Topic()
        {
            Name = "";
            BadgeLabel = "";
            BadgeClass = "badge-base2";
            IsActive = true;
        }

        public static Topic FromRecord(System.Data.IDataRecord r)
        {
            return new Topic
            {
                Id = r.Int("Id"),
                Name = r.StrOrEmpty("Name"),
                BadgeLabel = r.StrOrEmpty("BadgeLabel"),
                BadgeClass = r.StrOrEmpty("BadgeClass"),
                BaseNumber = r.IntOrNull("BaseNumber"),
                SortOrder = r.Int("SortOrder"),
                IsActive = r.Bool("IsActive")
            };
        }

        public static Topic FindById(int id)
        {
            return Db.QueryOne("SELECT * FROM Topics WHERE Id = @p0", FromRecord, id);
        }
    }

    public class Question
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int TopicId { get; set; }
        public string QuestionText { get; set; }
        public string CorrectAnswer { get; set; }
        public string Difficulty { get; set; }
        public string CommonMistake { get; set; }
        public bool IsActive { get; set; }

        public Question()
        {
            Code = "";
            QuestionText = "";
            CorrectAnswer = "";
            Difficulty = "Easy";
            IsActive = true;
        }

        public static Question FromRecord(System.Data.IDataRecord r)
        {
            return new Question
            {
                Id = r.Int("Id"),
                Code = r.StrOrEmpty("Code"),
                TopicId = r.Int("TopicId"),
                QuestionText = r.StrOrEmpty("QuestionText"),
                CorrectAnswer = r.StrOrEmpty("CorrectAnswer"),
                Difficulty = r.StrOrEmpty("Difficulty"),
                CommonMistake = r.Str("CommonMistake"),
                IsActive = r.Bool("IsActive")
            };
        }

        public static Question FindById(int id)
        {
            return Db.QueryOne("SELECT * FROM Questions WHERE Id = @p0", FromRecord, id);
        }
    }
}
