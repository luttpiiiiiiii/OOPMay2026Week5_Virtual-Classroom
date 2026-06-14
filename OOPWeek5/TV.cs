using System;

namespace OOPWeek5
{
    public class TV
    {
        private string brand;
        private string color;
        private double size;
        private double volume;
        private string content;
        private Position position;

        private bool isTurnedOn = false;
        private bool isMuted = false;
        public TV(string brand, string color, double size, double volume, string content)
        {
            this.brand = brand;
            this.color = color;
            this.size = size;
            this.volume = volume;
            this.content = content;
            this.position = new Position(0,0,0);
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
                Console.WriteLine("the TV is already turned on");
            }
            else
            {
                isTurnedOn=true;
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
                Console.WriteLine("the TV is already turned off");
            }
        }

        public void muteTV()
        {
            if (isMuted)
            {
                Console.WriteLine("TV is already muted");
            }
            else
            {
                isMuted = true;
            }
        }

        public void writeOnTV(string write)
        {
            this.content = write;
        }

        public void clearDisplay()
        {
            this.content = "";
        }
    }
}