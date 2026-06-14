using System;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace OOPWeek5
{
    public class Table
    {
        private string material;
        private string color;
        private string shape;
        private Position position;

        private bool isOccupied = false;
        private bool isClean = true;

        public Table(string material, string color, string shape)
        {
            this.material = material;
            this.color = color;
            this.shape = shape;
            this.position = new Position(0, 0, 0);
        }

        public void moveToPosition(Position newPosition)
        {
            position = newPosition;
        }

        public void moveLeft() => position.x--;
        public void moveRight() => position.x++;
        public void moveUp() => position.y++;
        public void moveDown() => position.y--;
        public void moveFront() => position.z++;
        public void moveBack() => position.z--;


        public void useTable()
        {
            if (isOccupied)
            {
                Console.WriteLine("someone is using this table");
            }
            else
            {
                isOccupied = true;
            }
        }

        public void leaveTable()
        {
            if (isOccupied)
            {
                isOccupied = false;
                isClean = false;
            }
            else
            {
                Console.WriteLine("no one is using the table");
            }
        }

        public void cleanTable()
        {
            if (isClean)
            {
                Console.WriteLine("the table is already shining");
            }
            else
            {
                isClean = true;
            }
        }
    }
}