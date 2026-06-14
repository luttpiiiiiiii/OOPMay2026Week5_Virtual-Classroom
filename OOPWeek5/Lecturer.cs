using System;

namespace OOPWeek5
{
    public class Lecturer : People
    {
        private string department;

        private bool isTeaching = false;
        public Lecturer(string name, string id, int age, string department) : base(name, id, age)
        {
            this.department = department;
        }

        public void startLecture()
        {
            if (isTeaching)
            {
                Console.WriteLine($"{name} is already teaching");
            }
            else
            {
                isTeaching = true;
            }
        }

        public void stopLecture()
        {
            if (isTeaching)
            {
                isTeaching = false;
            }
            else
            {
                Console.WriteLine($"{name} is not teaching");
            }
        }

        public void uploadSlides(TV tv, string lectureSlides)
        {
            tv.writeOnTV(lectureSlides);
        }

        public void clearSlides(TV tv)
        {
            tv.clearDisplay();
        }

        public void turnOnSpeaker(Speaker speaker)
        {
            speaker.turnOn();
        }
    }
}