using System.Xml;
using ScrapeBot.Core.models;

namespace ScrapeBot.Core
{
    public sealed record PathNode(ElementSnapshot snapshot, NodeType type, int? listIndex = -1)
    {
        public override string ToString()
        {
            return type switch
            {
                NodeType.Element => $"--> {snapshot}",
                NodeType.List => $"-->[List Node Name: {snapshot.Name}]",
                NodeType.NotFound => $"-x->[Not Found : {snapshot}]",
                _ => throw new ArgumentOutOfRangeException()
            };
        }
    }


    public enum NodeType
    {
        Element,
        NotFound,
        List
    }
}