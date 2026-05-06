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

            var startRoad = (Road)start.Content;

            // Validate starting direction
            if (!startRoad.GetAvailableDirections().Contains(startDirection))
                return null;

            var startState = (start, startDirection);

            queue.Enqueue(startState);
            visited.Add(startState);

            while (queue.Count > 0)
            {
                var (currentField, currentDir) = queue.Dequeue();

                if (currentField == end)
                {
                    // Reconstruct path
                    var path = new List<Field>();
                    var state = (currentField, currentDir);

                    while (true)
                    {
                        path.Add(state.Item1);

                        if (state == startState)
                            break;

                        state = parent[state];
                    }

                    path.Reverse();
                    return path;
                }

                var road = (Road)currentField.Content;

                foreach (var nextDir in road.GetAvailableDirections())
                {
                    // Visszafordulás, ha nincs más lehetőség
                    bool isUTurn = nextDir == GameEngine.GetOppositeDirection(currentDir);
                    bool allowUTurn = road.GetAvailableDirections().Count == 1;

                    if (isUTurn && !allowUTurn)
                        continue;

                    var neighbor = GetNeighbor(currentField, nextDir);

                    if (neighbor?.Content is not Road)
                        continue;

                    var nextState = (neighbor, nextDir);

                    if (visited.Contains(nextState))
                        continue;

                    visited.Add(nextState);
                    parent[nextState] = (currentField, currentDir);
                    queue.Enqueue(nextState);
                }
            }

            return null; // nem található útvonal, adjunk vissza null-t
        }
        public Field? GetNeighbor(Field field, Directions dir)
        {
            int x = field.X;
            int y = field.Y;

            return dir switch
            {
                Directions.UP => (y > 0) ? Fields[x, y - 1] : null,
                Directions.DOWN => (y < Fields.GetLength(1) - 1) ? Fields[x, y + 1] : null,
                Directions.LEFT => (x > 0) ? Fields[x - 1, y] : null,
                Directions.RIGHT => (x < Fields.GetLength(0) - 1) ? Fields[x + 1, y] : null,
                _ => null
            };
        }
    }
}
