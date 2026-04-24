using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Map
    {
        public Field[,] Fields { get; private set; }
        public List<CityStructure> Cities { get; private set; }
        public List<FactoryStructure> Industries { get; private set; }

        public Map()
        {
            Fields = new Field[0, 0];
            Cities = new List<CityStructure>();
            Industries = new List<FactoryStructure>();
        }
        public Map(Field[,] fields, List<CityStructure> cities, List<FactoryStructure> industries)
        {
            Fields = fields;
            Cities = cities;
            Industries = industries;
        }

        public void GenerateMap(int width, int height)
        {
            Fields = new Field[width, height];
            Cities = new List<CityStructure>();
            Industries = new List<FactoryStructure>();
        }

        public Field? GetField(int x, int y)
        {
            if (x < 0 || x >= Fields.GetLength(0) ||
                y < 0 || y >= Fields.GetLength(1))
            {
                return null;
            }

            return Fields[x, y];
        }

        public List<Field> GetNeighbours(Field f)
        {
            List<Field> neighbours = new List<Field>();

            int x = f.GetX();
            int y = f.GetY();

            // Up
            if (y > 0)
                neighbours.Add(Fields[x, y - 1]);

            // Down
            if (y < Fields.GetLength(1) - 1)
                neighbours.Add(Fields[x, y + 1]);

            // Left
            if (x > 0)
                neighbours.Add(Fields[x - 1, y]);

            // Right
            if (x < Fields.GetLength(0) - 1)
                neighbours.Add(Fields[x + 1, y]);

            return neighbours;
        }

        public List<Field> FindRoute(Field start, Field end, Directions startDirection)
        {
            var queue = new Queue<(Field field, Directions dir)>();
            var visited = new HashSet<(Field, Directions)>();
            var parent = new Dictionary<(Field, Directions), (Field, Directions)>();

            var startState = (start, startDirection);

            queue.Enqueue(startState);
            visited.Add(startState);

            while (queue.Count > 0)
            {
                var (current, dir) = queue.Dequeue();

                // Compare by coordinates, not reference
                if (current.GetX() == end.GetX() && current.GetY() == end.GetY())
                {
                    return ReconstructPath(parent, (current, dir));
                }

                var road = current.Content as Road;
                if (road == null) continue;

                var directions = road.GetAvailableDirections();

                foreach (var nextDir in directions)
                {
                    Field nextField = null;

                foreach (var nextDir in validDirections)
                {
                    Field? nextField = null;

                    if (nextDir == Directions.UP)
                    {
                        // Felfelé az Y csökken
                        nextField = GetField(current.GetX(), current.GetY() - 1);
                    }
                    else if (nextDir == Directions.DOWN)
                    {
                        // Lefelé az Y nő
                        nextField = GetField(current.GetX(), current.GetY() + 1);
                    }
                    else if (nextDir == Directions.LEFT)
                    {
                        // Balra az X csökken
                        nextField = GetField(current.GetX() - 1, current.GetY());
                    }
                    else
                    {
                        // Jobbra az X nő
                        nextField = GetField(current.GetX() + 1, current.GetY());
                    }

                    // Ha a GetField null-t adott (mert lelóg a pályáról), 
                    // vagy nincs rajta út, akkor megyünk tovább
                    if (nextField?.Content is not Road)
                        continue;

                    var nextState = (nextField, nextDir);

                    if (visited.Contains(nextState))
                        continue;

                    visited.Add(nextState);
                    parent[nextState] = (current, dir);
                    queue.Enqueue(nextState);
                }
            }

            return null; // no route found
        }
        private List<Field> ReconstructPath(
        Dictionary<(Field, Directions), (Field, Directions)> parent,
        (Field field, Directions dir) endState)
        {
            var path = new List<Field>();
            var current = endState;

            while (true)
            {
                path.Add(current.field);

                if (!parent.ContainsKey(current))
                    break;

                current = parent[current];
            }

            path.Reverse();
            return path;
        }
    }
}
