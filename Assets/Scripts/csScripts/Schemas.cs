using System;
using System.Diagnostics.CodeAnalysis;

namespace csScripts
{
    [Serializable]
    public class Void
    {
    }

    [Serializable]
    public class ErrorBody
    {
        public int errorId;
        public string message;
    }

    [Serializable]
    public class DirectionResponses
    {
        public int direction;
        public bool isIdling;
    }
    
    [Serializable]
    public class Direction
    {
        public Position position;
        public long idlingTimeout;

        [SuppressMessage("ReSharper", "InconsistentNaming")]
        public enum Position {
            up,
            up_right,
            right,
            down_right,
            down,
            down_left,
            left,
            up_left,
            stay,
            none
        }
    }
}