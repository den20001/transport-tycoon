using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class Route
    {
        public int nextStop { private set; get; } = 0;
        private List<Field> Stops;
        public List<Field> route { get; private set; } //ha null, a jármű nincs forgalomban
        private List<Field> pathFinder(Field nextStop)
        {
            throw new NotImplementedException("Útvonal keresése még nincs implementálva");
        }
        public bool advanceStop() //visszaadja létezik-e út bármely következő megállóba. 
        {
            List<Field> routeToNextStop = null;
            Field currStop = nextStop;
            if (Stops.Count < 2)
            {
                route = 0;
                return false;
            }
            do
            {
                nextStop++;
                nextStop = nextStop % Stops.Count;
                routeToNextStop = pathFinder(nextStop);
            } while (routeToNextStop is not null && currStop != nextStop);
            if (routeToNextStop is null){
                route = null; //ha nem talál egy megállóba sem útvonalat a jármű, kiáll a forgalomból amíg új útvonalat kap
                nextStop = 0; 
                return false;
            }
            else
            {
                route = routeToNextStop;
                return true;
            }
        }
    }
}
