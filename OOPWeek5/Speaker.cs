using System;

namespace OOPWeek5
{
    public class Speaker
    {
        private string brand;
        private string color;
        private int size;
        private double volume;
        private Position position;

        private bool isTurnedOn = false;
        private bool isMuted = false;
        public Speaker(string brand, string color, int size, double volume)
        {
            this.brand = brand;
            this.color = color;
            this.size = size;
            this.volume = volume;
            this.position = new Position(0, 0, 0);
        }

        public void moveLeft() => position.x--;
        public void moveRight() => position.x++;
        public void moveUp() => position.y++;
        public void moveDown() => position.y--;
        public void moveFront() => position.z++;
        public void moveBack() => position.z--;

        public void volumeUp() => volume++;
        public void volumeDown() => volume--;

        public void moveToPosition(Position newPosition)
        {
            position = newPosition;
        }

        public void turnOn()
        {
            if (isTurnedOn)
            {
                Console.WriteLine("the speaker is already turned on");
            }
            else
            {
                isTurnedOn = true;
            }
        }

        public void turnOff()
        {
            if (isTurnedOn)
            {
                isTurnedOn = false;
            }
            else
            {
                Console.WriteLine("the speaker is already turned off");
            }
        }

        public void muteSpeaker()
        {
            if (isMuted)
            {
                Console.WriteLine("the speaker is already muted");
            }
            else
            {
                isMuted = true;
            }
        }
    }

}