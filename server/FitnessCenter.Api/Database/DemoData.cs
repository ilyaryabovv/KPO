using FitnessCenter.Api.Database.Models;
using FitnessCenter.Api.Infrastructure;

namespace FitnessCenter.Api.Database;

public static class DemoData
{
    public const string MorningYogaId = "morning-yoga";
    public const string Password = "demo123";
    public const string ClientRole = "client";
    public const string StaffRole = "staff";
    public const string TrainerRole = "trainer";

    public static IReadOnlyList<TrainerDocument> Trainers()
    {
        return
        [
            Trainer(
                "trainer-anna",
                "Анна Соколова",
                "Йога и дыхательные практики",
                "Ведёт утренние группы уже 8 лет. Любит тихий зал и работу с новичками.",
                "/images/trainer-anna.jpg"),
            Trainer(
                "trainer-igor",
                "Игорь Павлов",
                "Силовые тренировки",
                "Тренер по базовым движениям со свободными весами. Следит за техникой, а не за рекордами.",
                "/images/trainer-igor.jpg"),
            Trainer(
                "trainer-maria",
                "Мария Лебедева",
                "Мобильность и восстановление",
                "Помогает снять нагрузку после силовых дней. Занятия спокойные, без гонки за амплитудой.",
                "/images/trainer-maria.jpg"),
        ];
    }

    public static IReadOnlyList<DirectionDocument> Directions()
    {
        return
        [
            Direction(
                "yoga",
                "Йога",
                "Гибкость, дыхание и спокойный темп. Подходит, если хотите начать мягко.",
                "Для начинающих и тех, кто возвращается после перерыва",
                "Удобная одежда, коврик есть в зале",
                "/images/direction-yoga.jpg"),
            Direction(
                "strength",
                "Сила",
                "Базовые упражнения со свободными весами. Для тех, кто хочет чувствовать опору в теле.",
                "Тем, кто уже знаком с базовыми движениями",
                "Кроссовки, вода, полотенце",
                "/images/direction-strength.jpg"),
            Direction(
                "stretch",
                "Растяжка",
                "Восстановление после нагрузки. Меньше силы, больше свободы в суставах.",
                "Для любого уровня, если нет острой боли",
                "Удобная одежда, коврик",
                "/images/direction-stretch.jpg"),
        ];
    }

    public static IReadOnlyList<WorkoutDocument> Workouts()
    {
        return
        [
            Workout(
                "yoga",
                "Утренняя йога",
                "Спокойное занятие на гибкость и дыхание. Разбираем простые асаны без акробатики.",
                "trainer-anna",
                "Анна Соколова",
                "yoga",
                "Зал 1",
                60,
                "Лёгкий",
                "Для начинающих и тех, кто возвращается после перерыва",
                "Удобная одежда, коврик есть в зале",
                "/images/direction-yoga.jpg"),
            Workout(
                "strength",
                "Силовая тренировка",
                "Приседания, тяги и жимы с контролем техники. Вес подбираем под вас.",
                "trainer-igor",
                "Игорь Павлов",
                "strength",
                "Зал 2",
                55,
                "Средний",
                "Тем, кто уже знаком с базовыми движениями",
                "Кроссовки, вода, полотенце",
                "/images/direction-strength.jpg"),
            Workout(
                "stretch",
                "Растяжка",
                "Мягкая работа с тазом, спиной и плечами. Подходит после силового дня.",
                "trainer-maria",
                "Мария Лебедева",
                "stretch",
                "Зал 1",
                45,
                "Лёгкий",
                "Для любого уровня, если нет острой боли",
                "Удобная одежда, коврик",
                "/images/direction-stretch.jpg"),
        ];
    }

    public static IReadOnlyList<SlotDocument> Slots()
    {
        var today = DateTime.Today;
        string Day(int offset) => today.AddDays(offset).ToString("dd.MM.yyyy");

        return
        [
            Slot(MorningYogaId, "yoga", Day(-4), "09:00", 2),
            Slot("evening-strength", "strength", Day(-3), "18:30", 10),
            Slot("saturday-stretch", "stretch", Day(-2), "11:00", 6),
            Slot("today-yoga", "yoga", Day(0), "10:00", 8),
            Slot("today-strength", "strength", Day(0), "19:00", 10),
            Slot("tomorrow-stretch", "stretch", Day(1), "11:00", 6),
            Slot("midweek-yoga", "yoga", Day(2), "09:00", 8),
            Slot("midweek-strength", "strength", Day(3), "18:30", 10),
            Slot("weekend-stretch", "stretch", Day(5), "12:00", 6),
        ];
    }

