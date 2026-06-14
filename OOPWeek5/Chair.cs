using System;

namespace OOPWeek5
{
    public class Chair
    {
        private string material;
        private string color;
        private int numberOfLegs;
        private Position position;

        private bool isOccupied = false;
        private bool isClean = true;

        public Chair(string material, string color, int numberOfLegs)
        {
            this.material = material;
            this.color = color;
            this.numberOfLegs = numberOfLegs;
            this.position = new Position(0, 0, 0);
        }

        public void moveLeft() => position.x--;
        public void moveRight() => position.x++;
        public void moveUp() => position.y++;
        public void moveDown() => position.y--;
        public void moveFront() => position.z++;
        public void moveBack() => position.z--;

        public void moveToPosition(Position newPosition)
        {
            position = newPosition;
        }

        public void sitOnChair()
        {
            if (isOccupied)
            {
                Console.WriteLine($"someone is already sitting here");
            }
            else
            {
                isOccupied = true;
            }
        }

        public void leaveChair()
        {
            if (isOccupied)
            {
                isOccupied = false;
                isClean = false;
            }
            else
            {
                Console.WriteLine("no one is sitting here");
            }
        }

        public void cleanChair()
        {
            if (isClean)
            {
                Console.WriteLine("the chair is already shining");
            }
            else
            {
                isClean = true;
            }
        }
    }
}