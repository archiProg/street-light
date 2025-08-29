using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lamp.Models
{
    public class Gateway
    {
        public Dictionary<string, DeviceData> Member { get; set; }
    }
    public class DeviceData
    {
        public int Status { get; set; }
        public string Img { get; set; }
        public string Name { get; set; }
        public int DeviceType { get; set; }
        public Dictionary<string, DeviceItem> Device { get; set; }
    }
    public class ControlItem
    {
        public int ControlType { get; set; }
        public string Label { get; set; }
        public double Value { get; set; }
    }

    public class DeviceItem
    {
        public string DeviceName { get; set; }
        public int DeviceStyleID { get; set; }
        public Dictionary<string, ControlItem> Control { get; set; }
    }
}