    public static IReadOnlyList<BookingDocument> Bookings()
    {
        return
        [
            Booking("evening-strength", "client-ira"),
            Booking("evening-strength", "client-anna"),
            Booking("saturday-stretch", "client-peter"),
            Booking("saturday-stretch", "client-ira"),
            Booking("today-yoga", "client-anna"),
        ];
    }

    public static IReadOnlyList<VisitDocument> Visits()
    {
        return
        [
            Visit("evening-strength", "client-ira"),
            Visit("evening-strength", "client-anna"),
            Visit("saturday-stretch", "client-peter"),
            Visit("saturday-stretch", "client-ira"),
        ];
    }

    public static IReadOnlyList<UserDocument> Users()
    {
        return
        [
            User("client-anna", "Анна Котова", "anna@fitness.local", ClientRole),
            User("client-peter", "Пётр Орлов", "peter@fitness.local", ClientRole),
            User("client-ira", "Ирина Седова", "ira@fitness.local", ClientRole),
            User("staff-olga", "Ольга Крылова", "olga@fitness.local", StaffRole),
            User("user-trainer-anna", "Анна Соколова", "anna.sokolova@fitness.local", TrainerRole, "trainer-anna"),
            User("user-trainer-igor", "Игорь Павлов", "igor.pavlov@fitness.local", TrainerRole, "trainer-igor"),
            User("user-trainer-maria", "Мария Лебедева", "maria.lebedeva@fitness.local", TrainerRole, "trainer-maria"),
        ];
    }

    private static TrainerDocument Trainer(string id, string name, string roleTitle, string bio, string imageUrl)
    {
        return new TrainerDocument
        {
            Id = id,
            Name = name,
            RoleTitle = roleTitle,
            Bio = bio,
            ImageUrl = imageUrl,
        };
    }

    private static DirectionDocument Direction(
        string id,
        string title,
        string summary,
        string defaultAudience,
        string defaultGear,
        string imageUrl)
    {
        return new DirectionDocument
        {
            Id = id,
            Title = title,
            Summary = summary,
            DefaultAudience = defaultAudience,
            DefaultGear = defaultGear,
            ImageUrl = imageUrl,
        };
    }

    private static WorkoutDocument Workout(
        string id,
        string title,
        string description,
        string trainerId,
        string trainer,
        string directionId,
        string hall,
        int duration,
        string level,
        string audience,
        string gear,
        string imageUrl)
    {
        return new WorkoutDocument
        {
            Id = id,
            Title = title,
            Description = description,
            TrainerId = trainerId,
            Trainer = trainer,
            DirectionId = directionId,
            Hall = hall,
            DurationMinutes = duration,
            Level = level,
            Audience = audience,
            Gear = gear,
            ImageUrl = imageUrl,
        };
    }

    private static SlotDocument Slot(string id, string workoutId, string date, string time, int capacity)
    {
        var booked = Bookings().Count(item => item.SlotId == id);
        return new SlotDocument
        {
            Id = id,
            WorkoutId = workoutId,
            Date = date,
            Time = time,
            Capacity = capacity,
            FreeSeats = Math.Max(0, capacity - booked),
        };
    }

    private static BookingDocument Booking(string slotId, string clientId)
    {
        return new BookingDocument
        {
            Id = slotId + ":" + clientId,
            SlotId = slotId,
            ClientId = clientId,
        };
    }

    private static VisitDocument Visit(string slotId, string clientId)
    {
        return new VisitDocument
        {
            Id = slotId + ":" + clientId,
            SlotId = slotId,
            ClientId = clientId,
        };
    }

    private static UserDocument User(string id, string name, string email, string role, string trainerId = "")
    {
        return new UserDocument
        {
            Id = id,
            Name = name,
            Email = email,
            PasswordHash = PasswordHash.Hash(Password),
            Role = role,
            TrainerId = trainerId,
        };
    }
}
