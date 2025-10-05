namespace ProjWPF.Classes
{
    public class Constants
    {
        // Роли.
        public const string ROLE_ADMIN = "Администратор";
        public const string ROLE_STUDENT = "Студент";

        // Заголовки окон сообщений.
        public const string HEADER_EDIT = "Редактирование данных";
        public const string HEADER_FIND = "Поиск данных";
        public const string HEADER_LOGIN = "Авторизация";

        // Ошибки редактирования.
        public const string ERR_FIELD_EMPTY = "Поле {0} не может быть пустым!";
        public const string ERR_NUMBER_EMPTY = "Введите в поле {0} целое число";
        public const string ERR_HOURS = "Количество часов должно быть положительным числом";
        public const string ERR_TIME_CLASSROM_BUSY = "Время {0} занято в аудитории {1}";

        // Ошибки поиска.
        public const string ERR_FIND_EMPTY = "Строка поиска не задана!";

        // Ошибка базы данных.
        public const string ERR_BD_01 = "Ошибка права пользователя в базе данных.";

        // Сообщения.
        public const string ERR_NOT_SCHEDULE = "Раписание для Вашей группы {0} еще не добавлено.";
        public const string ERR_LOGIN_BUSY = "Логин занят!";
        public const string ERR_DOUBLE_SUBJECT = "Раписание для группы {0} по предмету {1} уже добавлено.";
        public const string ERR_DOUBLE_CLASS = "Занятие для группы {0} по предмету {1} и типу {2} на время {3} уже добавлено.";

    }
}