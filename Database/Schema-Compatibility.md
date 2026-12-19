# Existing database schema compatibility

Source inspected: `MomentumDB_Schema.sqll` supplied by the user. The file declares `MomentumDB` and 24 dbo tables. It was inspected as text only and was **not executed**. Direct read-only connection to `localhost\SQLEXPRESS` could not be established, so this inventory describes the supplied script and should be compared with the live database before production use.

## Tables and columns

The following column inventory was extracted from the 24 `CREATE TABLE` definitions. `*` marks the identity primary key.

| Table | Columns (schema spelling preserved) |
|---|---|
| Achievements | AchievementId*; Title; Description; Icon; AchievementType; RequirementValue; XPReward; IsActive; CreatedAt |
| Categories | CategoryId*; UserId; CategoryName; Category_Description; CreatedAt |
| DailyReflections | ReflectionId*; UserId; ReflectionDate; Mood; ReflectionText; CreatedAt; UpdatedAt |
| GoalHabits | GoalHabitId*; GoalId; HabitId; CreatedAt |
| Goals | GoalId*; UserId; Title; Description; StartDate; TargetDate; TargetValue; CurrentValue; Status; CreatedAt; UpdatedAt |
| GoalTasks | GoalTaskId*; GoalId; TaskId; CreatedAt |
| HabitAttachments | AttachmentId*; HabitId; UserId; FileName; FilePath; FileType; FileSize; UploadedAt |
| HabitComments | CommentId*; HabitId; UserId; CommentText; CreatedAt; UpdatedAt |
| HabitDays | HabitDayId*; HabitId; DayOfWeek |
| HabitProgress | HabitProgressId*; HabitId; ProgressDate; CompletedCount; IsCompleted; Notes; CompletedAt; CreatedAt; UpdatedAt |
| Habits | HabitId*; UserId; CategoryId; HabitName; HabitDescription; HabitPriority; FrequencyType; FrequencyInterval; StartDate; EndDate; TargetCount; IsActive; CreatedAt; UpdatedAt |
| Milestones | MilestoneId*; GoalId; Title; Description; TargetDate; IsCompleted; CompletedAt; CreatedAt; UpdatedAt |
| Notifications | NotificationId*; UserId; Title; Message; NotificationType; RelatedTaskId; RelatedHabitId; IsRead; CreatedAt; ReadAt |
| PushSubscriptions | PushSubscriptionId*; UserId; Endpoint; P256dhKey; AuthKey; IsActive; CreatedAt; UpdatedAt |
| RecurrenceDays | RecurrenceDayId*; SeriesId; RD_DayOfWeek |
| Reminders | ReminderId*; UserId; TaskId; HabitId; ReminderDateTime; IsSent; IsActive; CreatedAt |
| TaskAttachments | AttachmentId*; TaskId; FileName; FilePath; FileType; FileSize; UploadedAt |
| TaskComments | CommentId*; TaskId; UserId; CommentText; CreatedAt; UpdatedAt |
| TaskRecurrenceSeries | SeriesId*; UserId; CategoryId; Title; Series_Description; Series_Priority; RecurrenceType; RecurrenceInterval; StartDate; EndDate; NextOccurrenceDate; IsActive; CreatedAt |
| Tasks | TaskId*; UserId; CategoryId; Title; Tasks_Description; Tasks_Priority; Tasks_Status; DueDate; CreatedAt; UpdatedAt; CompletedAt |
| UserAchievements | UserAchievementId*; UserId; AchievementId; UnlockedAt |
| Users | UserId*; FullName; Email; PasswordHash; CreatedAt; IsActive |
| UserSettings | SettingId*; UserId; Theme; EmailNotifications; BrowserNotifications; ReminderNotifications; CreatedAt; UpdatedAt |
| XPTransactions | XPTransactionId*; UserId; SourceType; SourceId; XPAmount; Description; CreatedAt |

All IDs above are `int IDENTITY(1,1)`. Other types, nullability, defaults, and full constraint definitions are preserved in the user's source schema file; this summary intentionally does not replace it.

See [Schema-Columns.csv](Schema-Columns.csv) for every column's SQL type, nullability, and identity/default metadata.
The exact names and definitions of all 35 foreign keys, 15 unique constraints, and 45 column defaults are in [Schema-ForeignKeys.csv](Schema-ForeignKeys.csv), [Schema-UniqueKeys.csv](Schema-UniqueKeys.csv), and [Schema-Defaults.csv](Schema-Defaults.csv).

## Foreign keys

- Categories.UserId → Users.UserId
- DailyReflections.UserId → Users.UserId
- GoalHabits.GoalId → Goals.GoalId; GoalHabits.HabitId → Habits.HabitId
- Goals.UserId → Users.UserId
- GoalTasks.GoalId → Goals.GoalId; GoalTasks.TaskId → Tasks.TaskId
- HabitAttachments.UserId → Users.UserId; (UserId,HabitId) → Habits(UserId,HabitId)
- HabitComments.UserId → Users.UserId; (UserId,HabitId) → Habits(UserId,HabitId)
- HabitDays.HabitId → Habits.HabitId
- HabitProgress.HabitId → Habits.HabitId
- Habits.UserId → Users.UserId; (UserId,CategoryId) → Categories(UserId,CategoryId)
- Milestones.GoalId → Goals.GoalId
- Notifications.UserId → Users.UserId; (UserId,RelatedTaskId) → Tasks(UserId,TaskId); (UserId,RelatedHabitId) → Habits(UserId,HabitId)
- PushSubscriptions.UserId → Users.UserId
- RecurrenceDays.SeriesId → TaskRecurrenceSeries.SeriesId
- Reminders.UserId → Users.UserId; (UserId,TaskId) → Tasks(UserId,TaskId); (UserId,HabitId) → Habits(UserId,HabitId)
- TaskAttachments.TaskId → Tasks.TaskId
- TaskComments.UserId → Users.UserId; (UserId,TaskId) → Tasks(UserId,TaskId)
- TaskRecurrenceSeries.UserId → Users.UserId; (UserId,CategoryId) → Categories(UserId,CategoryId)
- Tasks.UserId → Users.UserId; (UserId,CategoryId) → Categories(UserId,CategoryId)
- UserAchievements.UserId → Users.UserId; UserAchievements.AchievementId → Achievements.AchievementId
- UserSettings.UserId → Users.UserId
- XPTransactions.UserId → Users.UserId

## Relevant uniqueness constraints

- Users.Email; Categories(UserId,CategoryId); Categories(UserId,CategoryName)
- DailyReflections(UserId,ReflectionDate)
- GoalHabits(GoalId,HabitId); GoalTasks(GoalId,TaskId)
- HabitDays(HabitId,DayOfWeek); HabitProgress(HabitId,ProgressDate)
- Habits(UserId,HabitId); Tasks(UserId,TaskId)
- PushSubscriptions.Endpoint; RecurrenceDays(SeriesId,RD_DayOfWeek)
- UserAchievements(UserId,AchievementId); UserSettings.UserId
- XPTransactions(UserId,SourceType,SourceId)

The source contains no table `CHECK` constraints. Its `WITH CHECK` clauses validate the foreign keys and are not check constraints.

## Compatibility decisions

- Application queries use the table and column names exactly as declared, including `Category_Description`, `Tasks_Description`, `Tasks_Priority`, and `Tasks_Status`.
- No schema migration is required for the subset currently implemented. No migration SQL is supplied because the missing capabilities identified above require deliberate additive design and live-schema confirmation first.
- The application never executes the supplied schema file and contains no `CREATE DATABASE`, `DROP`, `TRUNCATE`, or table-recreation logic.
