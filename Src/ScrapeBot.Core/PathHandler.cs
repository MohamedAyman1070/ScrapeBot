using System.Xml;
using ScrapeBot.Core.models;

namespace ScrapeBot.Core
{
    public sealed record PathNode(ElementSnapshot Snapshot, NodeType type, int? listIndex = -1)
    {
        
    }


    public enum NodeType
    {
        Element,
        NotFound,
        List
    }
}