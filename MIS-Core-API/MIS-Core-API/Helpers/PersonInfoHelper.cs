namespace MIS_Core_API.Helpers
{
    public static class PersonInfoHelper
    {
        public static int GetAge(DateTime birthDate)
        {
            DateTime now = DateTime.Today;
            int age = now.Year - birthDate.Year;
            if (now < birthDate.AddYears(age))
                age--;

            return age;
        }
    }
}