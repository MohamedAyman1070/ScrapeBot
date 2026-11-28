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
        public static PathNode CreateFound(IElement element)
        {
            return new PathNode(new ElementSnapshot(element), NodeType.Element);
        }
        public static PathNode CreateFound(IElement element, int listIndex)
        {
            return new PathNode(new ElementSnapshot(element), NodeType.Element, listIndex);
        }
        public static PathNode CreateList(IElement element)
        {
            return new PathNode(new ElementSnapshot(element), NodeType.List);
        }
        public static PathNode CreateNotFound(IElement element)
        {
            return new PathNode(new ElementSnapshot(element), NodeType.NotFound);
        }
    }


    public enum NodeType
    {
        Element,
        NotFound,
        List
    }
}