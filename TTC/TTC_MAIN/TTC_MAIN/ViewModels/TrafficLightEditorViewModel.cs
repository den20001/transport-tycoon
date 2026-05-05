using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using TTC;

namespace TTC_MAIN.ViewModels
{
    public class TrafficLightEditorViewModel : ViewModelBase
    {
        private readonly TrafficLight _light;
        private readonly Action _onClose;

        public ObservableCollection<DirectionIntervalVM> Intervals { get; }

        public TrafficLightEditorViewModel(TrafficLight light, Action onClose)
        {
            _light = light;
            _onClose = onClose;

            Intervals = new ObservableCollection<DirectionIntervalVM>(light.GetAllowedDirections()
                .Select(d => new DirectionIntervalVM(d, light.GetInterval(d))));
        }

        public void Save()
        {
            foreach (var items in Intervals)
            {
                _light.ChangeInterval(items.Direction, items.Interval);
            }

            _onClose();
        }

        public void Cancel()
        {
            _onClose();
        }
    }

    public class DirectionIntervalVM : ViewModelBase
    {
        public Directions Direction { get; }

        private double _interval;

        public double Interval
        {
            get => _interval;
            set => SetProperty(ref _interval, value);
        }

        public DirectionIntervalVM(Directions dir, double interval)
        {
            Direction = dir;
            _interval = interval;
        }
    }

    public class TrafficLightDirectionVM
    {
        public Directions Direction { get; set; }
        public double Interval { get; set; }
    }
}
