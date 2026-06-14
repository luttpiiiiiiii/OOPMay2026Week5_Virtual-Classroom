using System;

namespace OOPWeek5
{
    public class TVs
    {
        private List<TV> TVList;
        public TVs()
        {
            TVList = new List<TV>();
        }

        public void addTV(TV tv)
        {
            TVList.Add(tv);
        }

        public void removeTV(TV tv)
        {
            TVList.Remove(tv);
        }

        public void moveAllTVs(Position targetPosition)
        {
            foreach (var tv in TVList)
            {
                tv.moveToPosition(new Position(targetPosition.x, targetPosition.y, targetPosition.z));
            }
        }

        public void turnOnAllTVs()
        {
            foreach (var tv in TVList)
            {
                tv.turnOn();
            }
        }

        public void turnOffAllTVs()
        {
            foreach(var tv in TVList)
            {
                tv.turnOff();
            }
        }

        public void muteAllTVs()
        {
            foreach( var tv in TVList)
            {
                tv.muteTV();
            }
        }

        public void clearAllTVs()
        {

            foreach (var tv in TVList)
            {
                tv.clearDisplay();
            }
        }
    }
}