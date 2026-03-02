using System.Text.Json.Serialization;

namespace Agents.Models
{
    public class BoundingBox
    {

        public int X { get; set; }

        public int Y { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public override string ToString() // For easy printing/debugging
        {
            return $"X={X}, Y={Y}, Width={Width}, Height={Height}";
        }
    }

}