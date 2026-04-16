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
        public List<City> Cities { get; private set; }
        public List<Industry> Industries { get; private set; }

        public Map()
        {
            Fields = new Field[0, 0];
            Cities = new List<City>();
            Industries = new List<Industry>();
        }
        public Map(Field[,] fields, List<City> cities, List<Industry> industries)
        {
            Fields = fields;
            Cities = cities;
            Industries = industries;
        }

        public void GenerateMap(int width, int height)
        {
            Fields = new Field[width, height];
            Cities = new List<City>();
            Industries = new List<Industry>();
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

        private Directions Opposite(Directions dir)
        {
            return dir switch
            {
                Directions.UP => Directions.DOWN,
                Directions.DOWN => Directions.UP,
                Directions.LEFT => Directions.RIGHT,
                Directions.RIGHT => Directions.LEFT,
                _ => throw new Exception("Invalid direction")
            };
        }
        public List<Field> FindRoute(Field start, Field end, Directions startDirection)
        {
            var queue = new Queue<(Field field, Directions dir)>();
            var visited = new HashSet<(Field, Directions)>();
            var parent = new Dictionary<(Field, Directions), (Field, Directions)>();

            queue.Enqueue((start, startDirection));
            visited.Add((start, startDirection));

            while (queue.Count > 0)
            {
                var (current, dir) = queue.Dequeue();

                if (current == end)
                {
                    return ReconstructPath(parent, (current, dir));
                }

                var road = current.Content as Road;
                if (road == null) continue;

                var directions = road.GetAvailableDirections();

                // Ne forduljunk vissza
                var opposite = Opposite(dir);
                var validDirections = directions
                    .Where(d => d != opposite)
                    .ToList();

                // Ha egyik irányba sem tudunk továbbhaladni, forduljunk vissza
                if (validDirections.Count == 0)
                {
                    validDirections = directions.ToList();
                }

                foreach (var nextDir in validDirections)
                {
                    Field nextField;
                    if (nextDir == Directions.UP) {
                        nextField = Fields[current.GetX() - 1, current.GetY()];
                    }
                    else if (nextDir == Directions.DOWN) {
                        nextField = Fields[current.GetX() + 1, current.GetY()];
                    }
                    else if (nextDir == Directions.LEFT) {
                        nextField = Fields[current.GetX(), current.GetY() - 1];
                    }
                    else {
                        nextField = Fields[current.GetX(), current.GetY() + 1];
                    }

                    if (nextField?.Content is not Road)
                        continue;

                    var state = (nextField, nextDir);

                    if (visited.Contains(state))
                        continue;

                    visited.Add(state);
                    parent[state] = (current, dir);
                    queue.Enqueue(state);
                }
            }

            return null; // nem található útvonal, adjunk vissza null-t
        }
        private List<Field> ReconstructPath(Dictionary<(Field, Directions), (Field, Directions)> parent,(Field field, Directions dir) endState)
        {
            var path = new List<Field>();
            var current = endState;

            while (parent.ContainsKey(current))
            {
                path.Add(current.field);
                current = parent[current];
            }

            path.Add(current.field);
            path.Reverse();

            return path;
        }
    }
}
