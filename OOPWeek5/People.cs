using OOPWeek5;
using System;

namespace OOPWeek5
{
    public class People
    {
        public string name;
        public int age;
        public string id;
        public Position position;

        public bool isSitting = false;
        public bool isUsingTable = false;
        public People(string name, string id, int age)
        {
            this.name = name;
            this.id = id;
            this.age = age;
            this.position = new Position(0,0,0);
        }

        public void moveLeft() => position.x--;
        public void moveRight() => position.x++;
        public void moveUp() => position.y++;
        public void moveDown() => position.y--;
        public void moveFront() => position.z++;
        public void moveBack() => position.z--;

        public void sit(Chair chair)
        {
            if (isSitting)
            {
                Console.WriteLine($"{name} is already sitting");
            }
            else
            {
                chair.sitOnChair();
                isSitting = true;
            }
        }

        public void stand(Chair chair)
        {
            if (isSitting)
            {
                chair.leaveChair();
                isSitting = false;
            }
            else
            {
                Console.WriteLine($"{name} is already standing");
            }
        }

        public void useTable(Table table)
        {
            if (isUsingTable)
            {
                Console.WriteLine($"{name} is already using a table");
            }
            else
            {
                table.useTable();
                isUsingTable = true;
            }
        }

        public void leaveTable(Table table)
        {
            if (isUsingTable)
            {
                table.leaveTable();
                isUsingTable = false;
            }
            else
            {
                Console.WriteLine($"{name} is not using a table");

            }
        }
    }
}