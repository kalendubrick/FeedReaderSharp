using System.Xml.Linq;
using FeedReaderSharp.Feeds;

namespace FeedReaderSharp.Parser;

internal abstract class AbstractXmlFeedParser
{
    public abstract BaseFeed Parse(string feedXml, XDocument feedDoc);
}
