using System;

namespace OOPWeek5
{
    public class Tables
    {

        List<Table> tableList;

        public Tables()
        {
            tableList = new List<Table>();
        }

        public void addTable(Table table)
        {
            tableList.Add(table);
        }

        public void removeTable(Table table)
        {
            tableList.Remove(table);
        }

        public void moveAllTables(Position targetposition)
        {
            foreach (var table in tableList)
            {
                table.moveToPosition(new Position(targetposition.x, targetposition.y, targetposition.z));
            }
        }
    }

}