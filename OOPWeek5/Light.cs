using System;

namespace OOPWeek5
{
    public class Light
    {
        private string brand;
        private string lightColor;
        private double lightIntensity;
        private Position position;

        private bool isTurnedOn;
        public Light(string brand, string lightcolor, double lightintensity)
        {
            this.brand = brand;
            this.lightColor = lightcolor;
            this.lightIntensity = lightintensity;
            this.position = new Position(0, 0, 0);
        }

        public void moveLeft() => position.x--;
        public void moveRight() => position.x++;
        public void moveUp() => position.y++;
        public void moveDown() => position.y--;
        public void moveFront() => position.z++;
        public void moveBack() => position.z--;

        public void brightenLight() => lightIntensity++;
        public void dimLight() => lightIntensity--;

        public void moveToPosition(Position newPosition)
        {
            position = newPosition;
        }

        public void turnOn()
        {
            if (isTurnedOn)
            {
                Console.WriteLine("the light is already turned on");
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
                Console.WriteLine("the light is already turned off");
            }
        }
    }

}