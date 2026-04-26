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
            if (x > 0)
                neighbours.Add(Fields[x - 1, y]);

            // Down
            if (x < Fields.GetLength(0) - 1)
                neighbours.Add(Fields[x + 1, y]);

            // Left
            if (y > 0)
                neighbours.Add(Fields[x, y - 1]);

            // Right
            if (y < Fields.GetLength(1) - 1)
                neighbours.Add(Fields[x, y + 1]);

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
                    if (current == start && nextDir != startDirection)
                        continue;
                    Field nextField = null;

                    switch (nextDir)
                    {
                        case Directions.UP:
                            nextField = Fields[current.GetX(), current.GetY() - 1];
                            break;

                        case Directions.DOWN:
                            nextField = Fields[current.GetX(), current.GetY() + 1];
                            break;

                        case Directions.LEFT:
                            nextField = Fields[current.GetX() - 1, current.GetY()];
                            break;

                        case Directions.RIGHT:
                            nextField = Fields[current.GetX() + 1, current.GetY()];
                            break;
                    }

                    if (nextField?.Content is not Road)
                        continue;
                    var nextRoad = nextField.Content as Road;
                    if (!nextRoad.GetAvailableDirections().Contains(GameEngine.GetOppositeDirection(nextDir)))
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
