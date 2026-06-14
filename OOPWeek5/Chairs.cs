using System;

namespace OOPWeek5
{
    public class Chairs
    {

        private List<Chair> chairList;
        public Chairs()
        {
            chairList = new List<Chair>();
        }

        public void addChair(Chair chair)
        {
            chairList.Add(chair);
        }

        public void removeChair(Chair chair)
        {
            chairList.Remove(chair);
        }

        public void moveAllChairs(Position targetPosition)
        {
            foreach (var chair in chairList)
            {
                chair.moveToPosition(new Position(targetPosition.x, targetPosition.y, targetPosition.z));
            }
        }
    }
}