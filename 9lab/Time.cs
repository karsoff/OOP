using System;

namespace PracticalWork9
{
    public class Time
    {
        private static int objectCount = 0;

        public int Hours { get; private set; }
        public int Minutes { get; private set; }

        public static int ObjectCount
        {
            get { return objectCount; }
        }

        public Time(int hours, int minutes)
        {
            if (hours < 0)
                throw new ArgumentException("Количество часов не может быть отрицательным.");

            if (minutes < 0 || minutes > 59)
                throw new ArgumentException("Количество минут должно быть от 0 до 59.");

            Hours = hours;
            Minutes = minutes;
            objectCount++;
        }

        // Часть 1. Метод класса.
        public Time SubtractMinutes(int minutes)
        {
            if (minutes < 0)
                throw new ArgumentException("Нельзя вычесть отрицательное количество минут.");

            long total = (long)Hours * 60 + Minutes - minutes;

            if (total < 0)
                throw new ArgumentException("Результат не может быть отрицательным.");

            return FromTotalMinutes(total);
        }

        // Часть 1. Статическая функция.
        public static Time SubtractMinutes(Time time, int minutes)
        {
            if (time == null)
                throw new ArgumentException("Объект времени не задан.");

            return time.SubtractMinutes(minutes);
        }

        private static Time FromTotalMinutes(long total)
        {
            if (total < 0)
                throw new ArgumentException("Время не может быть отрицательным.");

            int hours = checked((int)(total / 60));
            int minutes = (int)(total % 60);

            return new Time(hours, minutes);
        }

        // Вычитание одной минуты.
        public static Time operator --(Time time)
        {
            if (time == null)
                throw new ArgumentException("Объект времени не задан.");

            return time.SubtractMinutes(1);
        }

        // Явное преобразование: остаются только полные часы.
        public static explicit operator int(Time time)
        {
            if (time == null)
                throw new ArgumentException("Объект времени не задан.");

            return time.Hours;
        }

        // Неявное преобразование в bool.
        // По условию true, если часы и минуты не равны нулю.
        public static implicit operator bool(Time time)
        {
            return time != null && time.Hours != 0 && time.Minutes != 0;
        }

        // Прибавление целого количества минут справа.
        public static Time operator +(Time time, int minutes)
        {
            if (time == null)
                throw new ArgumentException("Объект времени не задан.");

            if (minutes < 0)
                throw new ArgumentException("Количество минут не может быть отрицательным.");

            long total = (long)time.Hours * 60 + time.Minutes + minutes;
            return FromTotalMinutes(total);
        }

        // Прибавление целого количества минут слева.
        public static Time operator +(int minutes, Time time)
        {
            return time + minutes;
        }

        // Сложение двух временных интервалов.
        public static Time operator +(Time first, Time second)
        {
            if (first == null || second == null)
                throw new ArgumentException("Один из объектов времени не задан.");

            long total = (long)first.Hours * 60 + first.Minutes
                       + (long)second.Hours * 60 + second.Minutes;

            return FromTotalMinutes(total);
        }

        public override string ToString()
        {
            return $"{Hours:D2}:{Minutes:D2}";
        }
    }
}
