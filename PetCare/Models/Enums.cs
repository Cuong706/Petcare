// Models/Enums.cs
namespace PetCare.Models
{
    public static class Enums
    {
        public static class PetTypes
        {
            public const string Dog = "Chó";
            public const string Cat = "Mèo";
            public const string Bird = "Chim";
            public const string Rabbit = "Thỏ";
            public const string Hamster = "Chuột hamster";
            public const string Fish = "Cá";
            public const string Reptile = "Bò sát";
            public const string Other = "Khác";

            public static List<string> GetAll()
            {
                return new List<string> { Dog, Cat, Bird, Rabbit, Hamster, Fish, Reptile, Other };
            }
        }

        public static class PetGenders
        {
            public const string Male = "Đực";
            public const string Female = "Cái";
            public const string Unknown = "Chưa xác định";

            public static List<string> GetAll()
            {
                return new List<string> { Male, Female, Unknown };
            }
        }

        public static class HealthStatuses
        {
            public const string Excellent = "Tuyệt vời";
            public const string Good = "Tốt";
            public const string Fair = "Bình thường";
            public const string Poor = "Yếu";
            public const string Critical = "Nguy kịch";

            public static List<string> GetAll()
            {
                return new List<string> { Excellent, Good, Fair, Poor, Critical };
            }
        }

        public static class EmployeePositions
        {
            public const string VetDoctor = "Bác sĩ thú y";
            public const string Technician = "Kỹ thuật viên";
            public const string SpaStaff = "Nhân viên spa";
            public const string Caretaker = "Nhân viên chăm sóc";
            public const string Receptionist = "Nhân viên lễ tân";
            public const string Manager = "Quản lý";
            public const string Trainer = "Huấn luyện viên";

            public static List<string> GetAll()
            {
                return new List<string> { VetDoctor, Technician, SpaStaff, Caretaker, Receptionist, Manager, Trainer };
            }
        }
        public enum AppointmentStatus
        {
            Pending,
            Completed,
            Cancelled
        }
    }
}