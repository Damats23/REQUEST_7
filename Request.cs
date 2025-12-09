using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MY_PRIORITY_QUEUE_6;

namespace REQUEST
{
    public class Request : IComparable<Request>
    {
        public int Id { get; }
        public int Priority { get; }
        public int StepAdded { get; }

        public Request(int id, int priority, int stepAdded)
        {
            Id = id;
            Priority = priority;
            StepAdded = stepAdded;
        }

        public int CompareTo(Request other)
        {
            if (other == null) return 1;

            int priorityCompare = other.Priority.CompareTo(Priority);
            if (priorityCompare != 0)
                return priorityCompare;

            return StepAdded.CompareTo(other.StepAdded);
        }

        public override string ToString()
        {
            return $"Заявка {Id}: приоритет = {Priority}, добавлена на шаге = {StepAdded}";
        }
    }
}
