using System;

namespace OOPWeek5
{
	public class Position
	{
		public int x { get; set; }
		public int y { get; set; }

		public int z { get; set; }

		public Position(int x, int y, int z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}
	}
}