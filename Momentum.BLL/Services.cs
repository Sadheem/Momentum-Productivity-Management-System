using System;
using System.Data;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Momentum.DAL;

namespace Momentum.BLL
{
    public sealed class Services
    {
        private const int CurrentPasswordIterations = 310000;
        private readonly Repository db = new Repository();
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) throw new ArgumentException("Password is required.", nameof(password));
            var salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            using (var derive = new Rfc2898DeriveBytes(password, salt, CurrentPasswordIterations, HashAlgorithmName.SHA256))
                return "PBKDF2-SHA256$" + CurrentPasswordIterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(derive.GetBytes(32));
        }
        public static bool VerifyPassword(string password, string encoded)
        {
            bool needsRehash;
            return VerifyPassword(password, encoded, out needsRehash);
        }
        public static bool VerifyPassword(string password, string encoded, out bool needsRehash)
        {
            needsRehash = false;
            if (password == null) return false;
            var parts = (encoded ?? "").Split('$');
            if (parts.Length != 4) return false;
            bool legacy = parts[0] == "PBKDF2";
            bool current = parts[0] == "PBKDF2-SHA256";
            if (!legacy && !current) return false;
            try
            {
                int rounds;
                if (!int.TryParse(parts[1], out rounds) || rounds < 10000 || rounds > 1000000) return false;
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                if (salt.Length != 16 || expected.Length != 32) return false;

                byte[] actual;
                if (legacy)
                {
                    using (var derive = new Rfc2898DeriveBytes(password, salt, rounds)) actual = derive.GetBytes(32);
                    needsRehash = true;
                }
                else
                {
                    using (var derive = new Rfc2898DeriveBytes(password, salt, rounds, HashAlgorithmName.SHA256)) actual = derive.GetBytes(32);
                    needsRehash = rounds < CurrentPasswordIterations;
                }
                return FixedTimeEquals(actual, expected);
            }
            catch (FormatException) { return false; }
            catch (CryptographicException) { return false; }
            catch (ArgumentException) { return false; }
        }
        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != 32 || right.Length != 32) return false;
            int difference = 0;
            for (int i = 0; i < 32; i++) difference |= left[i] ^ right[i];
            return difference == 0;
        }
        public int Register(string name,string email,string password)
        {
            name=(name??"").Trim();email=(email??"").Trim().ToLowerInvariant();
            if(name.Length<2||name.Length>100)throw new ArgumentException("Enter your full name.");
            if(email.Length>150||!Regex.IsMatch(email,@"^[^\s@]+@[^\s@]+\.[^\s@]+$"))throw new ArgumentException("Enter a valid email address.");
            if(string.IsNullOrEmpty(password)||password.Length<10||password.Length>128)throw new ArgumentException("Password must be between 10 and 128 characters.");
            int id=db.Register(name,email,HashPassword(password));if(id==0)throw new ArgumentException("An account with that email already exists.");return id;
        }
        public DataRow Login(string email,string password)
        {
            var row = db.UserByEmail((email ?? "").Trim().ToLowerInvariant());
            if (row == null) return null;
            string storedHash = Convert.ToString(row["PasswordHash"]);
            bool needsRehash;
            if (!VerifyPassword(password, storedHash, out needsRehash)) return null;
            if (needsRehash)
            {
                try { db.UpgradePasswordHash(Convert.ToInt32(row["UserId"]), storedHash, HashPassword(password)); }
                catch (Exception ex) { System.Diagnostics.Trace.TraceError("Password hash upgrade failed for user {0}: {1}", row["UserId"], ex); }
            }
            return row;
        }
        public DataTable Tasks(int u){return db.Tasks(u);} public DataTable Habits(int u){return db.Habits(u);}
        public int AddTask(int u,string title,string desc,string priority,DateTime? due) { title=(title??"").Trim();if(title.Length<1||title.Length>150)throw new ArgumentException("Task title is required (up to 150 characters).");if(priority!="low"&&priority!="medium"&&priority!="high")throw new ArgumentException("Choose a valid priority.");return db.AddTask(u,null,title,desc,priority,due); }
        public void SetTaskStatus(int u,int id,string status){if(id<1||!(status=="pending"||status=="in-progress"||status=="completed"))throw new ArgumentException("Invalid task update.");db.TaskStatus(u,id,status);}
        public void DeleteTask(int u,int id){if(id<1)throw new ArgumentException("Invalid task.");db.DeleteTask(u,id);}
        public int AddHabit(int u,string name,string description,string frequency,int target) { name=(name??"").Trim();if(name.Length<1||name.Length>150)throw new ArgumentException("Habit name is required.");if(frequency!="daily"&&frequency!="weekly")throw new ArgumentException("Choose daily or weekly frequency.");if(target<1||target>7)throw new ArgumentException("Weekly target must be from 1 to 7.");return db.AddHabit(u,null,name,description,frequency,frequency=="daily"?1:target,DateTime.Today); }
        public bool CompleteHabit(int u,int id){return db.CompleteHabit(u,id,DateTime.Today);}
        public DataTable Goals(int u){return db.Goals(u);} public DataTable Milestones(int u){return db.Milestones(u);} public int AddGoal(int u,string title,string description,DateTime? target){title=(title??"").Trim();if(title.Length<1||title.Length>150)throw new ArgumentException("Goal title is required.");return db.AddGoal(u,title,description,target);} public void AddMilestone(int u,int goalId,string title,DateTime? due){title=(title??"").Trim();if(title.Length<1||title.Length>150)throw new ArgumentException("Milestone title is required.");db.AddMilestone(u,goalId,title,due);} public void CompleteMilestone(int u,int id){db.CompleteMilestone(u,id);}
        public DataRow Reflection(int u){return db.Reflection(u,DateTime.Today);} public DataTable ReflectionHistory(int u){return db.ReflectionHistory(u);} public void SaveReflection(int u,string mood,string text){db.SaveReflection(u,DateTime.Today,mood,text);} public int XpTotal(int u){return db.XpTotal(u);}
        public DataTable Settings(int u){return db.Settings(u);}
        public static string NormalizeTheme(string theme)
        {
            if (string.Equals(theme, "Dark", StringComparison.OrdinalIgnoreCase)) return "Dark";
            if (string.Equals(theme, "Light", StringComparison.OrdinalIgnoreCase)) return "Light";
            throw new ArgumentException("Choose either the Dark or Light theme.", nameof(theme));
        }
        public void SaveSettings(int u,string theme,bool email,bool browser,bool reminders){db.SaveSettings(u,NormalizeTheme(theme),email,browser,reminders);} public DataTable Achievements(int u){return db.Achievements(u);} public DataTable AchievementCatalog(int u){return db.AchievementCatalog(u);} public DataTable WeeklyStats(int u){return db.WeeklyStats(u);} public DataTable MonthlyStats(int u,DateTime start,DateTime end){if(end<=start||end-start>TimeSpan.FromDays(32))throw new ArgumentException("Choose a valid month range.");return db.MonthlyStats(u,start,end);}
        public DataTable CalendarTasks(int u,DateTime start,DateTime end){return db.CalendarTasks(u,start,end);}
    }
}
