using System;

namespace OOPWeek5
{
    public class Speakers
    {
        private List<Speaker> speakerList;

        public Speakers()
        {
            speakerList = new List<Speaker>();
        }

        public void addSpeaker(Speaker speaker)
        {
            speakerList.Add(speaker);
        }

        public void removeSpeaker(Speaker speaker)
        {
            speakerList.Remove(speaker);
        }

        public void moveAllSpeakers(Position targetPosition)
        {
            foreach (var speaker in speakerList)
            {
                speaker.moveToPosition(new Position(targetPosition.x, targetPosition.y, targetPosition.z));
            }
        }

        public void turnOnAllSpeakers()
        {
            foreach (var speaker in speakerList)
            {
                speaker.turnOn();
            }
        }

        public void turnOffAllSpeakers()
        {
            foreach (var speaker in speakerList)
            {
                speaker.turnOff();
            }
        }

        public void muteAllSpeakers()
        {
            foreach (var speaker in speakerList)
            {
                speaker.muteSpeaker();
            }
        }
    }
}
