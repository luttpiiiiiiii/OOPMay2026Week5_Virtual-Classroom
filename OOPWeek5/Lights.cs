using System;

namespace OOPWeek5
{
    public class Lights
    {
        private List<Light> lightList;

        public Lights()
        {
            lightList = new List<Light>();
        }

        public void AddLight(Light light)
        {
            lightList.Add(light);
        }

        public void removeLight(Light light)
        {
            lightList.Remove(light);
        }

        public void moveAllLights(Position targetPosition)
        {
            foreach (var light in lightList)
            {
                light.moveToPosition(new Position(targetPosition.x, targetPosition.y, targetPosition.z));
            }
        }

        public void turnOnAllLights()
        {
            foreach (var light in lightList)
            {
                light.turnOn();
            }
        }

        public void turnOffAllLights()
        {
            foreach (var light in lightList)
            {
                light.turnOff();
            }
        }

        public void dimAllLights()
        {
            foreach (var light in lightList)
            {
                light.dimLight();
            }
        }

        public void brightenAllLights()
        {
            foreach (var light in lightList)
            {
                light.brightenLight();
            }
        }
    }
}