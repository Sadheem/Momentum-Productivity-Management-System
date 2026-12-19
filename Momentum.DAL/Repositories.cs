using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Momentum.DAL
{
    public sealed class Repository
    {
        public DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var c = Db.Open()) using (var cmd = new SqlCommand(sql, c)) { if (parameters != null) cmd.Parameters.AddRange(parameters); var t = new DataTable(); using (var da = new SqlDataAdapter(cmd)) da.Fill(t); return t; }
        }
        public object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var c = Db.Open()) using (var cmd = new SqlCommand(sql, c)) { if (parameters != null) cmd.Parameters.AddRange(parameters); return cmd.ExecuteScalar(); }
        }
        public int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var c = Db.Open()) using (var cmd = new SqlCommand(sql, c)) { if (parameters != null) cmd.Parameters.AddRange(parameters); return cmd.ExecuteNonQuery(); }
        }
        public int Register(string name, string email, string hash)
        {
            using (var c = Db.Open()) using (var tx = c.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    const string sql = "IF EXISTS(SELECT 1 FROM dbo.Users WITH(UPDLOCK,HOLDLOCK) WHERE Email=@e) SELECT 0 ELSE BEGIN INSERT dbo.Users(FullName,Email,PasswordHash,CreatedAt,IsActive) VALUES(@n,@e,@p,SYSUTCDATETIME(),1); DECLARE @id int=SCOPE_IDENTITY(); INSERT dbo.UserSettings(UserId,Theme,EmailNotifications,BrowserNotifications,ReminderNotifications,CreatedAt,UpdatedAt) VALUES(@id,'Dark',1,0,1,SYSUTCDATETIME(),SYSUTCDATETIME()); SELECT @id END";
                    using (var q = new SqlCommand(sql, c, tx))
                    {
                        q.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = name;
                        q.Parameters.Add("@e", SqlDbType.NVarChar, 150).Value = email;
                        q.Parameters.Add("@p", SqlDbType.NVarChar, 255).Value = hash;
                        var result = Convert.ToInt32(q.ExecuteScalar());
                        tx.Commit();
                        return result;
                    }
                }
                catch
                {
                    if (tx.Connection != null)
                    {
                        try { tx.Rollback(); }
                        catch { /* Preserve the original SQL error; a broken connection rolls back when disposed. */ }
                    }
                    throw;
                }
            }
        }
        public DataRow UserByEmail(string email) { var t = Query("SELECT UserId,FullName,Email,PasswordHash FROM dbo.Users WHERE Email=@e AND IsActive=1", new SqlParameter("@e", SqlDbType.NVarChar, 150) { Value = email }); return t.Rows.Count == 0 ? null : t.Rows[0]; }
        public int UpgradePasswordHash(int userId, string oldHash, string newHash)
        {
            return Execute("UPDATE dbo.Users SET PasswordHash=@newHash WHERE UserId=@userId AND PasswordHash=@oldHash",
                new SqlParameter("@newHash", SqlDbType.NVarChar, 255) { Value = newHash },
                new SqlParameter("@userId", SqlDbType.Int) { Value = userId },
                new SqlParameter("@oldHash", SqlDbType.NVarChar, 255) { Value = oldHash });
        }
        public DataTable Tasks(int userId) { return Query("SELECT t.TaskId,t.Title,t.Tasks_Description,t.Tasks_Priority,t.Tasks_Status,t.DueDate,t.CreatedAt,t.UpdatedAt,t.CompletedAt,c.CategoryName FROM dbo.Tasks t LEFT JOIN dbo.Categories c ON c.CategoryId=t.CategoryId AND c.UserId=t.UserId WHERE t.UserId=@u ORDER BY CASE WHEN t.Tasks_Status='completed' THEN 1 ELSE 0 END,t.DueDate", new SqlParameter("@u", userId)); }
        public int AddTask(int u,int? cat,string title,string desc,string pri,DateTime? due) { return Convert.ToInt32(Scalar("INSERT dbo.Tasks(UserId,CategoryId,Title,Tasks_Description,Tasks_Priority,Tasks_Status,DueDate,CreatedAt,UpdatedAt) VALUES(@u,@c,@t,@d,@p,'pending',@due,SYSUTCDATETIME(),SYSUTCDATETIME()); SELECT SCOPE_IDENTITY()", P("@u",u), P("@c",(object)cat??DBNull.Value), P("@t",title),P("@d",(object)desc??DBNull.Value),P("@p",pri),P("@due",(object)due??DBNull.Value))); }
        public void TaskStatus(int u,int id,string status) { using(var c=Db.Open())using(var tx=c.BeginTransaction(IsolationLevel.Serializable)){try{using(var q=new SqlCommand("DECLARE @was nvarchar(20); SELECT @was=Tasks_Status FROM dbo.Tasks WITH(UPDLOCK,HOLDLOCK) WHERE UserId=@u AND TaskId=@id; IF @was IS NOT NULL BEGIN UPDATE dbo.Tasks SET Tasks_Status=@s,CompletedAt=CASE WHEN @s='completed' THEN COALESCE(CompletedAt,SYSUTCDATETIME()) ELSE NULL END,UpdatedAt=SYSUTCDATETIME() WHERE UserId=@u AND TaskId=@id; IF @s='completed' AND @was<>'completed' AND NOT EXISTS(SELECT 1 FROM dbo.XPTransactions WITH(UPDLOCK,HOLDLOCK) WHERE UserId=@u AND SourceType='Task' AND SourceId=@id) INSERT dbo.XPTransactions(UserId,SourceType,SourceId,XPAmount,Description,CreatedAt) VALUES(@u,'Task',@id,10,'Task completed',SYSUTCDATETIME()); END",c,tx)){q.Parameters.Add("@u",SqlDbType.Int).Value=u;q.Parameters.Add("@id",SqlDbType.Int).Value=id;q.Parameters.Add("@s",SqlDbType.NVarChar,20).Value=status;q.ExecuteNonQuery();}tx.Commit();}catch{tx.Rollback();throw;}} }
        public void DeleteTask(int u,int id) { using(var c=Db.Open())using(var tx=c.BeginTransaction(IsolationLevel.Serializable)){try{using(var q=new SqlCommand("DECLARE @owned int; SELECT @owned=TaskId FROM dbo.Tasks WITH(UPDLOCK,HOLDLOCK) WHERE UserId=@u AND TaskId=@id; IF @owned IS NOT NULL BEGIN DELETE FROM dbo.TaskComments WHERE UserId=@u AND TaskId=@id; DELETE FROM dbo.TaskAttachments WHERE TaskId=@id; DELETE FROM dbo.Reminders WHERE UserId=@u AND TaskId=@id; DELETE FROM dbo.Notifications WHERE UserId=@u AND RelatedTaskId=@id; DELETE FROM dbo.GoalTasks WHERE TaskId=@id; DELETE FROM dbo.Tasks WHERE UserId=@u AND TaskId=@id; END",c,tx)){q.Parameters.Add("@u",SqlDbType.Int).Value=u;q.Parameters.Add("@id",SqlDbType.Int).Value=id;q.ExecuteNonQuery();}tx.Commit();}catch{tx.Rollback();throw;}} }
        public DataTable Habits(int u) { return Query("SELECT h.HabitId,h.HabitName,h.HabitDescription,h.FrequencyType,h.TargetCount,h.StartDate,h.EndDate,ISNULL(p.IsCompleted,0) IsCompleted,p.ProgressDate FROM dbo.Habits h LEFT JOIN dbo.HabitProgress p ON p.HabitId=h.HabitId AND p.ProgressDate=CONVERT(date,GETDATE()) WHERE h.UserId=@u AND h.IsActive=1 ORDER BY h.HabitName",P("@u",u)); }
        public int AddHabit(int u,int? cat,string name,string desc,string frequency,int target,DateTime start) { return Convert.ToInt32(Scalar("INSERT dbo.Habits(UserId,CategoryId,HabitName,HabitDescription,HabitPriority,FrequencyType,FrequencyInterval,StartDate,TargetCount,IsActive,CreatedAt,UpdatedAt) VALUES(@u,@c,@n,@d,'medium',@f,1,@s,@t,1,SYSUTCDATETIME(),SYSUTCDATETIME()); SELECT SCOPE_IDENTITY()",P("@u",u),P("@c",(object)cat??DBNull.Value),P("@n",name),P("@d",(object)desc??DBNull.Value),P("@f",frequency),P("@s",start.Date),P("@t",target))); }
        public bool CompleteHabit(int u,int id,DateTime day) { using(var c=Db.Open()) using(var tx=c.BeginTransaction(IsolationLevel.Serializable)) { try { int changed; using(var q=new SqlCommand("IF EXISTS(SELECT 1 FROM dbo.Habits WHERE UserId=@u AND HabitId=@h AND IsActive=1 AND StartDate<=@d AND (EndDate IS NULL OR EndDate>=@d)) AND NOT EXISTS(SELECT 1 FROM dbo.HabitProgress WHERE HabitId=@h AND ProgressDate=@d AND IsCompleted=1) BEGIN IF EXISTS(SELECT 1 FROM dbo.HabitProgress WHERE HabitId=@h AND ProgressDate=@d) UPDATE dbo.HabitProgress SET IsCompleted=1,CompletedCount=CASE WHEN CompletedCount<1 THEN 1 ELSE CompletedCount END,CompletedAt=SYSUTCDATETIME(),UpdatedAt=SYSUTCDATETIME() WHERE HabitId=@h AND ProgressDate=@d ELSE INSERT dbo.HabitProgress(HabitId,ProgressDate,CompletedCount,IsCompleted,CompletedAt,CreatedAt,UpdatedAt) VALUES(@h,@d,1,1,SYSUTCDATETIME(),SYSUTCDATETIME(),SYSUTCDATETIME()); SELECT 1 END ELSE SELECT 0",c,tx)) { q.Parameters.Add("@u",SqlDbType.Int).Value=u;q.Parameters.Add("@h",SqlDbType.Int).Value=id;q.Parameters.Add("@d",SqlDbType.Date).Value=day.Date;changed=Convert.ToInt32(q.ExecuteScalar()); } if(changed>0){using(var q=new SqlCommand("DECLARE @pid int=(SELECT HabitProgressId FROM dbo.HabitProgress WHERE HabitId=@h AND ProgressDate=@d); IF NOT EXISTS(SELECT 1 FROM dbo.XPTransactions WITH(UPDLOCK,HOLDLOCK) WHERE UserId=@u AND SourceType='Habit' AND SourceId=@pid) INSERT dbo.XPTransactions(UserId,SourceType,SourceId,XPAmount,Description,CreatedAt) VALUES(@u,'Habit',@pid,5,'Habit completed',SYSUTCDATETIME())",c,tx)){q.Parameters.Add("@u",SqlDbType.Int).Value=u;q.Parameters.Add("@h",SqlDbType.Int).Value=id;q.Parameters.Add("@d",SqlDbType.Date).Value=day.Date;q.ExecuteNonQuery();}} tx.Commit();return changed>0; } catch {tx.Rollback();throw;} } }
        public DataTable Goals(int u){return Query("SELECT g.GoalId,g.Title,g.Description,g.StartDate,g.TargetDate,g.Status,g.TargetValue,g.CurrentValue,(SELECT COUNT(*) FROM dbo.Milestones m WHERE m.GoalId=g.GoalId AND m.IsCompleted=1) Done,(SELECT COUNT(*) FROM dbo.Milestones m WHERE m.GoalId=g.GoalId) Total FROM dbo.Goals g WHERE g.UserId=@u ORDER BY CASE WHEN g.Status='completed' THEN 1 ELSE 0 END,g.TargetDate",P("@u",u));}
        public DataTable Milestones(int u){return Query("SELECT m.MilestoneId,m.GoalId,m.Title,m.TargetDate,m.IsCompleted,g.Title GoalTitle FROM dbo.Milestones m JOIN dbo.Goals g ON g.GoalId=m.GoalId WHERE g.UserId=@u ORDER BY m.IsCompleted,m.TargetDate",P("@u",u));}
        public int AddGoal(int u,string title,string description,DateTime? target){return Convert.ToInt32(Scalar("INSERT dbo.Goals(UserId,Title,Description,StartDate,TargetDate,CurrentValue,Status,CreatedAt) VALUES(@u,@t,@d,CONVERT(date,GETDATE()),@date,0,'active',SYSUTCDATETIME()); SELECT SCOPE_IDENTITY()",P("@u",u),P("@t",title),P("@d",(object)description??DBNull.Value),P("@date",(object)target??DBNull.Value)));}
        public void AddMilestone(int u,int goalId,string title,DateTime? due){Execute("INSERT dbo.Milestones(GoalId,Title,TargetDate,IsCompleted,CreatedAt) SELECT GoalId,@t,@d,0,SYSUTCDATETIME() FROM dbo.Goals WHERE UserId=@u AND GoalId=@g AND LOWER(Status)='active'",P("@t",title),P("@d",(object)due??DBNull.Value),P("@u",u),P("@g",goalId));}
        public void CompleteMilestone(int u,int milestoneId){using(var c=Db.Open())using(var tx=c.BeginTransaction()){try{using(var q=new SqlCommand("UPDATE m SET IsCompleted=1,CompletedAt=COALESCE(CompletedAt,SYSUTCDATETIME()),UpdatedAt=SYSUTCDATETIME() FROM dbo.Milestones m JOIN dbo.Goals g ON g.GoalId=m.GoalId WHERE g.UserId=@u AND m.MilestoneId=@id AND m.IsCompleted=0; IF @@ROWCOUNT=1 BEGIN DECLARE @goal int; SELECT @goal=m.GoalId FROM dbo.Milestones m WHERE m.MilestoneId=@id; IF NOT EXISTS(SELECT 1 FROM dbo.XPTransactions WITH(UPDLOCK,HOLDLOCK) WHERE UserId=@u AND SourceType='Bonus' AND SourceId=-@id) INSERT dbo.XPTransactions(UserId,SourceType,SourceId,XPAmount,Description,CreatedAt) VALUES(@u,'Bonus',-@id,20,'Milestone completed',SYSUTCDATETIME()); IF NOT EXISTS(SELECT 1 FROM dbo.Milestones WHERE GoalId=@goal AND IsCompleted=0) UPDATE dbo.Goals SET Status='completed',UpdatedAt=SYSUTCDATETIME() WHERE GoalId=@goal AND UserId=@u; END",c,tx)){q.Parameters.Add("@u",SqlDbType.Int).Value=u;q.Parameters.Add("@id",SqlDbType.Int).Value=milestoneId;q.ExecuteNonQuery();}tx.Commit();}catch{tx.Rollback();throw;}}}
        public DataRow Reflection(int u,DateTime day){var t=Query("SELECT ReflectionId,Mood,ReflectionText FROM dbo.DailyReflections WHERE UserId=@u AND ReflectionDate=@d",P("@u",u),P("@d",day.Date));return t.Rows.Count==0?null:t.Rows[0];}
        public void SaveReflection(int u,DateTime day,string mood,string body){Execute("IF EXISTS(SELECT 1 FROM dbo.DailyReflections WHERE UserId=@u AND ReflectionDate=@d) UPDATE dbo.DailyReflections SET Mood=@m,ReflectionText=@b,UpdatedAt=SYSUTCDATETIME() WHERE UserId=@u AND ReflectionDate=@d ELSE INSERT dbo.DailyReflections(UserId,ReflectionDate,Mood,ReflectionText,CreatedAt) VALUES(@u,@d,@m,@b,SYSUTCDATETIME())",P("@u",u),P("@d",day.Date),P("@m",(object)mood??DBNull.Value),P("@b",(object)body??DBNull.Value));}
        public DataTable ReflectionHistory(int u){return Query("SELECT ReflectionDate,Mood,ReflectionText FROM dbo.DailyReflections WHERE UserId=@u ORDER BY ReflectionDate DESC",P("@u",u));}
        public int XpTotal(int u){return Convert.ToInt32(Scalar("SELECT ISNULL(SUM(XPAmount),0) FROM dbo.XPTransactions WHERE UserId=@u",P("@u",u)));}
        public DataTable Settings(int u){return Query("SELECT Theme,EmailNotifications,BrowserNotifications,ReminderNotifications FROM dbo.UserSettings WHERE UserId=@u",P("@u",u));}
        public void SaveSettings(int u,string theme,bool email,bool browser,bool reminders){if(theme!="Dark"&&theme!="Light")throw new ArgumentException("Theme must be Dark or Light.",nameof(theme));Execute("UPDATE dbo.UserSettings SET Theme=@t,EmailNotifications=@e,BrowserNotifications=@b,ReminderNotifications=@r,UpdatedAt=SYSUTCDATETIME() WHERE UserId=@u",P("@t",theme),P("@e",email),P("@b",browser),P("@r",reminders),P("@u",u));}
        public DataTable Achievements(int u){return Query("SELECT a.Title,a.Description,a.Icon,ua.UnlockedAt FROM dbo.UserAchievements ua JOIN dbo.Achievements a ON a.AchievementId=ua.AchievementId WHERE ua.UserId=@u ORDER BY ua.UnlockedAt DESC",P("@u",u));}
        public DataTable WeeklyStats(int u){return Query(";WITH d AS (SELECT CAST(DATEADD(day,-v.n,CONVERT(date,GETDATE())) AS date) DayDate FROM (VALUES(0),(1),(2),(3),(4),(5),(6)) v(n)) SELECT d.DayDate, (SELECT COUNT(*) FROM dbo.Tasks t WHERE t.UserId=@u AND CONVERT(date,t.CompletedAt)=d.DayDate) TasksDone, (SELECT COUNT(*) FROM dbo.HabitProgress hp JOIN dbo.Habits h ON h.HabitId=hp.HabitId WHERE h.UserId=@u AND hp.ProgressDate=d.DayDate AND hp.IsCompleted=1) HabitsDone FROM d ORDER BY d.DayDate",P("@u",u));}
        public DataTable MonthlyStats(int u,DateTime start,DateTime end){return Query(";WITH dates AS (SELECT CONVERT(date,@s) DayDate UNION ALL SELECT DATEADD(day,1,DayDate) FROM dates WHERE DATEADD(day,1,DayDate)<CONVERT(date,@e)) SELECT d.DayDate,(SELECT COUNT(*) FROM dbo.Tasks t WHERE t.UserId=@u AND t.CompletedAt>=d.DayDate AND t.CompletedAt<DATEADD(day,1,d.DayDate)) TasksDone,(SELECT COUNT(*) FROM dbo.HabitProgress hp JOIN dbo.Habits h ON h.HabitId=hp.HabitId WHERE h.UserId=@u AND hp.ProgressDate=d.DayDate AND hp.IsCompleted=1) HabitsDone FROM dates d ORDER BY d.DayDate OPTION(MAXRECURSION 31)",P("@u",u),P("@s",start.Date),P("@e",end.Date));}
        public DataTable AchievementCatalog(int u){return Query("SELECT a.AchievementId,a.Title,a.Description,a.Icon,a.AchievementType,a.RequirementValue,a.XPReward,ua.UnlockedAt,CASE WHEN LOWER(a.AchievementType) IN('task','tasks','taskscompleted','taskcompletion') THEN (SELECT COUNT(*) FROM dbo.Tasks t WHERE t.UserId=@u AND t.Tasks_Status='completed') WHEN LOWER(a.AchievementType) IN('habit','habits','habitcompletions','habitcompletion') THEN (SELECT COUNT(*) FROM dbo.HabitProgress hp JOIN dbo.Habits h ON h.HabitId=hp.HabitId WHERE h.UserId=@u AND hp.IsCompleted=1) WHEN LOWER(a.AchievementType) IN('xp','experience','experiencepoints') THEN (SELECT ISNULL(SUM(x.XPAmount),0) FROM dbo.XPTransactions x WHERE x.UserId=@u) ELSE 0 END CurrentProgress FROM dbo.Achievements a LEFT JOIN dbo.UserAchievements ua ON ua.AchievementId=a.AchievementId AND ua.UserId=@u WHERE a.IsActive=1 ORDER BY CASE WHEN ua.UnlockedAt IS NULL THEN 1 ELSE 0 END,a.RequirementValue,a.Title",P("@u",u));}
        public DataTable CalendarTasks(int u,DateTime start,DateTime end){return Query("SELECT TaskId,Title,Tasks_Status,Tasks_Priority,DueDate FROM dbo.Tasks WHERE UserId=@u AND DueDate>=@s AND DueDate<@e ORDER BY DueDate",P("@u",u),P("@s",start),P("@e",end));}
        public static SqlParameter P(string n,object v) { return new SqlParameter(n,v??DBNull.Value); }
    }
}
