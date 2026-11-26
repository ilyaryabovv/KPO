using FitnessCenter.Api.Auth;

namespace FitnessCenter.Api.Data;

public static class DemoData
{
    public const string MorningYogaId = "morning-yoga";
    public const string Password = "demo123";
    public const string ClientRole = "client";

    public static IReadOnlyList<WorkoutDocument> Workouts()
    {
        return
        [
            Workout("yoga", "Утренняя йога", "Спокойное занятие на гибкость и дыхание для начинающих.", "Анна Соколова", "Зал 1", 60),
            Workout("strength", "Силовая тренировка", "Базовые упражнения со свободными весами.", "Игорь Павлов", "Зал 2", 55),
            Workout("stretch", "Растяжка", "Восстановление после силовой нагрузки.", "Мария Лебедева", "Зал 1", 45),
        ];
    }

    public static IReadOnlyList<SlotDocument> Slots()
    {
        return
        [
            Slot(MorningYogaId, "yoga", "27.11.2026", "09:00", 2),
            Slot("evening-strength", "strength", "28.11.2026", "18:30", 10),
            Slot("saturday-stretch", "stretch", "29.11.2026", "11:00", 6),
        ];
    }

    public static IReadOnlyList<UserDocument> Users()
    {
        return
        [
            User("client-anna", "Анна Котова", "anna@fitness.local"),
            User("client-peter", "Пётр Орлов", "peter@fitness.local"),
            User("client-ira", "Ирина Седова", "ira@fitness.local"),
        ];
    }

    private static WorkoutDocument Workout(
        string id,
        string title,
        string description,
        string trainer,
        string hall,
        int duration)
    {
        return new WorkoutDocument
        {
            Id = id,
            Title = title,
            Description = description,
            Trainer = trainer,
            Hall = hall,
            DurationMinutes = duration,
        };
    }

    private static SlotDocument Slot(string id, string workoutId, string date, string time, int capacity)
    {
        return new SlotDocument
        {
            Id = id,
            WorkoutId = workoutId,
            Date = date,
            Time = time,
            Capacity = capacity,
            FreeSeats = capacity,
        };
    }

    private static UserDocument User(string id, string name, string email)
    {
        return new UserDocument
        {
            Id = id,
            Name = name,
            Email = email,
            PasswordHash = PasswordHash.Hash(Password),
            Role = ClientRole,
        };
    }
}
